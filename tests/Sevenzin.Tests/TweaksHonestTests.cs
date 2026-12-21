using Sevenzin.Diagnostics;
using Xunit;

namespace Sevenzin.Tests;

/// <summary>Catálogo do build honest.exe (SHA-256 39B5D1CC…ADAA, 02/12/2026): 218 valores literais adicionais
/// extraídos do código descompilado (ver docs/engenharia-reversa/08_honest_build_dez2026.md).</summary>
public class TweaksHonestTests
{
    static Tweak T(string id) => TweaksHonest.Todos.Single(t => t.Id == id);

    [Fact]
    public void Honest_tem_218_itens_unicos_e_invariantes()
    {
        Assert.Equal(218, TweaksHonest.Todos.Count);
        Assert.Equal(218, TweaksHonest.Todos.Select(t => t.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.All(TweaksHonest.Todos, t =>
        {
            Assert.False(string.IsNullOrWhiteSpace(t.Descricao));
            Assert.False(string.IsNullOrWhiteSpace(t.Risco));
            Assert.Equal(t.Colmeia == Colmeia.MaquinaLocal, t.ExigeAdmin);
        });
        foreach (var c in new[] { "Áudio", "Kernel", "Energia", "Telemetria", "Visual", "GPU", "Segurança" })
            Assert.Contains(TweaksHonest.Todos, t => t.Categoria == c);
        Assert.Equal(84 + 218 + 104, CatalogoTweaks.Todos.Count);
    }

    [Fact]
    public void Honest_valores_literais_batem_com_o_codigo_descompilado()
    {
        var dx = T("honest-directxuserglobalsettings");
        Assert.Equal(TipoValor.String, dx.Tipo);
        Assert.Equal("SwapEffectUpgradeEnable=1;VRROptimizeEnable=0;", dx.ValorTexto);
        Assert.Equal(@"Software\Microsoft\DirectX\UserGpuPreferences", dx.Caminho);
        Assert.Equal(Colmeia.UsuarioAtual, dx.Colmeia);

        var audio = T("honest-disableaudioenhancements");
        Assert.Equal(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Audio", audio.Caminho);
        Assert.Equal("DisableAudioEnhancements", audio.NomeValor);
        Assert.Equal(1, audio.ValorOtimizado);
        Assert.Equal(Colmeia.MaquinaLocal, audio.Colmeia);

        var wow = T("honest-wow-audio-disableaudioenhancements");
        Assert.Equal(@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Audio", wow.Caminho);

        var per = T("honest-enablepercpuclocktickscheduling");
        Assert.Equal(@"SYSTEM\CurrentControlSet\Control\Session Manager\kernel", per.Caminho);
        Assert.Equal(1, per.ValorOtimizado);

        var fp16 = T("honest-gammablendwithfp16");
        Assert.Equal(@"SOFTWARE\Microsoft\Windows\Dwm", fp16.Caminho);
        Assert.Equal(1, fp16.ValorOtimizado);

        var hwsch = T("honest-hwschtreatexperimentalasstable");
        Assert.Equal(@"SYSTEM\CurrentControlSet\Control\GraphicsDrivers", hwsch.Caminho);
        Assert.Equal(1, hwsch.ValorOtimizado);

        var log = TweaksHonest.Todos.Single(t => t.Caminho.EndsWith(@"\Autologger\Diagtrack-Listener"));
        Assert.Equal("Start", log.NomeValor);
        Assert.Equal(0, log.ValorOtimizado);
    }

    [Fact]
    public void Honest_itens_de_seguranca_seguem_a_regra_do_catalogo()
    {
        var seg = TweaksHonest.Todos.Where(t => t.Categoria == "Segurança").ToList();
        Assert.NotEmpty(seg);
        Assert.All(seg, t =>
        {
            Assert.Equal(Colmeia.MaquinaLocal, t.Colmeia);
            Assert.True(t.ExigeConfirmacao);
            Assert.True(t.Risco.Contains("ALTO", StringComparison.OrdinalIgnoreCase) || t.Risco.Contains("CRÍTICO", StringComparison.OrdinalIgnoreCase));
        });
    }

    sealed class RegistroFake : IRegistro
    {
        public readonly Dictionary<string, int> Store = new();
        public readonly Dictionary<string, string> StoreStr = new();
        static string K(Colmeia h, string c, string n) => $"{h}|{c}|{n}";
        public int? LerDword(Colmeia h, string c, string n) => Store.TryGetValue(K(h, c, n), out var v) ? v : null;
        public void EscreverDword(Colmeia h, string c, string n, int v) => Store[K(h, c, n)] = v;
        public string? LerString(Colmeia h, string c, string n) => StoreStr.TryGetValue(K(h, c, n), out var s) ? s : null;
        public void EscreverString(Colmeia h, string c, string n, string s) => StoreStr[K(h, c, n)] = s;
        public void ApagarValor(Colmeia h, string c, string n) { Store.Remove(K(h, c, n)); StoreStr.Remove(K(h, c, n)); }
    }

    [Fact]
    public void Honest_aplicar_e_desfazer_no_motor_restaura_o_anterior()
    {
        var reg = new RegistroFake();
        var pasta = Path.Combine(Path.GetTempPath(), "sevenzin-honest-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            var motor = new MotorTweaks(reg, pasta);
            var t = T("honest-disableaudioenhancements");
            reg.EscreverDword(t.Colmeia, t.Caminho, t.NomeValor, 0);
            motor.Aplicar(t);
            Assert.Equal(1, reg.LerDword(t.Colmeia, t.Caminho, t.NomeValor));
            Assert.True(motor.Aplicado(t));
            Assert.True(motor.Desfazer(t));
            Assert.Equal(0, reg.LerDword(t.Colmeia, t.Caminho, t.NomeValor));

            var s = T("honest-directxuserglobalsettings");
            motor.Aplicar(s);
            Assert.Equal("SwapEffectUpgradeEnable=1;VRROptimizeEnable=0;", reg.LerString(s.Colmeia, s.Caminho, s.NomeValor));
            Assert.True(motor.Desfazer(s));
            Assert.Null(reg.LerString(s.Colmeia, s.Caminho, s.NomeValor));
        }
        finally
        {
            try { Directory.Delete(pasta, true); } catch { }
        }
    }
}
