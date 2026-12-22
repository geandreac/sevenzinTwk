using System.Text;
using System.Xml;

namespace Sevenzin.Diagnostics;

/// <summary>Um dos tres pacotes Citizen (FPS/Priv/Clean) que o modo original baixa e aplica em %LocalAppData%\\FiveM\\FiveM.app.</summary>
public sealed record PacoteCitizen(string Id, string Nome, string Descricao, string Url, string ChaveArquivo);

/// <summary>
/// Paridade com os "FiveM Custom Configurations" do modo original:
/// - Citizen Priv/FPS/Clean: baixa 2.zip/1.zip/4.zip, limpa FiveM.app\\citizen e extrai o pacote (raiz citizen/) em FiveM.app.
///   Diferenca de seguranca: antes de limpar, move a pasta citizen atual para um backup em %LocalAppData%\\Sevenzin\\Backups\\FiveM,
///   com botao de restauracao (o original apagava sem backup).
/// - GTA V - PC Potato / PC Clean: gera exatamente os mesmos settings.xml em %AppData%\\CitizenFX (1280x1024@75 VSync=1
///   e 1920x1080@60 VSync=0, com a descricao da primeira GPU via WMI em VideoCardDescription).
/// </summary>
public static class CitizenFiveM
{
    public static readonly IReadOnlyList<PacoteCitizen> Pacotes = new[]
    {
        new PacoteCitizen("citizen_priv", "Citizen Priv", "Config. de rede priorizada (2.zip)",
            "https://www.dropbox.com/scl/fi/g0uqkia1815v4vashjky8/2.zip?rlkey=dqh5uyiq5yu15qzoxioq1zljj&st=pryfrf4t&dl=1", "2.zip"),
        new PacoteCitizen("citizen_fps", "Citizen FPS", "Config. focada em FPS (1.zip)",
            "https://www.dropbox.com/scl/fi/4s6jmrw29qnfob27lpn25/1.zip?rlkey=f5i770b18qryxvpf97o6oh1dm&st=pdkc5pci&dl=1", "1.zip"),
        new PacoteCitizen("citizen_clean", "Citizen Clean", "Config. limpa / padrao (4.zip)",
            "https://www.dropbox.com/scl/fi/r0h50w1ao9df055w3aq11/4.zip?rlkey=2bv0espcnw6qyekql9f8tskxe&st=si7p0tsx&dl=1", "4.zip"),
    };

    public static string PastaFiveM => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FiveM", "FiveM.app");
    public static string PastaBackupsPadrao => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Sevenzin", "Backups", "FiveM");
    static string PastaCitizenFxPadrao => Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

