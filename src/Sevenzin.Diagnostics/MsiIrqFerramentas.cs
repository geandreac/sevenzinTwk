using System.Globalization;
using System.Text.Json;
using Microsoft.Win32;

namespace Sevenzin.Diagnostics;

/// <summary>Estado atual dos valores de interrupcao de um dispositivo PCI (null = valor ausente).</summary>
public sealed record DispositivoPciInterrupcao(
    string Nome,
    string DeviceId,
    string CaminhoRelativo,
    bool TemInterruptManagement,
    int? MsiSupported,
    int? MessageNumberLimit,
    int? DevicePriority,
    int? DevicePolicy,
    ulong? MascaraAfinidade);

/// <summary>Resultado de uma ferramenta nativa de interrupcao (MSI/IRQ).</summary>
public sealed record ResultadoFerramentaInterrupcao(bool Ok, string Mensagem);

/// <summary>Backup JSON de um valor de registro antes da primeira alteracao feita pelas ferramentas nativas.</summary>
public sealed record ValorRegistroBackup(string? Tipo, string? Dados);

/// <summary>Backup JSON de um dispositivo.</summary>
public sealed record BackupInterrupcaoDispositivo(
    string Nome,
    string DeviceId,
    string CaminhoRelativo,
    Dictionary<string, ValorRegistroBackup> Valores);

/// <summary>
/// Equivalentes nativos dos utilitarios externos que o modo original baixa e abre:
/// - MSI_util_v3.exe: para qualquer dispositivo PCI com "Interrupt Management", liga/desliga MSISupported,
///   define/apaga MessageNumberLimit e define/apaga DevicePriority (0=Undefined/remover, 1=Low, 2=Normal, 3=High)
///   em Device Parameters\\Interrupt Management\\MessageSignaledInterruptProperties e \\Affinity Policy.
/// - intPolicy_x64.exe (Microsoft Interrupt-Affinity Policy Tool): define DevicePolicy (0..5, sendo 4 =
///   IrqPolicySpecifiedProcessors) e AssignmentSetOverride (mascara de CPUs em little-endian) em \\Affinity Policy.
/// Antes de qualquer escrita, o estado original dos 5 valores e salvo em JSON para restauracao exata.
/// </summary>
public static class MsiIrqFerramentas
{
    public const string ChavePci = @"SYSTEM\CurrentControlSet\Enum\PCI";
    public const string SubInterrupt = @"Device Parameters\Interrupt Management";
    public const string SubMsi = SubInterrupt + @"\MessageSignaledInterruptProperties";
    public const string SubAf = SubInterrupt + @"\Affinity Policy";

    static readonly string[] NomesValores =
    {
        "MSISupported", "MessageNumberLimit", "DevicePriority", "DevicePolicy", "AssignmentSetOverride",
    };

    internal static string ArquivoBackupPadrao => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Sevenzin", "interrupcao-backup.json");

    static readonly JsonSerializerOptions JsonOpt = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    public static string NomePrioridade(int prioridade) => prioridade switch
    {
        0 => "Undefined (remover)",
        1 => "Low (1)",
        2 => "Normal (2)",
        3 => "High (3)",
        _ => "Invalida",
    };

    public static string NomePolitica(int politica) => politica switch
    {
        0 => "0 - Machine default",
        1 => "1 - All close processors (mesmo nó NUMA)",
        2 => "2 - One close processor",
        3 => "3 - All processors in machine",
        4 => "4 - Specified processors (máscara)",
        5 => "5 - Spread messages across all processors",
        _ => "Inválida",
    };

