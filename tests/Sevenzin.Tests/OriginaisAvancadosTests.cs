using System.Text;
using Sevenzin.Diagnostics;
using Xunit;

namespace Sevenzin.Tests;

/// <summary>Módulos do "Sevenzin 2.0" embutidos no app: Serviços (49), Tarefas agendadas (71), Debloat (44),
/// Windows Defender completo (Seguro/Agressivo/Restaurar) e USB Power — listas e scripts literais do original.</summary>
public class OriginaisAvancadosTests
{
    [Fact]
    public void Servicos_lista_literal_de_49_e_amostra_de_estado()
    {
        Assert.Equal(49, ServicosOriginais.Servicos.Count);
        Assert.Equal(49, ServicosOriginais.Servicos.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.Equal(49, ServicosOriginais.Servicos.Distinct().Count());
        Assert.Contains("dmwappushservice", ServicosOriginais.Servicos);
        Assert.Contains("UCPD", ServicosOriginais.Servicos);
        Assert.Contains("TermService", ServicosOriginais.Servicos);
        Assert.Contains("NetBT", ServicosOriginais.Servicos);
        Assert.Contains("MicrosoftCopilotElevationService", ServicosOriginais.Servicos);
        Assert.Equal(new[] { "dmwappushservice", "diagsvc", "wercplsupport", "troubleshootingsvc" }, ServicosOriginais.ServicosAmostra);
        Assert.Equal(@"\Microsoft\Windows\AppxDeploymentClient", ServicosOriginais.CaminhoTarefaUcpd);
        Assert.Equal("UCPD velocity", ServicosOriginais.NomeTarefaUcpd);
    }

    [Fact]
    public void Tarefas_agendadas_lista_de_71_e_scripts_de_desativar_e_restaurar()
    {
        Assert.Equal(71, TarefasAgendadasOriginais.Tarefas.Count);
        Assert.Equal(71, TarefasAgendadasOriginais.Tarefas.Distinct().Count());
        Assert.Equal(@"\Microsoft\Windows\Sysmain\ResPriStaticDbSync", TarefasAgendadasOriginais.Tarefas[0]);
        Assert.Equal(@"\Microsoft\Windows\Application Experience\Microsoft Compatibility Appraiser", TarefasAgendadasOriginais.Tarefas[^1]);

        var desativar = TarefasAgendadasOriginais.MontarScriptDesativar();
        Assert.Contains("Schedule.Service", desativar);
        Assert.Contains("$t.Enabled = $false", desativar);
        Assert.Contains("SchedTasks.snap", desativar);
        Assert.Contains("HKCU:\\SOFTWARE\\Classes\\Interface\\{9F8B4A2D-5C7E-4F1B-A6D0-8E3C4B7F1D2E}\\ProxyStubClsid32", desativar);
        Assert.All(TarefasAgendadasOriginais.Tarefas, t => Assert.Contains("'" + t + "'", desativar));
        // passa pelo -EncodedCommand do ProcessoOculto sem estourar o limite de linha de comando do Windows
        Assert.True(Convert.ToBase64String(Encoding.Unicode.GetBytes(desativar)).Length < 30000);

        var restaurar = TarefasAgendadasOriginais.MontarScriptRestaurar();
        Assert.Contains("GetTask($name).Enabled = $true", restaurar);
        Assert.Contains("SchedTasks.snap", restaurar);
        Assert.Contains("Remove-ItemProperty", restaurar);
        Assert.All(TarefasAgendadasOriginais.Tarefas, t => Assert.Contains("'" + t + "'", restaurar));
        Assert.True(Convert.ToBase64String(Encoding.Unicode.GetBytes(restaurar)).Length < 30000);
    }

    [Fact]
    public void Debloat_lista_de_44_apps_e_script_sem_binario_externo()
    {
        Assert.Equal(44, DebloatAppxOriginal.Apps.Count);
        Assert.Equal(44, DebloatAppxOriginal.Apps.Select(a => a.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.All(DebloatAppxOriginal.Apps, a =>
        {
            Assert.False(string.IsNullOrWhiteSpace(a.Id));
            Assert.False(string.IsNullOrWhiteSpace(a.Nome));
        });
        Assert.Contains(DebloatAppxOriginal.Apps, a => a.Id == "Microsoft.BingNews" && a.StoreId == "9WZDNCRFHVFW");
        Assert.Contains(DebloatAppxOriginal.Apps, a => a.Id == "Microsoft.Copilot" && a.StoreId is null);
        Assert.Contains(DebloatAppxOriginal.Apps, a => a.Id == "Disney.37853FC22B2CE" && a.StoreId == "9NXQXXLFST89");

        var script = DebloatAppxOriginal.MontarScriptDesinstalar();
        Assert.Contains("Get-AppxProvisionedPackage", script);
        Assert.Contains("Remove-AppxProvisionedPackage", script);
        Assert.Contains("Get-AppxPackage -AllUsers", script);
        Assert.Contains("Remove-AppxPackage", script);
        Assert.Equal(44, script.Split("Try-Uninstall '").Length - 1);
        Assert.All(DebloatAppxOriginal.Apps, a => Assert.Contains("Try-Uninstall '" + a.Id + "*'", script));
        // não baixa MinSudo nem nenhum binário externo (divergência registrada do original)
        Assert.DoesNotContain("MinSudo", script, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("dropbox", script, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Defender_original_cobre_seguro_agressivo_e_restauracao_com_os_literais()
    {
        Assert.Equal(11, DefenderOriginal.EscritasSeguro.Count);
        Assert.Equal(11, DefenderOriginal.EscritasSeguro.Select(e => $"{e.Hive}|{e.Caminho}|{e.Nome}".ToLowerInvariant()).Distinct().Count());
        Assert.Contains(DefenderOriginal.EscritasSeguro, e => e.Nome == "DisableGenericRePorts" && e.Dword == 1);
        Assert.Contains(DefenderOriginal.EscritasSeguro, e => e.Nome == "ConfigureAppInstallControl" && e.Texto == "Anywhere");
        Assert.Contains(DefenderOriginal.EscritasSeguro, e => e.Hive == "HKCU" && e.Caminho.EndsWith(@"\Edge") && e.Texto == "0");

        Assert.Equal(16, DefenderOriginal.ServicosAgressivoStart4.Count);
        Assert.Equal(16, DefenderOriginal.ServicosAgressivoStart4.Distinct().Count());
        Assert.Contains("WinDefend", DefenderOriginal.ServicosAgressivoStart4);
        Assert.Contains("SecurityHealthService", DefenderOriginal.ServicosAgressivoStart4);
        Assert.Contains("wtd", DefenderOriginal.ServicosAgressivoStart4);

        Assert.Equal(5, DefenderOriginal.TarefasDefender.Count);
        Assert.All(DefenderOriginal.TarefasDefender, t => Assert.StartsWith(@"\Microsoft\Windows\", t));
        Assert.Equal(6, DefenderOriginal.ServicosParar.Count);

        Assert.Contains(DefenderOriginal.EscritasAgressivo, e => e.Nome == "TamperProtection" && e.Dword == 0);
        Assert.Contains(DefenderOriginal.EscritasAgressivo, e => e.Nome == "SettingsPageVisibility" && e.Texto == "hide:windowsdefender");
        Assert.Contains(DefenderOriginal.EscritasAgressivo, e => e.Caminho.EndsWith(@"\smartscreen.exe") && e.Nome == "Debugger");
        Assert.Contains(DefenderOriginal.EscritasAgressivo, e => e.Nome == "DisableRealtimeMonitoring" && e.Dword == 1);
        Assert.Equal(DefenderOriginal.EscritasAgressivo.Count,
            DefenderOriginal.EscritasAgressivo.Select(e => $"{e.Hive}|{e.Caminho}|{e.Nome}".ToLowerInvariant()).Distinct().Count());

        Assert.Equal(15, DefenderOriginal.RestauracaoServicos.Count);
        Assert.Equal(2, DefenderOriginal.RestauracaoServicos["WinDefend"]);
        Assert.Equal(5, DefenderOriginal.RestauracaoServicos["webthreatdefusersvc"]);
        Assert.Equal(0, DefenderOriginal.RestauracaoServicos["WdFilter"]);
        Assert.Equal(15, DefenderOriginal.RestauracaoServicos.Keys.Distinct(StringComparer.OrdinalIgnoreCase).Count());

        Assert.Contains(DefenderOriginal.EscritasRestauracao, e => e.Nome == "TamperProtection" && e.Dword == 5);
        Assert.Contains(DefenderOriginal.EscritasRestauracao, e => e.Caminho.EndsWith(@"\Explorer") && e.Nome == "SmartScreenEnabled" && e.Texto == "On");
        Assert.Contains(DefenderOriginal.EscritasRestauracao, e => e.Nome == "VerifiedAndReputablePolicyState" && e.Dword == 1);
        Assert.Equal(DefenderOriginal.EscritasRestauracao.Count,
            DefenderOriginal.EscritasRestauracao.Select(e => $"{e.Hive}|{e.Caminho}|{e.Nome}".ToLowerInvariant()).Distinct().Count());

        // script de persistência usa o comando literal do original (sc stop + reg add Start=4)
        Assert.Contains("sc.exe stop WinDefend", DefenderOriginal.ScriptPersistencia);
        Assert.Contains("WinDefend /v Start /t REG_DWORD /d 4", DefenderOriginal.ScriptPersistencia);
        Assert.Equal("Sevenzin-DefenderDisable", DefenderOriginal.TarefaPersistencia);
    }

    [Fact]
    public void Msi_irq_filtros_literais_e_formato_de_backup_do_original()
    {
        const string classeGpu = "{4d36e968-e325-11ce-bfc1-08002be10318}";
        const string classeUsb = "{36fc9e60-c465-11cf-8056-444553540000}";
        const string classeRede = "{4d36e972-e325-11ce-bfc1-08002be10318}";

        Assert.True(MsiIrqOriginal.EhGpuDedicada("NVIDIA GeForce RTX 4070", classeGpu));
        Assert.True(MsiIrqOriginal.EhGpuDedicada("AMD Radeon RX 7900 XTX", classeGpu));
        Assert.True(MsiIrqOriginal.EhGpuDedicada("NVIDIA GeForce GTX 1660 SUPER", classeGpu));
        Assert.False(MsiIrqOriginal.EhGpuDedicada("Intel(R) UHD Graphics 630", classeGpu));
        Assert.False(MsiIrqOriginal.EhGpuDedicada("Intel(R) HD Graphics 530", classeGpu));
        Assert.False(MsiIrqOriginal.EhGpuDedicada("AMD Radeon(TM) Graphics", classeGpu));
        Assert.False(MsiIrqOriginal.EhGpuDedicada("AMD Radeon Vega 8 Graphics", classeGpu));
        Assert.False(MsiIrqOriginal.EhGpuDedicada("NVIDIA GeForce RTX 4070", classeRede));

        Assert.True(MsiIrqOriginal.EhControladorUsb("Intel(R) USB 3.1 eXtensible Host Controller - 1.10", classeUsb));
        Assert.True(MsiIrqOriginal.EhControladorUsb("AMD USB 3.10 XHCI Host Controller", classeUsb));
        Assert.False(MsiIrqOriginal.EhControladorUsb("USB Root Hub", classeUsb));
        Assert.False(MsiIrqOriginal.EhControladorUsb("Intel(R) USB 3.1 eXtensible Host Controller", classeGpu));

        Assert.True(MsiIrqOriginal.EhAdaptadorRede("Realtek PCIe GbE Family Controller", classeRede));
        Assert.False(MsiIrqOriginal.EhAdaptadorRede("Microsoft Wi-Fi Direct Virtual Adapter", classeRede));
        Assert.False(MsiIrqOriginal.EhAdaptadorRede("WAN Miniport (IP)", classeRede));
        Assert.False(MsiIrqOriginal.EhAdaptadorRede("Bluetooth Device (Personal Area Network)", classeRede));
        Assert.False(MsiIrqOriginal.EhAdaptadorRede("TAP VPN Adapter", classeRede));

        Assert.True(MsiIrqOriginal.EhAudio("Realtek High Definition Audio"));
        Assert.False(MsiIrqOriginal.EhAudio("NVIDIA GeForce RTX 4070"));
        Assert.Equal("NVIDIA GeForce RTX 4070", MsiIrqOriginal.NomeCurto("@oem12.inf,%nvidia_dev%;NVIDIA GeForce RTX 4070"));
        Assert.Equal("Som", MsiIrqOriginal.NomeCurto("Som"));

        // backup no mesmo formato/campos do msi_backup.json do original
        var d = new DispositivoMsiIrq("RTX 4070", "Dedicated GPU",
            @"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Enum\PCI\VEN_10DE&DEV_2786\4&1", 1, null, null, 0);
        var json = System.Text.Json.JsonSerializer.Serialize(new[] { d });
        foreach (var campo in new[] { "DeviceName", "DeviceType", "RegistryPath", "MSISupported", "MessageNumberLimit", "DevicePriority", "DevicePolicy" })
            Assert.Contains($"\"{campo}\"", json);
        var lido = System.Text.Json.JsonSerializer.Deserialize<List<DispositivoMsiIrq>>(json,
            new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        Assert.Single(lido);
        Assert.Equal(d, lido[0]);
        Assert.Equal(@"SYSTEM\CurrentControlSet\Enum\PCI", MsiIrqOriginal.ChavePci);
        Assert.Equal(@"SOFTWARE\MSIIRQ", MsiIrqOriginal.ChaveMarcador);
    }

    [Fact]
    public void Win32_priority_presets_literais_do_original()
    {
        Assert.Equal(5, Win32PrioridadeOriginal.Presets.Count);
        Assert.Equal(new[] { 0x1A, 0x2A, 0x26, 0x28, 0x0FFFF311 }, Win32PrioridadeOriginal.Presets.Select(p => p.Valor));
        Assert.Equal("priority-separation-26", Win32PrioridadeOriginal.Presets[0].IdCatalogo);
        Assert.Equal("priority-separation", Win32PrioridadeOriginal.Presets[2].IdCatalogo);
        var t = Win32PrioridadeOriginal.ObterTweak(Win32PrioridadeOriginal.Presets[1]);
        Assert.Equal("win32-priority-2A", t.Id);
        Assert.Equal(0x2A, t.ValorOtimizado);
        Assert.Equal(Colmeia.MaquinaLocal, t.Colmeia);
        Assert.Equal(@"SYSTEM\CurrentControlSet\Control\PriorityControl", t.Caminho);
        Assert.Equal("Win32PrioritySeparation", t.NomeValor);
        Assert.True(t.ExigeAdmin);
        // 1A/26 reutilizam o tweak do catálogo
        Assert.Equal("priority-separation-26", Win32PrioridadeOriginal.ObterTweak(Win32PrioridadeOriginal.Presets[0]).Id);
        Assert.Equal("priority-separation", Win32PrioridadeOriginal.ObterTweak(Win32PrioridadeOriginal.Presets[2]).Id);
    }

    [Fact]
    public void Usb_power_usa_os_cinco_valores_literais_do_original()
    {
        Assert.Equal(new[] { "EnhancedPowerManagementEnabled" }, UsbPowerOriginal.ValoresDispositivo);
        Assert.Equal(new[] { "AllowIdleIrpInD3", "EnableSelectiveSuspend", "SelectiveSuspendEnabled", "SelectiveSuspendOn" }, UsbPowerOriginal.ValoresDeviceParameters);
        Assert.Equal(@"SYSTEM\CurrentControlSet\Enum\USB", UsbPowerOriginal.ChaveUsb);
        Assert.Equal(@"SOFTWARE\USBPowerTweak", UsbPowerOriginal.ChaveMarcador);
    }
}