    public static PacoteCitizen? ObterPacote(string id) =>
        Pacotes.FirstOrDefault(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

    public static bool Instalado(string? pastaFiveM = null) => Directory.Exists(pastaFiveM ?? PastaFiveM);

    static string PastaCitizen(string pastaFiveM) => Path.Combine(pastaFiveM, "citizen");

    /// <summary>Baixa o pacote da mesma URL do original e aplica em FiveM.app (com backup da pasta citizen).</summary>
    public static async Task<ResultadoPacoteSevenzin> AplicarAsync(
        PacoteCitizen pacote,
        string? pastaFiveM = null,
        string? pastaBackups = null,
        bool criarBackup = true,
        IProgress<ProgressoPacote>? progresso = null,
        CancellationToken ct = default)
    {
        string fiveM = pastaFiveM ?? PastaFiveM;
        if (!Directory.Exists(fiveM))
            return new(false, "FiveM nao instalado (pasta FiveM.app nao encontrada).");

        string tempZip = Path.Combine(Path.GetTempPath(), pacote.ChaveArquivo + "_" + Guid.NewGuid().ToString("N") + ".zip");
        try
        {
            progresso?.Report(new($"Baixando {pacote.Nome}...", 0));
            long bytes = await PacotesSevenzin.BaixarArquivoAsync(pacote.Url, tempZip,
                pct => progresso?.Report(new($"Baixando {pacote.Nome}...", pct)), ct).ConfigureAwait(false);
            if (bytes < 1000)
                return new(false, $"Arquivo do {pacote.Nome} corrompido ou incompleto.");

            progresso?.Report(new($"Aplicando {pacote.Nome}...", null));
            var r = AplicarZipLocal(tempZip, fiveM, pastaBackups ?? PastaBackupsPadrao, criarBackup, progresso);
            return r.Ok
                ? r with { Mensagem = $"{pacote.Nome} aplicado: {r.Mensagem}" }
                : r with { Mensagem = $"{pacote.Nome}: {r.Mensagem}" };
        }
        catch (Exception ex)
        {
            return new(false, $"Falha ao baixar/aplicar {pacote.Nome}: {ex.Message}");
        }
        finally
        {
            try { if (File.Exists(tempZip)) File.Delete(tempZip); } catch { }
        }
    }

    /// <summary>
    /// Versao local (testavel, sem rede): valida o ZIP, move citizen atual para backup, extrai o ZIP em
    /// FiveM.app (o pacote contem a pasta citizen/ na raiz) e restaura o backup automaticamente se a extracao falhar.
    /// </summary>
    public static ResultadoPacoteSevenzin AplicarZipLocal(
        string caminhoZip,
        string pastaFiveM,
        string pastaBackups,
        bool criarBackup = true,
        IProgress<ProgressoPacote>? progresso = null)
    {
        if (!Directory.Exists(pastaFiveM))
            return new(false, "FiveM nao instalado (pasta FiveM.app nao encontrada).");
        if (!File.Exists(caminhoZip))
            return new(false, "Pacote ZIP nao encontrado.");

        string citizen = PastaCitizen(pastaFiveM);
        string? backup = null;
        try
        {
            // Valida o ZIP inteiro antes de tocar em qualquer arquivo do FiveM (zip-slip/arquivo vazio).
            using (var fs = File.OpenRead(caminhoZip))
            using (var zip = new System.IO.Compression.ZipArchive(fs, System.IO.Compression.ZipArchiveMode.Read))
            {
                if (zip.Entries.Count == 0)
                    return new(false, "Pacote ZIP vazio.");
                string raizFiveM = Path.GetFullPath(pastaFiveM).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
                foreach (var e in zip.Entries)
                {
                    string full = Path.GetFullPath(Path.Combine(raizFiveM, e.FullName));
                    if (!full.StartsWith(raizFiveM, StringComparison.OrdinalIgnoreCase))
                        return new(false, "Pacote invalido: entrada fora da pasta FiveM.app (" + e.FullName + ").");
                }
            }

            progresso?.Report(new("Fazendo backup da pasta citizen...", null));
            if (criarBackup && Directory.Exists(citizen))
            {
                Directory.CreateDirectory(pastaBackups);
                backup = Path.Combine(pastaBackups, "backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff"));
                int n = 1;
                while (Directory.Exists(backup))
                    backup = Path.Combine(pastaBackups, $"backup_{DateTime.Now:yyyyMMdd_HHmmss_fff}_{n++}");
                try
                {
                    Directory.Move(citizen, backup);
                }
                catch (Exception ex)
                {
                    return new(false, "Nao foi possivel mover a pasta citizen para backup (feche o FiveM e tente de novo): " + ex.Message);
                }
            }
            else if (Directory.Exists(citizen))
            {
                var (_, travados) = PacotesSevenzin.LimparPasta(citizen);
                if (travados.Count > 0)
                    return new(false, "Arquivos travados pelo FiveM: " + string.Join(", ", travados.Take(5)));
            }

            progresso?.Report(new("Extraindo pacote...", null));
            int arquivos = PacotesSevenzin.ExtrairZipSeguro(caminhoZip, pastaFiveM, sobrescrever: true);
            progresso?.Report(new("Pacote aplicado.", 100));
            PodarBackups(pastaBackups);
            string msg = backup is null
                ? $"{arquivos} arquivo(s) extraidos em citizen."
                : $"{arquivos} arquivo(s) extraidos em citizen; backup salvo em '{Path.GetFileName(backup)}'.";
            return new(true, msg, backup, arquivos);
        }
        catch (Exception ex)
        {
            // Tenta devolver o estado anterior se algo falhou depois do backup.
            if (backup is not null && Directory.Exists(backup))
            {
                try
                {
                    if (Directory.Exists(citizen)) Directory.Delete(citizen, recursive: true);
                    Directory.Move(backup, citizen);
                }
                catch { }
            }
            return new(false, "Falha ao aplicar pacote: " + ex.Message);
        }
    }

