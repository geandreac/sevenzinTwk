using System.Text;
using Microsoft.Win32;

namespace Sevenzin.Diagnostics;

/// <summary>Ajuste "Tarefas agendadas" do modo original (02/12/2026): desativa 71 tarefas do Task Scheduler
/// via Schedule.Service (COM) dentro do PowerShell oculto, guardando em HKCU quais estavam ativas antes
/// (snapshot) para restaurar exatamente — mesma chave e nomes do original.</summary>
public static class TarefasAgendadasOriginais
{
    public static readonly IReadOnlyList<string> Tarefas = new[]
    {
        "\\Microsoft\\Windows\\Sysmain\\ResPriStaticDbSync", "\\Microsoft\\Windows\\Application Experience\\SdbinstMergeDbTask",
        "\\Microsoft\\Windows\\PushToInstall\\Registration", "\\Microsoft\\Windows\\NetTrace\\GatherNetworkInfo",
        "\\Microsoft\\Windows\\WaaSMedic\\PerformRemediation", "\\Microsoft\\Windows\\Autochk\\Proxy",
        "\\Microsoft\\Windows\\Kernel\\La57Cleanup", "\\Microsoft\\Windows\\DUSM\\dusmtask",
        "\\Microsoft\\Windows\\Printing\\EduPrintProv", "\\Microsoft\\Windows\\Printing\\PrintJobCleanupTask",
        "\\Microsoft\\Windows\\USB\\Usb-Notifications", "\\Microsoft\\Windows\\Flighting\\OneSettings\\RefreshCache",
        "\\Microsoft\\Windows\\Containers\\CmCleanup", "\\Microsoft\\Windows\\ApplicationData\\CleanupTemporaryState",
        "\\Microsoft\\Windows\\Input\\LocalUserSyncDataAvailable", "\\Microsoft\\Windows\\PerformanceTrace\\RequestTrace",
        "\\Microsoft\\Windows\\Flighting\\FeatureConfig\\UsageDataReceiver", "\\Microsoft\\Windows\\Active Directory Rights Management Services Client\\AD RMS Rights Policy Template Management (Manual)",
        "\\Microsoft\\Windows\\Feedback\\Siuf\\DmClient", "\\Microsoft\\Windows\\Feedback\\Siuf\\DmClientOnScenarioDownload",
        "\\Microsoft\\Windows\\Input\\InputSettingsRestoreDataAvailable", "\\Microsoft\\Windows\\Sustainability\\SustainabilityTelemetry",
        "\\Microsoft\\Windows\\Flighting\\FeatureConfig\\ReconcileFeatures", "\\Microsoft\\Windows\\Sustainability\\PowerGridForecastTask",
        "\\Microsoft\\Windows\\Input\\syncpensettings", "\\Microsoft\\Windows\\Input\\TouchPadSyncDataAvailable",
        "\\Microsoft\\Windows\\Input\\MouseSyncDataAvailable", "\\Microsoft\\Windows\\Input\\PenSyncDataAvailable",
        "\\Microsoft\\Windows\\Speech\\SpeechModelDownloadTask", "\\Microsoft\\Windows\\DiskFootprint\\StorageSense",
        "\\Microsoft\\Windows\\Shell\\ThemesSyncedImageDownload", "\\Microsoft\\Windows\\Flighting\\FeatureConfig\\UsageDataReporting",
        "\\Microsoft\\Windows\\Flighting\\FeatureConfig\\UsageDataFlushing", "\\Microsoft\\Windows\\Flighting\\FeatureConfig\\BootstrapUsageDataReporting",
        "\\Microsoft\\Windows\\Location\\Notifications", "\\Microsoft\\Windows\\Maps\\MapsToastTask",
        "\\Microsoft\\Windows\\RetailDemo\\CleanupOfflineContent", "\\Microsoft\\Windows\\Diagnosis\\Scheduled",
        "\\Microsoft\\Windows\\Application Experience\\PcaPatchDbTask", "\\Microsoft\\Windows\\DiskDiagnostic\\Microsoft-Windows-DiskDiagnosticDataCollector",
        "\\Microsoft\\Windows\\DiskFootprint\\Diagnostics", "\\Microsoft\\Windows\\Maintenance\\WinSAT",
        "\\Microsoft\\Windows\\Shell\\FamilySafetyMonitor", "\\Microsoft\\Windows\\Shell\\FamilySafetyRefreshTask",
        "\\Microsoft\\Windows\\PI\\Sqm-Tasks", "\\Microsoft\\Windows\\ApplicationData\\appuriverifierdaily",
        "\\Microsoft\\Windows\\Location\\WindowsActionDialog", "\\Microsoft\\Windows\\ApplicationData\\appuriverifierinstall",
        "\\Microsoft\\Windows\\Device Setup\\Metadata Refresh", "\\Microsoft\\Windows\\Management\\Provisioning\\Cellular",
        "\\Microsoft\\Windows\\PushToInstall\\LoginCheck", "\\Microsoft\\Windows\\Ras\\MobilityManager",
        "\\Microsoft\\Windows\\CloudExperienceHost\\CreateObjectTask", "\\Microsoft\\Windows\\ApplicationData\\DsSvcCleanup",
        "\\Microsoft\\Windows\\Application Experience\\StartupAppTask", "\\Microsoft\\Windows\\WDI\\ResolutionHost",
        "\\Microsoft\\Windows\\Windows Error Reporting\\QueueReporting", "\\Microsoft\\Windows\\SettingSync\\BackgroundUploadTask",
        "\\Microsoft\\Windows\\SettingSync\\NetworkStateChangeTask", "\\Microsoft\\Windows\\Shell\\sSyncedImageDownload",
        "\\Microsoft\\Windows\\RemoteAssistance\\RemoteAssistanceTask", "\\Microsoft\\Windows\\Wininet\\CacheTask",
        "\\Microsoft\\Windows\\Management\\Provisioning\\Logon", "\\Microsoft\\Windows\\Printing\\PrinterCleanupTask",
        "\\Microsoft\\Windows\\Diagnosis\\RecommendedTroubleshootingScanner", "\\Microsoft\\Windows\\DiskDiagnostic\\Microsoft-Windows-DiskDiagnosticResolver",
        "\\Microsoft\\Windows\\Application Experience\\MareBackup", "\\Microsoft\\Windows\\Customer Experience Improvement Program\\UsbCeip",
        "\\Microsoft\\Windows\\Customer Experience Improvement Program\\Consolidator", "\\Microsoft\\Windows\\DeviceDirectoryClient\\HandleWnsCommand",
        "\\Microsoft\\Windows\\Application Experience\\Microsoft Compatibility Appraiser",
    };

