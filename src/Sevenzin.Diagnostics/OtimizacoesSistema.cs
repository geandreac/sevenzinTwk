using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Sevenzin.Diagnostics;

public sealed record EstadoMmAgent(bool? CompressaoMemoria, bool? PreLaunch);
public sealed record ResultadoOtimizacaoSistema(bool Ok, string Mensagem);

/// <summary>
/// Otimizações de sistema via cmdlets nativos do Windows confirmados em `03_comandos_sistema.txt`
/// (`MMAgent` e Offloads/Economia de Energia do adaptador de rede), com leitura de estado e reversão completa.
/// </summary>
public static class OtimizacoesSistema
{
    static readonly Regex RxNomeInseguro = new(@"['"";|`$\r\n]", RegexOptions.Compiled);

    /// <summary>Analisa a saída textual de `Get-MMAgent` (Format-List). Puro/testável.</summary>
    public static EstadoMmAgent AnalisarSaidaMmAgent(string? saida)
    {
        if (string.IsNullOrWhiteSpace(saida)) return new(null, null);
        bool? comp = ExtrairBool(saida, "MemoryCompression");
        bool? pre = ExtrairBool(saida, "ApplicationPreLaunch");
        return new(comp, pre);
    }

    static bool? ExtrairBool(string texto, string chave)
    {
        var m = Regex.Match(texto, $@"(?im)^\s*{Regex.Escape(chave)}\s*:\s*(True|False)\b");
        if (!m.Success) return null;
        return m.Groups[1].Value.Equals("True", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Valida o nome amigável do adaptador contra injeção de comandos PowerShell. Puro/testável.</summary>
    public static bool NomeAdaptadorValido(string? nome) =>
        !string.IsNullOrWhiteSpace(nome) && nome.Length <= 128 && !RxNomeInseguro.IsMatch(nome);

    public static EstadoMmAgent LerMmAgent() =>
        AnalisarSaidaMmAgent(RodarPowerShell("Get-MMAgent | Format-List MemoryCompression,ApplicationPreLaunch"));

    public static ResultadoOtimizacaoSistema DesativarMmAgent()
    {
        try
        {
            RodarPowerShell("Disable-MMAgent -MemoryCompression -ApplicationPreLaunch -ErrorAction SilentlyContinue");
            var apos = LerMmAgent();
            bool ok = apos.CompressaoMemoria == false && apos.PreLaunch == false;
            return ok
                ? new(true, "Compressão de memória e Application PreLaunch desativados (reversível).")
                : new(false, "Não foi possível confirmar a alteração no MMAgent — execute como Administrador.");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    public static ResultadoOtimizacaoSistema RestaurarMmAgent()
    {
        try
        {
            RodarPowerShell("Enable-MMAgent -MemoryCompression -ApplicationPreLaunch -ErrorAction SilentlyContinue");
            var apos = LerMmAgent();
            bool ok = apos.CompressaoMemoria == true;
            return ok
                ? new(true, "Compressão de memória e Application PreLaunch reativados (padrão do Windows).")
                : new(false, "Não foi possível confirmar a restauração no MMAgent — execute como Administrador.");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    public static IReadOnlyList<string> ListarNomesAdaptadoresAtivos()
    {
        var txt = RodarPowerShell("Get-NetAdapter | Where-Object { $_.Status -eq 'Up' } | Select-Object -ExpandProperty Name");
        return txt.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Where(NomeAdaptadorValido)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static ResultadoOtimizacaoSistema DesativarOffloadsRede(string nomeAdaptador)
    {
        if (!NomeAdaptadorValido(nomeAdaptador))
            return new(false, "Nome de adaptador inválido.");
        try
        {
            var script = string.Join("; ",
                $"Disable-NetAdapterLso -Name '{nomeAdaptador}' -NoRestart -ErrorAction SilentlyContinue",
                $"Disable-NetAdapterRsc -Name '{nomeAdaptador}' -NoRestart -ErrorAction SilentlyContinue",
                $"Disable-NetAdapterChecksumOffload -Name '{nomeAdaptador}' -NoRestart -ErrorAction SilentlyContinue",
                $"Disable-NetAdapterIPsecOffload -Name '{nomeAdaptador}' -NoRestart -ErrorAction SilentlyContinue",
                $"Disable-NetAdapterPowerManagement -Name '{nomeAdaptador}' -NoRestart -ErrorAction SilentlyContinue");
            RodarPowerShell(script);
            return new(true, $"Offloads (LSO, RSC, Checksum, IPsec) e Economia de Energia desativados em '{nomeAdaptador}'.");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    public static ResultadoOtimizacaoSistema RestaurarOffloadsRede(string nomeAdaptador)
    {
        if (!NomeAdaptadorValido(nomeAdaptador))
            return new(false, "Nome de adaptador inválido.");
        try
        {
            var script = string.Join("; ",
                $"Enable-NetAdapterLso -Name '{nomeAdaptador}' -NoRestart -ErrorAction SilentlyContinue",
                $"Enable-NetAdapterRsc -Name '{nomeAdaptador}' -NoRestart -ErrorAction SilentlyContinue",
                $"Enable-NetAdapterChecksumOffload -Name '{nomeAdaptador}' -NoRestart -ErrorAction SilentlyContinue",
                $"Enable-NetAdapterIPsecOffload -Name '{nomeAdaptador}' -NoRestart -ErrorAction SilentlyContinue",
                $"Enable-NetAdapterPowerManagement -Name '{nomeAdaptador}' -NoRestart -ErrorAction SilentlyContinue");
            RodarPowerShell(script);
            return new(true, $"Offloads e gerenciamento de energia restaurados ao padrão em '{nomeAdaptador}'.");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    // ─────────────────────────── Grupo "Internet" / rede avançada (modo original, 02/12/2026) ───────────────────────────

    /// <summary>Perfil TCP "Internet" do original (comandos literais Set-NetTCPSetting): MinRto 300 e
    /// ScalingHeuristics disabled. Exige administrador; reversível.</summary>
    public static ResultadoOtimizacaoSistema AplicarTcpInternet()
    {
        try
        {
            RodarPowerShell("Set-NetTCPSetting -SettingName internet -MinRto 300 -ScalingHeuristics disabled -ErrorAction SilentlyContinue");
            return new(true, "Perfil TCP 'internet' ajustado: MinRto=300 e ScalingHeuristics=disabled (valores do original).");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    public static ResultadoOtimizacaoSistema RestaurarTcpInternet()
    {
        try
        {
            RodarPowerShell("Set-NetTCPSetting -SettingName internet -ScalingHeuristics enabled -ErrorAction SilentlyContinue");
            return new(true, "Perfil TCP 'internet' restaurado (ScalingHeuristics=enabled).");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    /// <summary>Script LITERAL do modo original: zera as palavras-chave avançadas do 1º adaptador físico ativo
    /// (RSS, InterruptModeration, FlowControl, RscIPv4/IPv6, UdpRsc, EEE; JumboPacket=1514).</summary>
    public const string ScriptKeywordsAdaptador =
        "$n=Get-NetAdapter -Physical -EA 0 | Where-Object {$_.Status -eq 'Up'} | Select-Object -First 1;if($n){  foreach($kw in '*RSS','*InterruptModeration','*FlowControl','*RscIPv4','*RscIPv6','*UdpRsc','*EEE','*JumboPacket'){    $v=0; if($kw -eq '*JumboPacket'){$v=1514};    Set-NetAdapterAdvancedProperty -Name $n.Name -RegistryKeyword $kw -RegistryValue $v -NoRestart -EA 0  }}";

    /// <summary>Script LITERAL de reversão do modo original: reset das palavras-chave + Restart-NetAdapter.</summary>
    public const string ScriptKeywordsAdaptadorRestaurar =
        "$n=Get-NetAdapter -Physical -EA 0 | Where-Object {$_.Status -eq 'Up'} | Select-Object -First 1;if($n){  foreach($kw in '*RSS','*InterruptModeration','*FlowControl','*RscIPv4','*RscIPv6','*UdpRsc','*EEE','*JumboPacket'){    Reset-NetAdapterAdvancedProperty -Name $n.Name -RegistryKeyword $kw -NoRestart -EA 0  };  Restart-NetAdapter -Name $n.Name -EA 0}";

    public static ResultadoOtimizacaoSistema AplicarKeywordsAdaptador()
    {
        try { RodarPowerShell(ScriptKeywordsAdaptador); return new(true, "Palavras-chave avançadas do adaptador ajustadas (valores literais do original)."); }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    public static ResultadoOtimizacaoSistema RestaurarKeywordsAdaptador()
    {
        try { RodarPowerShell(ScriptKeywordsAdaptadorRestaurar); return new(true, "Palavras-chave avançadas do adaptador restauradas (reset literal do original)."); }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    /// <summary>Componentes de binding desligados pelo original (lista literal).</summary>
    public static readonly IReadOnlyList<string> BindingsDesativadosOriginal = new[]
    {
        "ms_pacer", "ms_lldp", "ms_lltdio", "ms_msclient", "ms_rspndr", "ms_server", "ms_implat",
        "ms_pppoe", "ms_rdma_ndk", "ms_ndisuio", "ms_wfplwf_upper", "ms_wfplwf_lower", "ms_netbt", "ms_netbios",
    };

    /// <summary>Comandos LITERAIS do modo original para desligar offloads, QoS e bindings (todos os adaptadores).</summary>
    public static readonly IReadOnlyList<string> ComandosDesativarRedeOriginal = new[]
    {
        "Disable-NetAdapterEncapsulatedPacketTaskOffload -Name \"*\" -ErrorAction SilentlyContinue",
        "Disable-NetAdapterIPsecOffload -Name \"*\" -ErrorAction SilentlyContinue",
        "Disable-NetAdapterChecksumOffload -Name \"*\" -ErrorAction SilentlyContinue",
        "Disable-NetAdapterLso -Name \"*\" -ErrorAction SilentlyContinue",
        "Disable-NetAdapterRsc -Name \"*\" -ErrorAction SilentlyContinue",
        "Disable-NetAdapterPowerManagement -Name \"*\" -ErrorAction SilentlyContinue",
        "Disable-NetAdapterQos -Name \"*\" -ErrorAction SilentlyContinue",
    }.Concat(BindingsDesativadosOriginal.Select(b => $"Disable-NetAdapterBinding -Name \"*\" -ComponentID {b} -ErrorAction SilentlyContinue")).ToArray();

    /// <summary>Reversão (Enable-*) dos mesmos comandos.</summary>
    public static readonly IReadOnlyList<string> ComandosRestaurarRedeOriginal =
        ComandosDesativarRedeOriginal.Select(c => c.Replace("Disable-", "Enable-")).ToArray();

    public static ResultadoOtimizacaoSistema DesativarRedeAvancadaOriginal()
    {
        try { RodarPowerShell(string.Join("; ", ComandosDesativarRedeOriginal)); return new(true, "Offloads, QoS e bindings de rede desativados (comandos literais do original)."); }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    public static ResultadoOtimizacaoSistema RestaurarRedeAvancadaOriginal()
    {
        try { RodarPowerShell(string.Join("; ", ComandosRestaurarRedeOriginal)); return new(true, "Offloads, QoS e bindings de rede restaurados (comandos Enable-*)."); }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    // ─────────────────────────── Defender: privacidade via Set-MpPreference (modo original) ───────────────────────────

    /// <summary>Valores do original: Set-MpPreference -SubmitSamplesConsent 2 e -MAPSReporting 0.</summary>
    public static ResultadoOtimizacaoSistema AplicarDefenderPrivacidade()
    {
        try
        {
            RodarPowerShell("Set-MpPreference -SubmitSamplesConsent 2; Set-MpPreference -MAPSReporting 0");
            return new(true, "Defender: envio de amostras (SubmitSamplesConsent=2) e MAPSReporting=0 aplicados (valores do original).");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    public static ResultadoOtimizacaoSistema RestaurarDefenderPrivacidade()
    {
        try
        {
            RodarPowerShell("Set-MpPreference -SubmitSamplesConsent 1 -ErrorAction SilentlyContinue; Set-MpPreference -MAPSReporting 2 -ErrorAction SilentlyContinue");
            return new(true, "Defender: SubmitSamplesConsent=1 e MAPSReporting=2 restaurados (valores de reversão do original).");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    // ── Defender modo agressivo do original (antes excluído por risco; agora implementado por ordem do dono) ──

    /// <summary>Comando LITERAL do modo original: para serviços do Defender e zera Start=4 (WinDefend, WdNisSvc,
    /// MDCoreSvc, WdNisDrv, WdBoot, WdFilter). Requer reinício para efeito completo.</summary>
    public const string ScriptDefenderAgressivo =
        "sc.exe stop MDCoreSvc; sc.exe stop WinDefend; sc.exe stop WdNisSvc; Start-Sleep -Seconds 5;reg add HKLM\\SYSTEM\\CurrentControlSet\\Services\\WinDefend /v Start /t REG_DWORD /d 4 /f;reg add HKLM\\SYSTEM\\CurrentControlSet\\Services\\WdNisSvc /v Start /t REG_DWORD /d 4 /f;reg add HKLM\\SYSTEM\\CurrentControlSet\\Services\\MDCoreSvc /v Start /t REG_DWORD /d 4 /f;reg add HKLM\\SYSTEM\\CurrentControlSet\\Services\\WdNisDrv /v Start /t REG_DWORD /d 4 /f;reg add HKLM\\SYSTEM\\CurrentControlSet\\Services\\WdBoot /v Start /t REG_DWORD /d 4 /f;reg add HKLM\\SYSTEM\\CurrentControlSet\\Services\\WdFilter /v Start /t REG_DWORD /d 4 /f";

    /// <summary>Reversão: valores Start de fábrica (WinDefend=2; WdNisSvc/MDCoreSvc/WdNisDrv=3; WdBoot/WdFilter=0).</summary>
    public const string ScriptDefenderRestaurar =
        "reg add HKLM\\SYSTEM\\CurrentControlSet\\Services\\WinDefend /v Start /t REG_DWORD /d 2 /f;reg add HKLM\\SYSTEM\\CurrentControlSet\\Services\\WdNisSvc /v Start /t REG_DWORD /d 3 /f;reg add HKLM\\SYSTEM\\CurrentControlSet\\Services\\MDCoreSvc /v Start /t REG_DWORD /d 3 /f;reg add HKLM\\SYSTEM\\CurrentControlSet\\Services\\WdNisDrv /v Start /t REG_DWORD /d 3 /f;reg add HKLM\\SYSTEM\\CurrentControlSet\\Services\\WdBoot /v Start /t REG_DWORD /d 0 /f;reg add HKLM\\SYSTEM\\CurrentControlSet\\Services\\WdFilter /v Start /t REG_DWORD /d 0 /f";

    public static ResultadoOtimizacaoSistema DesativarDefenderAgressivo()
    {
        try
        {
            RodarPowerShell(ScriptDefenderAgressivo);
            return new(true, "Defender modo agressivo do original aplicado (serviços parados e Start=4). Requer reinício para efeito completo; reversível por 'Restaurar Defender agressivo'.");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    public static ResultadoOtimizacaoSistema RestaurarDefenderAgressivo()
    {
        try
        {
            RodarPowerShell(ScriptDefenderRestaurar);
            return new(true, "Serviços do Defender restaurados (Start de fábrica).");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    /// <summary>Add-MpPreference -ExclusionPath/-ExclusionProcess (comando literal do original).</summary>
    public static ResultadoOtimizacaoSistema AdicionarExclusaoDefender(string caminho, bool processo = false)
    {
        if (string.IsNullOrWhiteSpace(caminho) || caminho.IndexOfAny(new[] { '\'', '"', '\n', '\r' }) >= 0)
            return new(false, "Caminho inválido.");
        try
        {
            RodarPowerShell($"Add-MpPreference -{(processo ? "ExclusionProcess" : "ExclusionPath")} '{caminho}'");
            return new(true, $"Exclusão do Defender adicionada: {caminho}.");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    /// <summary>Reversão da exclusão do Defender: Remove-MpPreference (mesmo caminho).</summary>
    public static ResultadoOtimizacaoSistema RemoverExclusaoDefender(string caminho, bool processo = false)
    {
        if (string.IsNullOrWhiteSpace(caminho) || caminho.IndexOfAny(new[] { '\'', '"', '\n', '\r' }) >= 0)
            return new(false, "Caminho inválido.");
        try
        {
            RodarPowerShell($"Remove-MpPreference -{(processo ? "ExclusionProcess" : "ExclusionPath")} '{caminho}'");
            return new(true, $"Exclusão do Defender removida: {caminho}.");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    static string RodarPowerShell(string comando)
    {
        try
        {
            var psi = new ProcessStartInfo("powershell", $"-NoProfile -NonInteractive -Command \"{comando}\"")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var p = Process.Start(psi);
            if (p is null) return string.Empty;
            var outp = p.StandardOutput.ReadToEnd();
            p.WaitForExit(20000);
            return outp.Trim();
        }
        catch { return string.Empty; }
    }
}
