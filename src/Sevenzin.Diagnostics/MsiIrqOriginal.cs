using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Win32;

namespace Sevenzin.Diagnostics;

/// <summary>Um dispositivo do "MSI/IRQ Features" do modo original e o valor original das 4 chaves (null = ausente).</summary>
public sealed record DispositivoMsiIrq(
    string DeviceName, string DeviceType, string RegistryPath,
    [property: JsonPropertyName("MSISupported")] int? MsiSupported, int? MessageNumberLimit, int? DevicePriority, int? DevicePolicy);

/// <summary>
/// "MSI/IRQ Features" do modo original (02/12/2026): ativa MSI (MSISupported=1), remove MessageNumberLimit e
/// DevicePriority e define DevicePolicy=0 (removendo AssignmentSetOverride) numa GPU dedicada (NVIDIA/AMD),
/// nos controladores USB (xHCI/EHCI) e nos dispositivos de áudio — filtros e ordem literais do original.
/// Backup JSON (mesmo formato/campos do original) antes de aplicar; restauração usa o backup ou, sem ele,
/// remove os valores dos dispositivos atuais.
/// </summary>
public static class MsiIrqOriginal
{
    public const string ChavePci = @"SYSTEM\CurrentControlSet\Enum\PCI";
    public const string ChaveMarcador = @"SOFTWARE\MSIIRQ";
    public const string SubMsi = @"Device Parameters\Interrupt Management\MessageSignaledInterruptProperties";
    public const string SubAffinity = @"Device Parameters\Interrupt Management\Affinity Policy";
    const string PrefixoHklm = "HKEY_LOCAL_MACHINE\\";

    static readonly JsonSerializerOptions JsonOpt = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    internal static string ArquivoBackupPadrao => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Sevenzin", "msi-irq-backup.json");