    public const string ChaveSnapshot = @"SOFTWARE\Classes\Interface\{9F8B4A2D-5C7E-4F1B-A6D0-8E3C4B7F1D2E}\ProxyStubClsid32";
    public const string CaminhoSnapshotPowerShell = @"HKCU:\SOFTWARE\Classes\Interface\{9F8B4A2D-5C7E-4F1B-A6D0-8E3C4B7F1D2E}\ProxyStubClsid32";
    public const string NomeMarcador = "SchedTasks";
    public const string NomeSnapshot = "SchedTasks.snap";

    static string Escapar(string s) => s.Replace("'", "''");

    /// <summary>Gera o script PowerShell de desativação (lógica literal do original). Puro/testável.</summary>
    public static string MontarScriptDesativar(IEnumerable<string>? tarefas = null)
    {
        var lista = (tarefas ?? Tarefas).ToList();
        var sb = new StringBuilder();
        sb.AppendLine("$ErrorActionPreference='SilentlyContinue'");
        sb.AppendLine("$svc = New-Object -ComObject Schedule.Service; $svc.Connect()");
        sb.AppendLine("$snap = New-Object System.Collections.Generic.List[string]");
        sb.AppendLine("$tasks = @(");
        for (int i = 0; i < lista.Count; i++)
            sb.AppendLine("  '" + Escapar(lista[i]) + "'" + (i < lista.Count - 1 ? "," : ""));
        sb.AppendLine(")");
        sb.AppendLine("foreach($full in $tasks){ try {");
        sb.AppendLine("  $i = $full.LastIndexOf('\\'); $folder = $full.Substring(0,$i); if([string]::IsNullOrEmpty($folder)){ $folder='\\' }; $name = $full.Substring($i+1)");
        sb.AppendLine("  $t = $svc.GetFolder($folder).GetTask($name)");
        sb.AppendLine("  if($t.Enabled){ try { $t.Enabled = $false; $snap.Add($full) } catch {} }");
        sb.AppendLine("} catch {} }");
        sb.AppendLine("New-Item -Path '" + CaminhoSnapshotPowerShell + "' -Force | Out-Null");
        sb.AppendLine("Set-ItemProperty -Path '" + CaminhoSnapshotPowerShell + "' -Name 'SchedTasks.snap' -Value ([string[]]$snap) -Type MultiString");
        return sb.ToString();
    }

