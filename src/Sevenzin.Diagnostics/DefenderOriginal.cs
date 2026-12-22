using Microsoft.Win32;

namespace Sevenzin.Diagnostics;

public enum TipoEscritaDefender { Dword, String, Apagar }

/// <summary>Uma escrita/remoção de registro do "Win Defender" do modo original (Hive: HKLM ou HKCU).</summary>
public sealed record EscritaDefender(string Hive, string Caminho, string Nome, TipoEscritaDefender Tipo, int Dword = 0, string Texto = "");

/// <summary>
/// "Windows Defender" do modo original (02/12/2026): modos Seguro e Agressivo, com restauração completa.
/// Valores literais do código descompilado (<c>_0005_2008</c>, <c>_000F_2008</c>, <c>_0008_2003</c>).
/// Única divergência: a tarefa de persistência chama-se <c>Sevenzin-DefenderDisable</c> e o script fica em
/// <c>%ProgramData%\Sevenzin\defender-disable.ps1</c> (o original usava "Programas do modo original"/"honestOS-…");
/// não baixamos o MinSudo externo do original — as gravações usam a elevação do próprio app.
/// </summary>
public static class DefenderOriginal
{
    public const string HiveHklm = "HKLM";
    public const string HiveHkcu = "HKCU";
    public const string ChaveEstado = @"SOFTWARE\WinDefenderTweak";
    public const string TarefaPersistencia = "Sevenzin-DefenderDisable";

    public static readonly IReadOnlyList<EscritaDefender> EscritasSeguro = new[]
    {
        new EscritaDefender(HiveHklm, @"Software\Policies\Microsoft\Windows Defender\Reporting", "DisableGenericRePorts", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"Software\Policies\Microsoft\Windows Defender\Signature Updates", "DisableScheduledSignatureUpdateOnBattery", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Spynet", "SubmitSamplesConsent", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Spynet", "SpyNetReporting", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SYSTEM\CurrentControlSet\Control\WMI\Autologger\DefenderApiLogger", "Start", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SYSTEM\CurrentControlSet\Control\WMI\Autologger\DefenderAuditLogger", "Start", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"Software\Policies\Microsoft\Windows Defender\SmartScreen", "ConfigureAppInstallControlEnabled", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"Software\Policies\Microsoft\Windows Defender\SmartScreen", "ConfigureAppInstallControl", TipoEscritaDefender.String, 0, "Anywhere"),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows Defender Security Center\Systray", "HideSystray", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHkcu, @"SOFTWARE\Microsoft\Edge", "SmartScreenEnabled", TipoEscritaDefender.String, 0, "0"),
        new EscritaDefender(HiveHkcu, @"SOFTWARE\Microsoft\Windows\CurrentVersion\AppHost", "EnableWebContentEvaluation", TipoEscritaDefender.Dword, 0),
    };

    public static readonly IReadOnlyList<string> ServicosAgressivoStart4 = new[]
    {
        "WinDefend", "WdFilter", "WdBoot", "WdNisDrv", "WdNisSvc", "MDCoreSvc", "Sense", "MsSecCore",
        "wscsvc", "MsSecWfp", "MsSecFlt", "SgrmBroker", "wtd", "webthreatdefusersvc", "webthreatdefsvc",
        "SecurityHealthService",
    };

