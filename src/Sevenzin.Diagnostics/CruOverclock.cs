namespace Sevenzin.Diagnostics;

/// <summary>
/// CRU Overclock do modo original: o original baixa CRU_overclock.zip (CRU.exe, reset-all.exe e restart64.exe
/// da ToastyX), extrai para a Area de Trabalho e avisa que o arquivo foi extraido; nao executa nada.
/// Aqui repetimos o mesmo fluxo (mesma URL, mesma pasta "CRU overclock" na Area de Trabalho), com extracao
/// segura contra zip-slip e confirmacao previa quando a pasta ja existe. Nenhum executavel e iniciado.
/// </summary>
public static class CruOverclock
{
    public const string UrlZip = "https://www.dropbox.com/scl/fi/89ugm5sq7efbhslxc1qlt/CRU_overclock.zip?rlkey=k453szunes7pro3iz3qqxedvd&st=crp7aizd&dl=1";
    public const string PastaExtraida = "CRU overclock";

    static string PastaDesktopPadrao => Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);

    /// <summary>Caminho final esperado na Area de Trabalho (ou na pasta informada).</summary>
    public static string CaminhoDestino(string? pastaDesktop = null) =>
        Path.Combine(string.IsNullOrWhiteSpace(pastaDesktop) ? PastaDesktopPadrao : pastaDesktop!, PastaExtraida);

    /// <summary>Versao local (testavel, sem rede) da extracao do CRU na pasta escolhida.</summary>
    public static ResultadoPacoteSevenzin ExtrairZipLocal(string caminhoZip, string pastaDesktop, bool sobrescrever = false)
    {
        string destino = Path.Combine(pastaDesktop, PastaExtraida);
        try
        {
            if (Directory.Exists(destino) && !sobrescrever)
                return new(false, $"A pasta '{PastaExtraida}' ja existe. Confirme a substituicao para extrair novamente.", destino);
            if (Directory.Exists(destino)) Directory.Delete(destino, recursive: true);
            Directory.CreateDirectory(pastaDesktop);
            int arquivos = PacotesSevenzin.ExtrairZipSeguro(caminhoZip, pastaDesktop, sobrescrever: true);
            return new(true, $"CRU_overclock extraido para '{destino}' ({arquivos} arquivo(s)).", destino, arquivos);
        }
        catch (Exception ex)
        {
            return new(false, "Falha ao extrair CRU_overclock: " + ex.Message, destino);
        }
    }

    /// <summary>
    /// Baixa o CRU_overclock.zip na pasta temporaria e extrai para a Area de Trabalho (mesmo resultado do
    /// botao do modo original). Se a pasta de destino ja existir e <paramref name="sobrescrever"/> for false,
    /// retorna Ok=false sem apagar nada.
    /// </summary>
    public static async Task<ResultadoPacoteSevenzin> BaixarEExtrairAsync(
        string? pastaDesktop = null,
        bool sobrescrever = false,
        IProgress<ProgressoPacote>? progresso = null,
        CancellationToken ct = default)
    {
        string desktop = string.IsNullOrWhiteSpace(pastaDesktop) ? PastaDesktopPadrao : pastaDesktop!;
        string destino = Path.Combine(desktop, PastaExtraida);
        string tempZip = Path.Combine(Path.GetTempPath(), "sevenzin_cru_" + Guid.NewGuid().ToString("N") + ".zip");
        try
        {
            if (Directory.Exists(destino) && !sobrescrever)
                return new(false, $"A pasta '{PastaExtraida}' ja existe na Area de Trabalho. Confirme a substituicao para extrair novamente.", destino);

            progresso?.Report(new("Baixando CRU_overclock.zip...", 0));
            long bytes = await PacotesSevenzin.BaixarArquivoAsync(UrlZip, tempZip,
                pct => progresso?.Report(new("Baixando CRU_overclock.zip...", pct)), ct).ConfigureAwait(false);
            if (bytes < 1000)
                return new(false, "Arquivo CRU_overclock.zip corrompido ou incompleto.", destino);

            if (sobrescrever && Directory.Exists(destino))
            {
                try { Directory.Delete(destino, recursive: true); } catch { }
            }

            progresso?.Report(new("Extraindo para a Area de Trabalho...", null));
            var extraido = ExtrairZipLocal(tempZip, desktop, sobrescrever: true);
            if (!extraido.Ok) return extraido;
            progresso?.Report(new("Extracao concluida.", 100));
            return extraido with { Mensagem = $"CRU_overclock extraido para '{destino}' ({extraido.Arquivos} arquivo(s)). O SevenzinTwks nao executa os utilitarios: abra a pasta e rode o CRU manualmente." };
        }
        catch (Exception ex)
        {
            return new(false, "Falha ao baixar/extrair CRU_overclock: " + ex.Message, destino);
        }
        finally
        {
            try { if (File.Exists(tempZip)) File.Delete(tempZip); } catch { }
        }
    }
}