    /// <summary>Gera o script PowerShell de restauração (habilita o snapshot ou, sem snapshot, a lista toda).</summary>
    public static string MontarScriptRestaurar(IEnumerable<string>? tarefas = null)
    {
        var lista = (tarefas ?? Tarefas).ToList();
        var sb = new StringBuilder();
        sb.AppendLine("$ErrorActionPreference='SilentlyContinue'");
        sb.AppendLine("$svc = New-Object -ComObject Schedule.Service; $svc.Connect()");
        sb.AppendLine("$snap = (Get-ItemProperty -Path '" + CaminhoSnapshotPowerShell + "' -Name 'SchedTasks.snap' -EA 0).'SchedTasks.snap'");
        sb.AppendLine("if(-not $snap -or $snap.Count -eq 0){ $snap = @(");
        for (int i = 0; i < lista.Count; i++)
            sb.AppendLine("  '" + Escapar(lista[i]) + "'" + (i < lista.Count - 1 ? "," : ""));
        sb.AppendLine(") }");
        sb.AppendLine("foreach($full in $snap){ if($full){ try {");
        sb.AppendLine("  $i = $full.LastIndexOf('\\'); $folder = $full.Substring(0,$i); if([string]::IsNullOrEmpty($folder)){ $folder='\\' }; $name = $full.Substring($i+1)");
        sb.AppendLine("  $svc.GetFolder($folder).GetTask($name).Enabled = $true");
        sb.AppendLine("} catch {} } }");
        sb.AppendLine("Remove-ItemProperty -Path '" + CaminhoSnapshotPowerShell + "' -Name 'SchedTasks.snap' -EA 0");
        return sb.ToString();
    }

    public static bool Aplicado()
    {
        try { using var k = Registry.CurrentUser.OpenSubKey(ChaveSnapshot); return k?.GetValue(NomeMarcador) is not null; }
        catch { return false; }
    }

    public static ResultadoOtimizacaoSistema Aplicar(int timeoutMs = 300000)
    {
        if (Aplicado()) return new(true, "Tarefas agendadas do original já estão desativadas.");
        try
        {
            var r = ProcessoOculto.PowerShell(MontarScriptDesativar(), timeoutMs);
            if (r.Codigo != 0) return new(false, "Falha ao desativar tarefas: " + (r.Erro.Length > 0 ? r.Erro.Trim() : $"código {r.Codigo}"));
            using (var k = Registry.CurrentUser.CreateSubKey(ChaveSnapshot, writable: true))
            {
                k?.SetValue(NomeMarcador, 1, RegistryValueKind.DWord);
                k?.SetValue(NomeMarcador + ".t", DateTime.UtcNow.ToString("o"), RegistryValueKind.String);
            }
            return new(true, "Tarefas agendadas do original desativadas (snapshot salvo para restauração).");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    public static ResultadoOtimizacaoSistema Restaurar(int timeoutMs = 300000)
    {
        if (!Aplicado()) return new(true, "Tarefas agendadas do original não estavam desativadas.");
        try
        {
            var r = ProcessoOculto.PowerShell(MontarScriptRestaurar(), timeoutMs);
            try
            {
                using var k = Registry.CurrentUser.OpenSubKey(ChaveSnapshot, writable: true);
                k?.DeleteValue(NomeMarcador, false);
                k?.DeleteValue(NomeMarcador + ".t", false);
                k?.DeleteValue(NomeSnapshot, false);
            }
            catch { }
            return r.Codigo == 0
                ? new(true, "Tarefas agendadas restauradas.")
                : new(false, "Falha ao restaurar tarefas: " + (r.Erro.Length > 0 ? r.Erro.Trim() : $"código {r.Codigo}"));
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }
}
