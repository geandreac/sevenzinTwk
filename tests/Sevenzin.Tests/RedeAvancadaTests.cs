using Sevenzin.Diagnostics;
using Xunit;

namespace Sevenzin.Tests;

/// <summary>Comandos literais do modo original (02/12/2026) para rede avançada e privacidade do Defender.</summary>
public class RedeAvancadaTests
{
    [Fact]
    public void Lista_de_comandos_de_rede_bate_com_o_original()
    {
        var cmds = OtimizacoesSistema.ComandosDesativarRedeOriginal;
        Assert.Equal(21, cmds.Count); // 7 Disable-NetAdapter* + 14 Disable-NetAdapterBinding
        Assert.All(cmds, c => Assert.StartsWith("Disable-NetAdapter", c));
        Assert.Contains(cmds, c => c.StartsWith("Disable-NetAdapterEncapsulatedPacketTaskOffload"));
        Assert.Contains(cmds, c => c.StartsWith("Disable-NetAdapterQos"));
        Assert.Contains(cmds, c => c.Contains("-ComponentID ms_netbios"));
        Assert.Contains(cmds, c => c.Contains("-ComponentID ms_pacer"));
        Assert.Equal(14, OtimizacoesSistema.BindingsDesativadosOriginal.Count);
        Assert.Equal(cmds.Count, OtimizacoesSistema.ComandosRestaurarRedeOriginal.Count);
        Assert.All(OtimizacoesSistema.ComandosRestaurarRedeOriginal, c => Assert.StartsWith("Enable-NetAdapter", c));
    }

    [Fact]
    public void Script_de_keywords_do_adaptador_e_o_literal_do_original()
    {
        var s = OtimizacoesSistema.ScriptKeywordsAdaptador;
        foreach (var kw in new[] { "'*RSS'", "'*InterruptModeration'", "'*FlowControl'", "'*RscIPv4'", "'*RscIPv6'", "'*UdpRsc'", "'*EEE'", "'*JumboPacket'" })
            Assert.Contains(kw, s);
        Assert.Contains("Set-NetAdapterAdvancedProperty", s);
        Assert.Contains("$v=1514", s);
        Assert.Contains("Reset-NetAdapterAdvancedProperty", OtimizacoesSistema.ScriptKeywordsAdaptadorRestaurar);
        Assert.Contains("Restart-NetAdapter", OtimizacoesSistema.ScriptKeywordsAdaptadorRestaurar);
    }
}