    static void PodarBackups(string pastaBackups)
    {
        try
        {
            if (!Directory.Exists(pastaBackups)) return;
            var backups = Directory.GetDirectories(pastaBackups, "backup_*").OrderByDescending(d => d).Skip(5).ToList();
            foreach (var b in backups)
            {
                try { Directory.Delete(b, recursive: true); } catch { }
            }
        }
        catch { }
    }

    /// <summary>Caminho do backup mais recente de citizen, ou null se nenhum existir.</summary>
    public static string? UltimoBackup(string? pastaBackups = null)
    {
        string raiz = pastaBackups ?? PastaBackupsPadrao;
        try
        {
            return Directory.Exists(raiz)
                ? Directory.GetDirectories(raiz, "backup_*").OrderByDescending(d => d).FirstOrDefault()
                : null;
        }
        catch { return null; }
    }

    /// <summary>Restaura o backup mais recente da pasta citizen (o citizen atual e guardado como removido_*).</summary>
    public static ResultadoPacoteSevenzin RestaurarUltimoBackup(string? pastaFiveM = null, string? pastaBackups = null)
    {
        string fiveM = pastaFiveM ?? PastaFiveM;
        string backups = pastaBackups ?? PastaBackupsPadrao;
        string? ultimo = UltimoBackup(backups);
        if (ultimo is null)
            return new(false, "Nenhum backup da pasta citizen encontrado.");
        try
        {
            string citizen = PastaCitizen(fiveM);
            if (Directory.Exists(citizen))
            {
                Directory.CreateDirectory(backups);
                string removido = Path.Combine(backups, "removido_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff"));
                int n = 1;
                while (Directory.Exists(removido))
                    removido = Path.Combine(backups, $"removido_{DateTime.Now:yyyyMMdd_HHmmss_fff}_{n++}");
                Directory.Move(citizen, removido);
            }
            Directory.CreateDirectory(fiveM);
            Directory.Move(ultimo, citizen);
            return new(true, "Backup da pasta citizen restaurado com sucesso.", ultimo);
        }
        catch (Exception ex)
        {
            return new(false, "Falha ao restaurar backup do citizen (feche o FiveM e tente de novo): " + ex.Message);
        }
    }

    /// <summary>Descricao da primeira GPU (Win32_VideoController.Description), como no original; "Unknown" se falhar.</summary>
    public static string DescricaoVideoCard()
    {
        try
        {
            foreach (var mo in Wmi.Query("SELECT Description FROM Win32_VideoController"))
            {
                var d = Wmi.Str(mo, "Description");
                if (!string.IsNullOrWhiteSpace(d)) return d;
            }
        }
        catch { }
        return "Unknown";
    }

    // Template literal extraido do modo original (linha 355032): graficos no minimo; apenas os 4 campos de video
    // (Largura/Altura/Hz/VSync) e a descricao da GPU mudam entre PC Potato e PC Clean.
    const string TemplateSettings = """
<?xml version="1.0" encoding="UTF-8"?>
<Settings>
  <version value="27" />
  <configSource>SMC_AUTO</configSource>
  <graphics>
    <Tessellation value="0" />
    <LodScale value="0.000000" />
    <PedLodBias value="-0.150000" />
    <VehicleLodBias value="0.000000" />
    <ShadowQuality value="1" />
    <ReflectionQuality value="0" />
    <ReflectionMSAA value="0" />
    <SSAO value="0" />
    <AnisotropicFiltering value="0" />
    <MSAA value="0" />
    <MSAAFragments value="0" />
    <MSAAQuality value="0" />
    <SamplingMode value="0" />
    <TextureQuality value="0" />
    <ParticleQuality value="0" />
    <WaterQuality value="0" />
    <GrassQuality value="0" />
    <ShaderQuality value="0" />
    <Shadow_SoftShadows value="3" />
    <UltraShadows_Enabled value="false" />
    <Shadow_ParticleShadows value="false" />
    <Shadow_Distance value="1.000000" />
    <Shadow_LongShadows value="false" />
    <Shadow_SplitZStart value="0.000000" />
    <Shadow_SplitZEnd value="0.000000" />
    <Shadow_aircraftExpWeight value="0.000000" />
    <Shadow_DisableScreenSizeCheck value="false" />
    <Reflection_MipBlur value="false" />
    <FXAA_Enabled value="false" />
    <TXAA_Enabled value="false" />
    <Lighting_FogVolumes value="true" />
    <Shader_SSA value="false" />
    <DX_Version value="2" />
    <CityDensity value="0.000000" />
    <PedVarietyMultiplier value="-4.600000" />
    <VehicleVarietyMultiplier value="-4.600000" />
    <PostFX value="0" />
    <DoF value="false" />
    <HdStreamingInFlight value="false" />
    <MaxLodScale value="0.000000" />
    <MotionBlurStrength value="0.000000" />
  </graphics>
  <system>
    <numBytesPerReplayBlock value="0" />
    <numReplayBlocks value="0" />
    <maxSizeOfStreamingReplay value="0" />
    <maxFileStoreSize value="65536" />
  </system>
  <audio>
    <Audio3d value="false" />
  </audio>
  <video>
    <AdapterIndex value="0" />
    <OutputIndex value="0" />
    <ScreenWidth value="{LARGURA}" />
    <ScreenHeight value="{ALTURA}" />
    <RefreshRate value="{HZ}" />
    <Windowed value="0" />
    <VSync value="{VSYNC}" />
    <Stereo value="0" />
    <Convergence value="0.100000" />
    <Separation value="0.000000" />
    <PauseOnFocusLoss value="1" />
    <AspectRatio value="4" />
  </video>
  <VideoCardDescription>{GPU}</VideoCardDescription>
</Settings>
""";

    public static string GerarXmlPcPotato(string? videoCardDescription = null) =>
        MontarXml(videoCardDescription, 1280, 1024, 75, 1);

    public static string GerarXmlPcClean(string? videoCardDescription = null) =>
        MontarXml(videoCardDescription, 1920, 1080, 60, 0);

    static string MontarXml(string? videoCardDescription, int largura, int altura, int hz, int vsync)
    {
        string gpu = string.IsNullOrEmpty(videoCardDescription) ? "Unknown" : videoCardDescription!;
        string xml = TemplateSettings.Replace("\r\n", "\n").Replace("\n", "\r\n")
            .Replace("{LARGURA}", largura.ToString(System.Globalization.CultureInfo.InvariantCulture))
            .Replace("{ALTURA}", altura.ToString(System.Globalization.CultureInfo.InvariantCulture))
            .Replace("{HZ}", hz.ToString(System.Globalization.CultureInfo.InvariantCulture))
            .Replace("{VSYNC}", vsync.ToString(System.Globalization.CultureInfo.InvariantCulture))
            .Replace("{GPU}", System.Security.SecurityElement.Escape(gpu) ?? "");
        return xml;
    }

    static ResultadoPacoteSevenzin CriarXml(string nomeArquivo, string xml, string? pastaFiveM, string? appDataRoaming)
    {
        if (!Directory.Exists(pastaFiveM ?? PastaFiveM))
            return new(false, "FiveM nao instalado (pasta FiveM.app nao encontrada).");
        try
        {
            string pasta = Path.Combine(string.IsNullOrWhiteSpace(appDataRoaming) ? PastaCitizenFxPadrao : appDataRoaming!, "CitizenFX");
            Directory.CreateDirectory(pasta);
            string caminho = Path.Combine(pasta, nomeArquivo);
            File.WriteAllText(caminho, xml, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            return new(true, $"{nomeArquivo} criado em '{pasta}'.", caminho);
        }
        catch (Exception ex)
        {
            return new(false, $"Falha ao criar {nomeArquivo}: {ex.Message}");
        }
    }

    /// <summary>Cria %AppData%\CitizenFX\PC Potato.xml (1280x1024@75, VSync ligado) como o botao do modo original.</summary>
    public static ResultadoPacoteSevenzin CriarPcPotato(string? pastaFiveM = null, string? appDataRoaming = null, string? videoCardDescription = null) =>
        CriarXml("PC Potato.xml", GerarXmlPcPotato(videoCardDescription ?? DescricaoVideoCard()), pastaFiveM, appDataRoaming);

    /// <summary>Cria %AppData%\CitizenFX\PC Clean.xml (1920x1080@60, VSync desligado) como o botao do modo original.</summary>
    public static ResultadoPacoteSevenzin CriarPcClean(string? pastaFiveM = null, string? appDataRoaming = null, string? videoCardDescription = null) =>
        CriarXml("PC Clean.xml", GerarXmlPcClean(videoCardDescription ?? DescricaoVideoCard()), pastaFiveM, appDataRoaming);
}