    /// <summary>Caminho de backup usado pelo modo original original (lido como fallback na restauração).</summary>
    internal static string ArquivoBackupOriginal => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "honestTweaks", "msi_backup.json");

    /// <summary>Nome amigável do dispositivo: último segmento separado por ';' do DeviceDesc (como o original).</summary>
    public static string NomeCurto(string? deviceDesc)
    {
        if (string.IsNullOrEmpty(deviceDesc)) return "";
        return deviceDesc.Contains(';') ? deviceDesc.Split(';')[^1].Trim() : deviceDesc;
    }

    /// <summary>Filtro literal de GPU dedicada (NVIDIA/AMD; exclui iGPU Intel UHD/HD e Radeon Vega/APUs).</summary>
    public static bool EhGpuDedicada(string? deviceDesc, string? classGuid)
    {
        if (string.IsNullOrEmpty(deviceDesc) || classGuid is null || !classGuid.ToLowerInvariant().Contains("4d36e968")) return false;
        var d = deviceDesc.ToLowerInvariant();
        bool intelIgpu = d.Contains("intel") && (d.Contains("uhd") || d.Contains("hd graphics"));
        bool amdIgpu = d.Contains("radeon") && d.Contains("graphics") &&
                       (d.Contains("vega") || d.Contains("2200g") || d.Contains("2400g") || d.Contains("3200g") ||
                        d.Contains("3400g") || d.Contains("5600g") || d.Contains("5700g"));
        bool nomeDgpu = d.Contains("geforce") || d.Contains("rtx") || d.Contains("gtx") ||
                        d.Contains("radeon rx") || d.Contains("radeon r9") || d.Contains("radeon r7");
        return !intelIgpu && !amdIgpu && nomeDgpu;
    }

    /// <summary>Filtro literal de controlador USB (classe 36fc9e60 + descrição USB controller/host/xhci/ehci).</summary>
    public static bool EhControladorUsb(string? deviceDesc, string? classGuid)
    {
        if (string.IsNullOrEmpty(deviceDesc) || classGuid is null || !classGuid.ToLowerInvariant().Contains("36fc9e60")) return false;
        var d = deviceDesc.ToLowerInvariant();
        return d.Contains("usb") && (d.Contains("controller") || d.Contains("host") || d.Contains("xhci") || d.Contains("ehci"));
    }

    /// <summary>Filtro literal de adaptador de rede (classe 4d36e972; exclui virtuais/VPN/WAN/Wi-Fi Direct/Bluetooth).</summary>
    public static bool EhAdaptadorRede(string? deviceDesc, string? classGuid)
    {
        if (string.IsNullOrEmpty(deviceDesc) || classGuid is null || !classGuid.ToLowerInvariant().Contains("4d36e972")) return false;
        var d = deviceDesc.ToLowerInvariant();
        return !d.Contains("virtual") && !d.Contains("vpn") && !d.Contains("wan miniport") &&
               !d.Contains("wi-fi direct") && !d.Contains("bluetooth") && !d.Contains("hosted network");
    }

    /// <summary>Filtro literal de áudio (DeviceDesc contém "audio").</summary>
    public static bool EhAudio(string? deviceDesc) =>
        !string.IsNullOrEmpty(deviceDesc) && deviceDesc.ToLowerInvariant().Contains("audio");

    static string Rel(string caminho) =>
        caminho.StartsWith(PrefixoHklm, StringComparison.OrdinalIgnoreCase) ? caminho[PrefixoHklm.Length..] : caminho;

    static string DeHklm(string rel) => PrefixoHklm + rel;

    static (string Nome, string PathHklm, string Desc, string ClassGuid, string Rel)[] LerPci()
    {
        var lista = new List<(string, string, string, string, string)>();
        try
        {
            using var raiz = Registry.LocalMachine.OpenSubKey(ChavePci);
            if (raiz is null) return Array.Empty<(string, string, string, string, string)>();
            foreach (var ven in raiz.GetSubKeyNames())
            {
                try
                {
                    using var vk = raiz.OpenSubKey(ven);
                    if (vk is null) continue;
                    foreach (var inst in vk.GetSubKeyNames())
                    {
                        try
                        {
                            using var ik = vk.OpenSubKey(inst);
                            if (ik is null) continue;
                            var rel = $@"{ChavePci}\{ven}\{inst}";
                            lista.Add((ik.Name, DeHklm(rel), (ik.GetValue("DeviceDesc") as string) ?? "", (ik.GetValue("ClassGUID") as string) ?? "", rel));
                        }
                        catch { }
                    }
                }
                catch { }
            }
        }
        catch { }
        return lista.ToArray();
    }

    static DispositivoMsiIrq LerValores(DispositivoMsiIrq d)
    {
        int? msi = null, limite = null, prio = null, policy = null;
        var rel = Rel(d.RegistryPath);
        try
        {
            using var k = Registry.LocalMachine.OpenSubKey(rel + "\\" + SubMsi);
            if (k is not null)
            {
                if (k.GetValue("MSISupported") is int v) msi = v;
                if (k.GetValue("MessageNumberLimit") is int v2) limite = v2;
            }
        }
        catch { }
        try
        {
            using var k = Registry.LocalMachine.OpenSubKey(rel + "\\" + SubAffinity);
            if (k is not null)
            {
                if (k.GetValue("DevicePriority") is int v) prio = v;
                if (k.GetValue("DevicePolicy") is int v2) policy = v2;
            }
        }
        catch { }
        return d with { MsiSupported = msi, MessageNumberLimit = limite, DevicePriority = prio, DevicePolicy = policy };
    }

    /// <summary>Enumera os dispositivos que o original configurava: 1 GPU dedicada + controladores USB + áudio.</summary>
    public static List<DispositivoMsiIrq> EnumerarDispositivos()
    {
        var pci = LerPci();
        var lista = new List<DispositivoMsiIrq>();
        foreach (var p in pci)
        {
            if (EhGpuDedicada(p.Desc, p.ClassGuid))
            {
                lista.Add(LerValores(new DispositivoMsiIrq(NomeCurto(p.Desc), "Dedicated GPU", p.PathHklm, null, null, null, null)));
                break;
            }
        }
        foreach (var p in pci)
            if (EhControladorUsb(p.Desc, p.ClassGuid))
                lista.Add(LerValores(new DispositivoMsiIrq(NomeCurto(p.Desc), "USB Controller", p.PathHklm, null, null, null, null)));
        foreach (var p in pci)
            if (EhAudio(p.Desc))
                lista.Add(LerValores(new DispositivoMsiIrq(NomeCurto(p.Desc), "Audio", p.PathHklm, null, null, null, null)));
        return lista;
    }

    static int? LerDword(string rel, string nome)
    {
        try { using var k = Registry.LocalMachine.OpenSubKey(rel); return k?.GetValue(nome) is int v ? v : null; }
        catch { return null; }
    }

    static bool AplicarDispositivo(DispositivoMsiIrq d)
    {
        try
        {
            var rel = Rel(d.RegistryPath);
            using (var k = Registry.LocalMachine.CreateSubKey(rel + "\\" + SubMsi, writable: true))
            {
                if (k is null) return false;
                k.SetValue("MSISupported", 1, RegistryValueKind.DWord);
                try { k.DeleteValue("MessageNumberLimit", false); } catch { }
            }
            using (var k = Registry.LocalMachine.CreateSubKey(rel + "\\" + SubAffinity, writable: true))
            {
                if (k is null) return false;
                k.SetValue("DevicePolicy", 0, RegistryValueKind.DWord);
                try { k.DeleteValue("AssignmentSetOverride", false); } catch { }
                try { k.DeleteValue("DevicePriority", false); } catch { }
            }
            return LerDword(rel + "\\" + SubMsi, "MSISupported") == 1 && LerDword(rel + "\\" + SubAffinity, "DevicePolicy") == 0;
        }
        catch { return false; }
    }

    static void EscreverOuApagar(string rel, string nome, int? valor)
    {
        try
        {
            using var k = Registry.LocalMachine.CreateSubKey(rel, writable: true);
            if (k is null) return;
            if (valor.HasValue) k.SetValue(nome, valor.Value, RegistryValueKind.DWord);
            else { try { k.DeleteValue(nome, false); } catch { } }
        }
        catch { }
    }

    static bool RestaurarDispositivo(DispositivoMsiIrq d)
    {
        try
        {
            var rel = Rel(d.RegistryPath);
            EscreverOuApagar(rel + "\\" + SubMsi, "MSISupported", d.MsiSupported);
            EscreverOuApagar(rel + "\\" + SubMsi, "MessageNumberLimit", d.MessageNumberLimit);
            EscreverOuApagar(rel + "\\" + SubAffinity, "DevicePriority", d.DevicePriority);
            EscreverOuApagar(rel + "\\" + SubAffinity, "DevicePolicy", d.DevicePolicy);
            return true;
        }
        catch { return false; }
    }

    static bool LimparDispositivo(DispositivoMsiIrq d)
    {
        try
        {
            var rel = Rel(d.RegistryPath);
            EscreverOuApagar(rel + "\\" + SubMsi, "MSISupported", null);
            EscreverOuApagar(rel + "\\" + SubMsi, "MessageNumberLimit", null);
            EscreverOuApagar(rel + "\\" + SubAffinity, "DevicePriority", null);
            EscreverOuApagar(rel + "\\" + SubAffinity, "DevicePolicy", null);
            EscreverOuApagar(rel + "\\" + SubAffinity, "AssignmentSetOverride", null);
            return true;
        }
        catch { return false; }
    }

    public static bool Aplicado()
    {
        try { using var k = Registry.LocalMachine.OpenSubKey(ChaveMarcador); return k?.GetValue("MSIIRQ") is not null; }
        catch { return false; }
    }

    static string EscolherBackup() => File.Exists(ArquivoBackupPadrao) ? ArquivoBackupPadrao
        : (File.Exists(ArquivoBackupOriginal) ? ArquivoBackupOriginal : ArquivoBackupPadrao);

    public static ResultadoOtimizacaoSistema Aplicar(string? arquivoBackup = null)
    {
        try
        {
            var arq = arquivoBackup ?? ArquivoBackupPadrao;
            var dispositivos = EnumerarDispositivos();
            if (dispositivos.Count == 0)
                return new(false, "MSI/IRQ: nenhum dispositivo compatível encontrado (GPU dedicada, controlador USB ou áudio PCI).");
            if (!File.Exists(arq) && !File.Exists(ArquivoBackupOriginal))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(arq)!);
                File.WriteAllText(arq, JsonSerializer.Serialize(dispositivos, JsonOpt));
            }
            int ok = 0;
            foreach (var d in dispositivos)
                if (AplicarDispositivo(d)) ok++;
            using (var k = Registry.LocalMachine.CreateSubKey(ChaveMarcador, writable: true))
                k?.SetValue("MSIIRQ", 1, RegistryValueKind.DWord);
            return new(true, $"MSI/IRQ do original: {ok} de {dispositivos.Count} dispositivos configurados (MSISupported=1, DevicePolicy=0, sem MessageNumberLimit/DevicePriority). Reinicie para efeito completo.");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    public static ResultadoOtimizacaoSistema Restaurar(string? arquivoBackup = null)
    {
        try
        {
            var arq = arquivoBackup ?? EscolherBackup();
            if (!File.Exists(arq))
            {
                int limpos = 0;
                foreach (var d in EnumerarDispositivos())
                    if (LimparDispositivo(d)) limpos++;
                try { using var k = Registry.LocalMachine.OpenSubKey(ChaveMarcador, writable: true); k?.DeleteValue("MSIIRQ", false); } catch { }
                return new(true, $"MSI/IRQ revertido sem backup: valores removidos em {limpos} dispositivo(s). Reinicie para efeito completo.");
            }
            var backup = JsonSerializer.Deserialize<List<DispositivoMsiIrq>>(File.ReadAllText(arq), JsonOpt) ?? new();
            int ok = 0;
            foreach (var d in backup)
                if (RestaurarDispositivo(d)) ok++;
            try { File.Delete(arq); } catch { }
            try { using var k = Registry.LocalMachine.OpenSubKey(ChaveMarcador, writable: true); k?.DeleteValue("MSIIRQ", false); } catch { }
            return new(true, $"MSI/IRQ restaurado: {ok} de {backup.Count} dispositivos voltaram aos valores originais. Reinicie para efeito completo.");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }
}