    public static readonly IReadOnlyList<EscritaDefender> EscritasAgressivo = new[]
    {
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Features", "TamperProtection", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows Defender", "DisableAntiSpyware", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows Defender", "DisableAntiVirus", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender", "DisableAntiSpyware", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender", "DisableAntiVirus", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Real-Time Protection", "DisableBehaviorMonitoring", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Real-Time Protection", "DisableIOAVProtection", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Real-Time Protection", "DisableOnAccessProtection", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Real-Time Protection", "DisableScanOnRealtimeEnable", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows Defender\Real-Time Protection", "DisableRealtimeMonitoring", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Spynet", "SubmitSamplesConsent", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Spynet", "SpyNetReporting", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Spynet", "DisableBlockAtFirstSeen", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\WTDS\Components", "ServiceEnabled", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\WTDS\Components", "CaptureThreatWindow", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\WTDS\Components", "NotifyMalicious", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\WTDS\Components", "NotifyPasswordReuse", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\WTDS\Components", "NotifyUnsafeApp", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows\WTDS\Components", "ServiceEnabled", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows\WTDS\Components", "CaptureThreatWindow", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows\WTDS\Components", "NotifyMalicious", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows\WTDS\Components", "NotifyPasswordReuse", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows\WTDS\Components", "NotifyUnsafeApp", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\WTDS\FeatureFlags", "BlockUxDisabled", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\WTDS\FeatureFlags", "TelemetryCallsEnabled", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer", "SmartScreenEnabled", TipoEscritaDefender.String, 0, "Off"),
        new EscritaDefender(HiveHklm, @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Explorer", "SmartScreenEnabled", TipoEscritaDefender.String, 0, "Off"),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows\System", "EnableSmartScreen", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows\System", "ShellSmartScreenLevel", TipoEscritaDefender.String, 0, "Warn"),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\AppHost", "Enabled", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\AppHost", "PreventOverride", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows\CurrentVersion\AppHost", "EnableWebContentEvaluation", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer", "AicEnabled", TipoEscritaDefender.String, 0, "Anywhere"),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\smartscreen.exe", "Debugger", TipoEscritaDefender.String, 0, @"%SYSTEMROOT%\System32\taskkill.exe"),
        new EscritaDefender(HiveHklm, @"SYSTEM\CurrentControlSet\Control\CI\Policy", "VerifiedAndReputablePolicyState", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", "SecurityHealth", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", "WindowsDefender", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SYSTEM\CurrentControlSet\Control\WMI\Autologger\DefenderApiLogger", "Start", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SYSTEM\CurrentControlSet\Control\WMI\Autologger\DefenderAuditLogger", "Start", TipoEscritaDefender.Dword, 0),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Explorer", "SettingsPageVisibility", TipoEscritaDefender.String, 0, "hide:windowsdefender"),
    };

    public static readonly IReadOnlyList<string> ServicosParar = new[]
    {
        "MDCoreSvc", "WinDefend", "WdNisSvc", "Sense", "SecurityHealthService", "wscsvc",
    };

    public static readonly IReadOnlyList<string> TarefasDefender = new[]
    {
        @"\Microsoft\Windows\Windows Defender\Windows Defender Cache Maintenance",
        @"\Microsoft\Windows\Windows Defender\Windows Defender Cleanup",
        @"\Microsoft\Windows\Windows Defender\Windows Defender Scheduled Scan",
        @"\Microsoft\Windows\Windows Defender\Windows Defender Verification",
        @"\Microsoft\Windows\ExploitGuard\ExploitGuard MDM policy Refresh",
    };

    public static readonly IReadOnlyList<EscritaDefender> EscritasRestauracao = new[]
    {
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Features", "TamperProtection", TipoEscritaDefender.Dword, 5),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows Defender", "DisableAntiSpyware", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows Defender", "DisableAntiVirus", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender", "DisableAntiSpyware", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender", "DisableAntiVirus", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Real-Time Protection", "DisableBehaviorMonitoring", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Real-Time Protection", "DisableIOAVProtection", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Real-Time Protection", "DisableOnAccessProtection", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Real-Time Protection", "DisableScanOnRealtimeEnable", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Spynet", "SubmitSamplesConsent", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Spynet", "SpyNetReporting", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows Defender\Spynet", "DisableBlockAtFirstSeen", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"Software\Policies\Microsoft\Windows Defender\Reporting", "DisableGenericRePorts", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"Software\Policies\Microsoft\Windows Defender\Signature Updates", "DisableScheduledSignatureUpdateOnBattery", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"Software\Policies\Microsoft\Windows Defender\SmartScreen", "ConfigureAppInstallControlEnabled", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"Software\Policies\Microsoft\Windows Defender\SmartScreen", "ConfigureAppInstallControl", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows Defender Security Center\Systray", "HideSystray", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHkcu, @"SOFTWARE\Microsoft\Edge", "SmartScreenEnabled", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHkcu, @"SOFTWARE\Microsoft\Windows\CurrentVersion\AppHost", "EnableWebContentEvaluation", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\WTDS\Components", "ServiceEnabled", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\WTDS\Components", "CaptureThreatWindow", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\WTDS\Components", "NotifyMalicious", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\WTDS\Components", "NotifyPasswordReuse", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\WTDS\Components", "NotifyUnsafeApp", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows\WTDS\Components", "ServiceEnabled", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows\WTDS\Components", "CaptureThreatWindow", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows\WTDS\Components", "NotifyMalicious", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows\WTDS\Components", "NotifyPasswordReuse", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows\WTDS\Components", "NotifyUnsafeApp", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\WTDS\FeatureFlags", "BlockUxDisabled", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\WTDS\FeatureFlags", "TelemetryCallsEnabled", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer", "SmartScreenEnabled", TipoEscritaDefender.String, 0, "On"),
        new EscritaDefender(HiveHklm, @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Explorer", "SmartScreenEnabled", TipoEscritaDefender.String, 0, "On"),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows\System", "EnableSmartScreen", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows\System", "ShellSmartScreenLevel", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\AppHost", "Enabled", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\AppHost", "PreventOverride", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Policies\Microsoft\Windows\CurrentVersion\AppHost", "EnableWebContentEvaluation", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer", "AicEnabled", TipoEscritaDefender.Apagar),
        new EscritaDefender(HiveHklm, @"SYSTEM\CurrentControlSet\Control\CI\Policy", "VerifiedAndReputablePolicyState", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"SYSTEM\CurrentControlSet\Control\WMI\Autologger\DefenderApiLogger", "Start", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"SYSTEM\CurrentControlSet\Control\WMI\Autologger\DefenderAuditLogger", "Start", TipoEscritaDefender.Dword, 1),
        new EscritaDefender(HiveHklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Explorer", "SettingsPageVisibility", TipoEscritaDefender.Apagar),
    };

    public static readonly IReadOnlyDictionary<string, int> RestauracaoServicos = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
    {
        ["WinDefend"] = 2, ["WdFilter"] = 0, ["WdBoot"] = 0, ["WdNisDrv"] = 3, ["WdNisSvc"] = 3,
        ["MDCoreSvc"] = 3, ["Sense"] = 3, ["MsSecCore"] = 3, ["wscsvc"] = 2, ["MsSecWfp"] = 0,
        ["MsSecFlt"] = 0, ["SgrmBroker"] = 3, ["webthreatdefsvc"] = 3, ["webthreatdefusersvc"] = 5,
        ["SecurityHealthService"] = 3,
    };

    internal static string CaminhoScriptPersistencia => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Sevenzin", "defender-disable.ps1");

    /// <summary>Lê o marcador do original (HKLM\SOFTWARE\WinDefenderTweak: Applied e Mode="Safe"/"Aggressive").</summary>
    public static (bool Aplicado, string? Modo) Estado()
    {
        try
        {
            using var k = Registry.LocalMachine.OpenSubKey(ChaveEstado);
            if (k is null) return (false, null);
            return (k.GetValue("Applied") is not null, k.GetValue("Mode") as string);
        }
        catch { return (false, null); }
    }

    static RegistryKey Raiz(string hive) => hive == HiveHkcu ? Registry.CurrentUser : Registry.LocalMachine;

    static int AplicarEscritas(IEnumerable<EscritaDefender> escritas)
    {
        int falhas = 0;
        foreach (var e in escritas)
        {
            try
            {
                switch (e.Tipo)
                {
                    case TipoEscritaDefender.Dword:
                        using (var k = Raiz(e.Hive).CreateSubKey(e.Caminho, writable: true)) k?.SetValue(e.Nome, e.Dword, RegistryValueKind.DWord);
                        break;
                    case TipoEscritaDefender.String:
                        using (var k = Raiz(e.Hive).CreateSubKey(e.Caminho, writable: true)) k?.SetValue(e.Nome, e.Texto, RegistryValueKind.String);
                        break;
                    default:
                        using (var k = Raiz(e.Hive).OpenSubKey(e.Caminho, writable: true)) k?.DeleteValue(e.Nome, false);
                        break;
                }
            }
            catch { falhas++; }
        }
        return falhas;
    }

    static void Marcar(string modo)
    {
        try
        {
            using var k = Registry.LocalMachine.CreateSubKey(ChaveEstado, writable: true);
            k?.SetValue("Applied", 1, RegistryValueKind.DWord);
            k?.SetValue("Mode", modo, RegistryValueKind.String);
        }
        catch { }
    }

    static void ApagarSubChave(string caminho)
    {
        try { Registry.LocalMachine.DeleteSubKeyTree(caminho, false); } catch { }
    }

    public static string ScriptPersistencia => OtimizacoesSistema.ScriptDefenderAgressivo;

    /// <summary>Modo Seguro literal do original (11 escritas de política/reputação; não mexe em serviços).</summary>
    public static ResultadoOtimizacaoSistema AplicarSeguro()
    {
        try
        {
            int falhas = AplicarEscritas(EscritasSeguro);
            Marcar("Safe");
            return new(true, falhas == 0
                ? "Win Defender (Seguro) aplicado (11 valores literais do original)."
                : $"Win Defender (Seguro) aplicado com {falhas} escrita(s) bloqueada(s) (ex.: Proteção contra adulteração).");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    /// <summary>Modo Agressivo literal do original: políticas, 16 serviços Start=4, tarefas, IFEO, parada e persistência.</summary>
    public static ResultadoOtimizacaoSistema AplicarAgressivo()
    {
        try
        {
            int falhas = AplicarEscritas(EscritasAgressivo);
            foreach (var s in ServicosAgressivoStart4)
            {
                try
                {
                    using var k = Registry.LocalMachine.CreateSubKey($@"SYSTEM\CurrentControlSet\Services\{s}", writable: true);
                    k?.SetValue("Start", 4, RegistryValueKind.DWord);
                }
                catch { falhas++; }
            }
            ProcessoOculto.Executar("taskkill.exe", new[] { "/f", "/im", "smartscreen.exe" }, 20000);
            foreach (var s in ServicosParar) ProcessoOculto.Executar("sc.exe", new[] { "stop", s }, 30000);
            foreach (var t in TarefasDefender)
                ProcessoOculto.Executar("schtasks.exe", new[] { "/change", "/tn", t, "/disable" }, 30000);
            CriarTarefaPersistencia();
            Marcar("Aggressive");
            return new(true, falhas == 0
                ? "Win Defender (Agressivo) aplicado: políticas, 16 serviços Start=4, tarefas desativadas e tarefa de persistência criada. Reinicie para efeito completo."
                : $"Win Defender (Agressivo) aplicado com {falhas} escrita(s) bloqueada(s) (ex.: Proteção contra adulteração).");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    static void CriarTarefaPersistencia()
    {
        try
        {
            var script = CaminhoScriptPersistencia;
            Directory.CreateDirectory(Path.GetDirectoryName(script)!);
            File.WriteAllText(script, ScriptPersistencia);
            ProcessoOculto.Executar("schtasks.exe", new[]
            {
                "/create", "/ru", "SYSTEM", "/rl", "HIGHEST", "/sc", "ONSTART", "/tn", TarefaPersistencia,
                "/tr", $"powershell.exe -NonInteractive -ExecutionPolicy Bypass -WindowStyle Hidden -File \"{script}\"", "/f",
            }, 30000);
        }
        catch { }
    }

    /// <summary>Restauração literal do original: apaga políticas, reabilita serviços/tarefas e Set-MpPreference 1/2.</summary>
    public static ResultadoOtimizacaoSistema Restaurar()
    {
        try
        {
            ProcessoOculto.Executar("schtasks.exe", new[] { "/delete", "/tn", TarefaPersistencia, "/f" }, 30000);
            try { if (File.Exists(CaminhoScriptPersistencia)) File.Delete(CaminhoScriptPersistencia); } catch { }
            int falhas = AplicarEscritas(EscritasRestauracao);
            ApagarSubChave(@"SOFTWARE\Policies\Microsoft\Windows Defender\Real-Time Protection");
            ApagarSubChave(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\smartscreen.exe");
            foreach (var (svc, start) in RestauracaoServicos)
            {
                try
                {
                    using var k = Registry.LocalMachine.CreateSubKey($@"SYSTEM\CurrentControlSet\Services\{svc}", writable: true);
                    k?.SetValue("Start", start, RegistryValueKind.DWord);
                }
                catch { falhas++; }
            }
            foreach (var t in TarefasDefender)
                ProcessoOculto.Executar("schtasks.exe", new[] { "/change", "/tn", t, "/enable" }, 30000);
            ProcessoOculto.Executar("sc.exe", new[] { "config", "WinDefend", "start=", "auto" }, 30000);
            ProcessoOculto.Executar("sc.exe", new[] { "config", "wscsvc", "start=", "auto" }, 30000);
            ProcessoOculto.Executar("sc.exe", new[] { "start", "WinDefend" }, 30000);
            ProcessoOculto.Executar("sc.exe", new[] { "start", "SecurityHealthService" }, 30000);
            ProcessoOculto.Executar("sc.exe", new[] { "start", "wscsvc" }, 30000);
            ProcessoOculto.PowerShell("Set-MpPreference -SubmitSamplesConsent 1 -ErrorAction SilentlyContinue; Set-MpPreference -MAPSReporting 2 -ErrorAction SilentlyContinue", 60000);
            try { Registry.LocalMachine.DeleteSubKeyTree(ChaveEstado, false); } catch { }
            return new(true, falhas == 0
                ? "Win Defender restaurado ao padrão do Windows."
                : $"Win Defender restaurado com {falhas} escrita(s) bloqueada(s).");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }
}
