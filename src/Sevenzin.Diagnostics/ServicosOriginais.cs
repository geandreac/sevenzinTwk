using System.Text.Json;
using Microsoft.Win32;

namespace Sevenzin.Diagnostics;

/// <summary>Ajuste "Serviços" do modo original (02/12/2026): desativa 49 serviços não essenciais via
/// <c>sc config … start= disabled</c> e a tarefa agendada UCPD velocity, com backup dos valores Start
/// atuais em JSON local para restaurar exatamente. Lista literal do código descompilado.</summary>
public static class ServicosOriginais
{
    public static readonly IReadOnlyList<string> Servicos = new[]
    {
        "dmwappushservice", "diagnosticshub.standardcollector.service", "RetailDemo", "MapsBroker",
        "CSC", "CSCSERVICE", "Telemetry", "WdiSystemHost",
        "WdiServiceHost", "troubleshootingsvc", "diagsvc", "svsvc",
        "wercplsupport", "GraphicsPerfSvc", "Ndu", "dusmsvc",
        "DSSvc", "wisvc", "amdfendr", "InventorySvc",
        "WSAIFabricSvc", "amdfendrmgr", "printworkflowusersvc", "stisvc",
        "PrintNotify", "usbprint", "McpManagementService", "PrintScanBrokerService",
        "PrintDeviceConfigurationService", "TermService", "UmRdpService", "SessionEnv",
        "bttflt", "gencounter", "hyperkbd", "hypervideo",
        "spaceparser", "storflt", "vmgid", "vpci",
        "vid", "dam", "GpuEnergyDrv", "NetBT",
        "tcpipreg", "UCPD", "MSDTC", "midisrv",
        "MicrosoftCopilotElevationService",
    };

    /// <summary>Amostra usada pelo original para dizer se o ajuste está aplicado (≥3 dos existentes com Start=4).</summary>
    public static readonly IReadOnlyList<string> ServicosAmostra = new[] { "dmwappushservice", "diagsvc", "wercplsupport", "troubleshootingsvc" };
    public const string CaminhoTarefaUcpd = @"\Microsoft\Windows\AppxDeploymentClient";
    public const string NomeTarefaUcpd = "UCPD velocity";

    internal static string ArquivoBackupPadrao => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Sevenzin", "servicos-originais-backup.json");

    static int? LerStart(string servico)
    {
        try
        {
            using var k = Registry.LocalMachine.OpenSubKey($@"SYSTEM\CurrentControlSet\Services\{servico}");
            return k?.GetValue("Start") is int v ? v : null;
        }
        catch { return null; }
    }

    /// <summary>Estado real: conta os serviços da amostra com Start=4 no registro.</summary>
    public static bool Aplicado()
    {
        int existentes = 0, desativados = 0;
        foreach (var s in ServicosAmostra)
        {
            var v = LerStart(s);
            if (v is null) continue;
            existentes++;
            if (v == 4) desativados++;
        }
        return existentes > 0 && desativados >= Math.Min(3, existentes);
    }

    /// <summary>Aplica o grupo Serviços: salva o Start atual dos serviços existentes e roda sc config start= disabled (oculto).</summary>
    public static ResultadoOtimizacaoSistema Aplicar(string? arquivoBackup = null)
    {
        try
        {
            var arq = arquivoBackup ?? ArquivoBackupPadrao;
            Directory.CreateDirectory(Path.GetDirectoryName(arq)!);
            var backup = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var s in Servicos)
            {
                var v = LerStart(s);
                if (v is not null) backup[s] = v.Value;
            }
            File.WriteAllText(arq, JsonSerializer.Serialize(backup));
            int alterados = 0;
            foreach (var s in backup.Keys)
            {
                var r = ProcessoOculto.Executar("sc.exe", new[] { "config", s, "start=", "disabled" });
                if (r.Codigo == 0) alterados++;
            }
            ProcessoOculto.PowerShell("Disable-ScheduledTask -TaskPath '\\Microsoft\\Windows\\AppxDeploymentClient' -TaskName 'UCPD velocity' -ErrorAction SilentlyContinue");
            return new(true, $"Serviços do original: {alterados} de {backup.Count} existentes configurados como desativados.");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    /// <summary>Restaura o Start anterior de cada serviço do backup (ou demand para todos se não houver backup).</summary>
    public static ResultadoOtimizacaoSistema Restaurar(string? arquivoBackup = null)
    {
        try
        {
            var arq = arquivoBackup ?? ArquivoBackupPadrao;
            int restaurados = 0;
            if (File.Exists(arq))
            {
                var backup = JsonSerializer.Deserialize<Dictionary<string, int>>(File.ReadAllText(arq)) ?? new();
                foreach (var (s, start) in backup)
                {
                    var modo = start switch { 0 => "boot", 1 => "system", 2 => "auto", 3 => "demand", _ => "demand" };
                    var r = ProcessoOculto.Executar("sc.exe", new[] { "config", s, "start=", modo });
                    if (r.Codigo == 0) restaurados++;
                }
            }
            else
            {
                foreach (var s in Servicos)
                {
                    if (LerStart(s) is null) continue;
                    var r = ProcessoOculto.Executar("sc.exe", new[] { "config", s, "start=", "demand" });
                    if (r.Codigo == 0) restaurados++;
                }
            }
            ProcessoOculto.PowerShell("Enable-ScheduledTask -TaskPath '\\Microsoft\\Windows\\AppxDeploymentClient' -TaskName 'UCPD velocity' -ErrorAction SilentlyContinue");
            try { if (File.Exists(arq)) File.Delete(arq); } catch { }
            return new(true, $"Serviços restaurados: {restaurados}.");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }
}