    /// <summary>Converte a máscara textual (hexadecimal com 0x ou decimal) para ulong; 0 é rejeitado.</summary>
    public static bool ParseMascaraAfinidade(string? texto, out ulong mascara, out string? erro)
    {
        mascara = 0;
        erro = null;
        string t = (texto ?? "").Trim();
        if (t.Length == 0)
        {
            erro = "Informe uma máscara de CPUs diferente de zero (ex.: 0xFF ou 255).";
            return false;
        }
        bool ok;
        if (t.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            ok = ulong.TryParse(t[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out mascara);
        else
            ok = ulong.TryParse(t, NumberStyles.Integer, CultureInfo.InvariantCulture, out mascara);
        if (!ok)
        {
            erro = "Máscara inválida. Use hexadecimal (0x00000000000000FF) ou decimal.";
            return false;
        }
        if (mascara == 0)
        {
            erro = "A máscara precisa conter pelo menos um processador (valor diferente de zero).";
            return false;
        }
        return true;
    }

    /// <summary>Converte ulong para os 8 bytes little-endian gravados em AssignmentSetOverride (REG_BINARY).</summary>
    public static byte[] MascaraParaBytes(ulong mascara)
    {
        var b = new byte[8];
        for (int i = 0; i < 8; i++) b[i] = (byte)(mascara >> (8 * i));
        return b;
    }

    /// <summary>Le um valor de AssignmentSetOverride (REG_BINARY, REG_QWORD, REG_DWORD ou outro inteiro) para ulong.</summary>
    public static ulong? BytesParaMascara(object? valor)
    {
        try
        {
            return valor switch
            {
                byte[] b when b.Length > 0 && b.Length <= 8 => LerBytes(b),
                int i when i >= 0 => (ulong)(uint)i,
                long l when l >= 0 => (ulong)l,
                uint u => u,
                ulong ul => ul,
                _ => null,
            };
        }
        catch { return null; }
    }

    static ulong LerBytes(byte[] b)
    {
        ulong m = 0;
        for (int i = 0; i < b.Length && i < 8; i++) m |= (ulong)b[i] << (8 * i);
        return m;
    }

    static string NomeAmigavel(string? deviceDesc)
    {
        if (string.IsNullOrEmpty(deviceDesc)) return "";
        return deviceDesc.Contains(';') ? deviceDesc.Split(';')[^1].Trim() : deviceDesc;
    }

    static string RelDe(string rel)
    {
        rel = (rel ?? "").Trim().TrimStart('\\');
        if (rel.StartsWith("HKEY_LOCAL_MACHINE\\", StringComparison.OrdinalIgnoreCase))
            rel = rel["HKEY_LOCAL_MACHINE\\".Length..];
        return rel;
    }

    internal static bool CaminhoPciValido(string rel) =>
        rel.StartsWith(ChavePci + "\\", StringComparison.OrdinalIgnoreCase) &&
        !rel.Contains("..", StringComparison.Ordinal) &&
        rel.Split('\\').Length == 6; // SYSTEM, CurrentControlSet, Enum, PCI, VEN_..., instancia

    static int? LerDword(string rel, string sub, string nome)
    {
        try
        {
            using var k = Registry.LocalMachine.OpenSubKey(rel + "\\" + sub);
            return k?.GetValue(nome) is int v ? v : null;
        }
        catch { return null; }
    }

    static ulong? LerMascara(string rel, string nome)
    {
        try
        {
            using var k = Registry.LocalMachine.OpenSubKey(rel + "\\" + SubAf);
            return k is null ? null : BytesParaMascara(k.GetValue(nome));
        }
        catch { return null; }
    }

    /// <summary>Le o estado atual dos valores de interrupcao de um dispositivo PCI.</summary>
    public static DispositivoPciInterrupcao? LerEstado(string caminhoRelativo, string? nome = null)
    {
        string rel = RelDe(caminhoRelativo);
        if (!CaminhoPciValido(rel)) return null;
        try
        {
            using var dev = Registry.LocalMachine.OpenSubKey(rel);
            if (dev is null) return null;
            using var im = dev.OpenSubKey(SubInterrupt);
            string desc = nome ?? NomeAmigavel(dev.GetValue("DeviceDesc") as string);
            return new DispositivoPciInterrupcao(
                desc,
                "PCI\\" + rel[(ChavePci.Length + 1)..],
                rel,
                im is not null,
                LerDword(rel, SubMsi, "MSISupported"),
                LerDword(rel, SubMsi, "MessageNumberLimit"),
                LerDword(rel, SubAf, "DevicePriority"),
                LerDword(rel, SubAf, "DevicePolicy"),
                LerMascara(rel, "AssignmentSetOverride"));
        }
        catch { return null; }
    }

    /// <summary>Lista todos os dispositivos PCI que possuem a chave "Device Parameters\\Interrupt Management" (como o MSI_util_v3).</summary>
    public static List<DispositivoPciInterrupcao> Listar()
    {
        var lista = new List<DispositivoPciInterrupcao>();
        try
        {
            using var pci = Registry.LocalMachine.OpenSubKey(ChavePci);
            if (pci is null) return lista;
            foreach (var ven in pci.GetSubKeyNames())
            {
                try
                {
                    using var vk = pci.OpenSubKey(ven);
                    if (vk is null) continue;
                    foreach (var inst in vk.GetSubKeyNames())
                    {
                        string rel = $@"{ChavePci}\{ven}\{inst}";
                        using var dev = Registry.LocalMachine.OpenSubKey(rel);
                        using var im = dev?.OpenSubKey(SubInterrupt);
                        if (im is null) continue;
                        var estado = LerEstado(rel);
                        if (estado is not null) lista.Add(estado);
                    }
                }
                catch { }
            }
        }
        catch { }
        return lista.OrderBy(d => d.Nome, StringComparer.OrdinalIgnoreCase).ThenBy(d => d.DeviceId, StringComparer.OrdinalIgnoreCase).ToList();
    }

    static ValorRegistroBackup Capturar(string rel, string sub, string nome)
    {
        try
        {
            using var k = Registry.LocalMachine.OpenSubKey(rel + "\\" + sub);
            if (k is null) return new(null, null);
            object? v = k.GetValue(nome, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
            if (v is null) return new(null, null);
            var tipo = k.GetValueKind(nome);
            string? dados = tipo switch
            {
                RegistryValueKind.DWord => Convert.ToString(Convert.ToInt32(v, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture),
                RegistryValueKind.QWord => Convert.ToString(Convert.ToInt64(v, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture),
                RegistryValueKind.Binary => Convert.ToBase64String((byte[])v),
                RegistryValueKind.String or RegistryValueKind.ExpandString => v as string,
                _ => Convert.ToBase64String((byte[])v),
            };
            return new(tipo.ToString(), dados);
        }
        catch { return new(null, null); }
    }

    static List<BackupInterrupcaoDispositivo> CarregarBackup(string arquivo)
    {
        try
        {
            return File.Exists(arquivo)
                ? JsonSerializer.Deserialize<List<BackupInterrupcaoDispositivo>>(File.ReadAllText(arquivo), JsonOpt) ?? new()
                : new();
        }
        catch { return new(); }
    }

    static void SalvarBackup(string arquivo, List<BackupInterrupcaoDispositivo> lista)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(arquivo)!);
        File.WriteAllText(arquivo, JsonSerializer.Serialize(lista, JsonOpt));
    }

    static BackupInterrupcaoDispositivo MontarBackup(string rel)
    {
        string nome;
        using (var dev = Registry.LocalMachine.OpenSubKey(rel))
            nome = NomeAmigavel(dev?.GetValue("DeviceDesc") as string);
        string id = "PCI\\" + rel[(ChavePci.Length + 1)..];
        var valores = new Dictionary<string, ValorRegistroBackup>();
        foreach (var nomeValor in NomesValores)
        {
            bool emAf = nomeValor is "DevicePriority" or "DevicePolicy" or "AssignmentSetOverride";
            valores[nomeValor] = Capturar(rel, emAf ? SubAf : SubMsi, nomeValor);
        }
        return new BackupInterrupcaoDispositivo(nome, id, rel, valores);
    }

    static void GarantirBackup(string rel, string? arquivoBackup = null)
    {
        string arq = arquivoBackup ?? ArquivoBackupPadrao;
        var lista = CarregarBackup(arq);
        if (lista.Any(d => d.CaminhoRelativo.Equals(rel, StringComparison.OrdinalIgnoreCase))) return;
        lista.Add(MontarBackup(rel));
        SalvarBackup(arq, lista);
    }

    /// <summary>Nome do arquivo de backup em uso (para UI/testes).</summary>
    public static bool TemBackup(string? arquivoBackup = null) =>
        File.Exists(arquivoBackup ?? ArquivoBackupPadrao) && CarregarBackup(arquivoBackup ?? ArquivoBackupPadrao).Count > 0;

    static void EscreverDword(string rel, string sub, string nome, int valor)
    {
        using var k = Registry.LocalMachine.CreateSubKey(rel + "\\" + sub, writable: true)
            ?? throw new InvalidOperationException("Nao foi possivel abrir " + sub);
        k.SetValue(nome, valor, RegistryValueKind.DWord);
    }

    static void ApagarSeExistir(string rel, string sub, string nome)
    {
        try
        {
            using var k = Registry.LocalMachine.OpenSubKey(rel + "\\" + sub, writable: true);
            k?.DeleteValue(nome, throwOnMissingValue: false);
        }
        catch { }
    }

    /// <summary>
    /// Equivalente ao MSI_util_v3.exe: aplica MSI (true=1, false=0 apenas se a subchave existir, null=nao altera),
    /// MessageNumberLimit (texto vazio = apaga; numero = grava) e DevicePriority (0 = apaga; 1..3 = grava).
    /// Grava o backup completo do dispositivo antes da primeira alteracao.
    /// </summary>
    public static ResultadoFerramentaInterrupcao AplicarMsiUtil(
        string caminhoRelativo, bool? msi, string? limiteTexto, int? prioridade, string? arquivoBackup = null)
    {
        string rel = RelDe(caminhoRelativo);
        if (!CaminhoPciValido(rel) || Registry.LocalMachine.OpenSubKey(rel) is null)
            return new(false, "Dispositivo PCI invalido ou inexistente.");
        if (prioridade is < 0 or > 3)
            return new(false, "Prioridade invalida: use 0 (Undefined/remover), 1 (Low), 2 (Normal) ou 3 (High).");

        int? limite = null;
        if (!string.IsNullOrWhiteSpace(limiteTexto))
        {
            if (!int.TryParse(limiteTexto.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int lim) || lim < 0)
                return new(false, "MessageNumberLimit invalido: informe um numero inteiro >= 0 ou deixe vazio para remover.");
            limite = lim;
        }

        try
        {
            GarantirBackup(rel, arquivoBackup);

            if (msi == true)
                EscreverDword(rel, SubMsi, "MSISupported", 1);
            else if (msi == false)
            {
                // Como o MSI_util_v3: se a subchave nao existir, nao cria nada ao desmarcar.
                using var k = Registry.LocalMachine.OpenSubKey(rel + "\\" + SubMsi, writable: true);
                if (k is not null) k.SetValue("MSISupported", 0, RegistryValueKind.DWord);
            }

            if (!string.IsNullOrWhiteSpace(limiteTexto))
                EscreverDword(rel, SubMsi, "MessageNumberLimit", limite!.Value);
            else if (limiteTexto is not null)
                ApagarSeExistir(rel, SubMsi, "MessageNumberLimit");

            if (prioridade is { } p)
            {
                if (p == 0)
                    ApagarSeExistir(rel, SubAf, "DevicePriority");
                else
                    EscreverDword(rel, SubAf, "DevicePriority", p);
            }
            return new(true, "MSI/IRQ aplicado (equivalente ao MSI_util_v3). Reinicie o dispositivo ou o PC para efetivar.");
        }
        catch (Exception ex)
        {
            return new(false, "Falha ao aplicar MSI/IRQ: " + ex.Message);
        }
    }

    /// <summary>
    /// Equivalente ao intPolicy_x64.exe: grava DevicePolicy (0..5) em Affinity Policy. Para 4 (SpecifiedProcessors),
    /// exige e grava AssignmentSetOverride (mascara de CPUs, 8 bytes little-endian); nos demais apaga a mascara.
    /// </summary>
    public static ResultadoFerramentaInterrupcao AplicarPoliticaInterrupcao(
        string caminhoRelativo, int politica, string? mascaraTexto, string? arquivoBackup = null)
    {
        string rel = RelDe(caminhoRelativo);
        if (!CaminhoPciValido(rel) || Registry.LocalMachine.OpenSubKey(rel) is null)
            return new(false, "Dispositivo PCI invalido ou inexistente.");
        if (politica is < 0 or > 5)
            return new(false, "Politica de interrupcao invalida: use um valor de 0 a 5.");

        ulong mascara = 0;
        if (politica == 4 && !ParseMascaraAfinidade(mascaraTexto, out mascara, out string? erroMascara))
            return new(false, erroMascara ?? "Mascara de CPUs invalida.");

        try
        {
            GarantirBackup(rel, arquivoBackup);
            EscreverDword(rel, SubAf, "DevicePolicy", politica);

            if (politica == 4)
            {
                using var k = Registry.LocalMachine.CreateSubKey(rel + "\\" + SubAf, writable: true)
                    ?? throw new InvalidOperationException("Nao foi possivel abrir Affinity Policy.");
                k.SetValue("AssignmentSetOverride", MascaraParaBytes(mascara), RegistryValueKind.Binary);
            }
            else
            {
                ApagarSeExistir(rel, SubAf, "AssignmentSetOverride");
            }
            return new(true, "Politica de interrupcao aplicada (equivalente ao intPolicy). Reinicie o dispositivo ou o PC para efetivar.");
        }
        catch (Exception ex)
        {
            return new(false, "Falha ao aplicar politica de interrupcao: " + ex.Message);
        }
    }

    static void RestaurarValor(string rel, string sub, string nome, ValorRegistroBackup? valor)
    {
        try
        {
            if (valor?.Tipo is null)
            {
                ApagarSeExistir(rel, sub, nome);
                return;
            }
            using var k = Registry.LocalMachine.CreateSubKey(rel + "\\" + sub, writable: true);
            if (k is null) return;
            if (!Enum.TryParse<RegistryValueKind>(valor.Tipo, true, out var tipo))
            {
                k.DeleteValue(nome, false);
                return;
            }
            object? obj = tipo switch
            {
                RegistryValueKind.DWord => int.Parse(valor.Dados ?? "0", CultureInfo.InvariantCulture),
                RegistryValueKind.QWord => long.Parse(valor.Dados ?? "0", CultureInfo.InvariantCulture),
                RegistryValueKind.Binary => Convert.FromBase64String(valor.Dados ?? ""),
                RegistryValueKind.String or RegistryValueKind.ExpandString => valor.Dados ?? "",
                _ => null,
            };
            if (obj is null) k.DeleteValue(nome, false);
            else k.SetValue(nome, obj, tipo);
        }
        catch { }
    }

    /// <summary>Restaura todos os dispositivos gravados no backup JSON e apaga o arquivo de backup.</summary>
    public static ResultadoFerramentaInterrupcao RestaurarBackup(string? arquivoBackup = null)
    {
        string arq = arquivoBackup ?? ArquivoBackupPadrao;
        if (!File.Exists(arq))
            return new(false, "Nenhum backup de interrupcao encontrado.");
        try
        {
            var lista = CarregarBackup(arq);
            int ok = 0;
            foreach (var d in lista)
            {
                string rel = RelDe(d.CaminhoRelativo);
                if (!CaminhoPciValido(rel) || Registry.LocalMachine.OpenSubKey(rel) is null) continue;
                foreach (var nome in NomesValores)
                {
                    bool emAf = nome is "DevicePriority" or "DevicePolicy" or "AssignmentSetOverride";
                    d.Valores.TryGetValue(nome, out var valor);
                    RestaurarValor(rel, emAf ? SubAf : SubMsi, nome, valor);
                }
                ok++;
            }
            try { File.Delete(arq); } catch { }
            return new(true, $"Backup de interrupcao restaurado em {ok} de {lista.Count} dispositivo(s). Reinicie o dispositivo ou o PC para efetivar.");
        }
        catch (Exception ex)
        {
            return new(false, "Falha ao restaurar backup de interrupcao: " + ex.Message);
        }
    }
}
