using Sevenzin.Diagnostics;
using Xunit;

namespace Sevenzin.Tests;

/// <summary>Itens literais restantes do modo original: HKEY_USERS, REG_BINARY, IFEO e estado do app original.</summary>
public class TweaksOriginaisRestantesTests
{
    sealed class RegFake : IRegistro
    {
        public readonly Dictionary<string, int> D = new();
        public readonly Dictionary<string, string> S = new();
        public readonly Dictionary<string, byte[]> B = new();
        static string K(Colmeia h, string c, string n) => $"{h}|{c}|{n}";
        public int? LerDword(Colmeia h, string c, string n) => D.TryGetValue(K(h, c, n), out var v) ? v : null;
        public void EscreverDword(Colmeia h, string c, string n, int v) => D[K(h, c, n)] = v;
        public string? LerString(Colmeia h, string c, string n) => S.TryGetValue(K(h, c, n), out var s) ? s : null;
        public void EscreverString(Colmeia h, string c, string n, string s) => S[K(h, c, n)] = s;
        public byte[]? LerBinario(Colmeia h, string c, string n) => B.TryGetValue(K(h, c, n), out var b) ? b : null;
        public void EscreverBinario(Colmeia h, string c, string n, byte[] v) => B[K(h, c, n)] = v;
        public void ApagarValor(Colmeia h, string c, string n) { D.Remove(K(h, c, n)); S.Remove(K(h, c, n)); B.Remove(K(h, c, n)); }
    }

    [Fact]
    public void Catalogo_restante_tem_104_itens_unicos_e_invariantes()
    {
        Assert.Equal(114, TweaksOriginaisRestantes.Todos.Count);
        Assert.Equal(114, TweaksOriginaisRestantes.Todos.Select(t => t.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.All(TweaksOriginaisRestantes.Todos, t =>
        {
            Assert.False(string.IsNullOrWhiteSpace(t.Descricao));
            Assert.False(string.IsNullOrWhiteSpace(t.Risco));
            Assert.Equal(t.Colmeia != Colmeia.UsuarioAtual, t.ExigeAdmin);
        });
        Assert.Contains(TweaksOriginaisRestantes.Todos, t => t.Colmeia == Colmeia.Usuarios);
        Assert.Contains(TweaksOriginaisRestantes.Todos, t => t.Tipo == TipoValor.Binary);
        Assert.Contains(TweaksOriginaisRestantes.Todos, t => t.Tipo == TipoValor.String);
        var seg = TweaksOriginaisRestantes.Todos.Where(t => t.Categoria == "Segurança").ToList();
        Assert.NotEmpty(seg);
        Assert.All(seg, t => { Assert.True(t.ExigeConfirmacao); Assert.True(t.Risco.Contains("ALTO") || t.Risco.Contains("CRÍTICO")); });
    }

    [Fact]
    public void Binario_HkeyUsers_e_IFEO_aplicam_e_desfazem()
    {
        var pasta = Path.Combine(Path.GetTempPath(), "sevenzin-rest-" + Guid.NewGuid().ToString("N"));
        try
        {
            var reg = new RegFake();
            var motor = new MotorTweaks(reg, pasta);

            // REG_BINARY: UserPreferencesMask (8 bytes literais do original)
            var mask = TweaksOriginaisRestantes.Todos.Single(t => t.NomeValor == "UserPreferencesMask");
            Assert.Equal(8, mask.ValorBinario!.Length);
            motor.Aplicar(mask);
            Assert.True(motor.Aplicado(mask));
            Assert.True(motor.Desfazer(mask));
            Assert.False(motor.Aplicado(mask));
            Assert.Null(reg.LerBinario(mask.Colmeia, mask.Caminho, mask.NomeValor));

            // HKEY_USERS: .DEFAULT\Control Panel\Mouse Beep = "No"
            var beep = TweaksOriginaisRestantes.Todos.Single(t => t.Colmeia == Colmeia.Usuarios && t.NomeValor == "Beep" && t.Caminho.Contains("Mouse"));
            Assert.Equal("No", beep.ValorTexto);
            motor.Aplicar(beep);
            Assert.True(motor.Aplicado(beep));
            Assert.True(motor.Desfazer(beep));

            // IFEO MitigationOptions/MitigationAuditOptions: 6 processos x 2 = 12 itens, 16 bytes 0x22 do original
            var mits = TweaksOriginaisRestantes.Todos.Where(t => t.NomeValor is "MitigationOptions" or "MitigationAuditOptions" && t.Tipo == TipoValor.Binary).ToList();
            Assert.Equal(12, mits.Count);
            foreach (var proc in new[] { "dwm.exe", "lsass.exe", "svchost.exe", "WmiPrvSE.exe", "winlogon.exe", "csrss.exe" })
                Assert.Equal(2, mits.Count(t => t.Caminho.EndsWith("Image File Execution Options\\" + proc)));
            Assert.All(mits, t => { Assert.All(t.ValorBinario!, b => Assert.Equal(0x22, b)); Assert.Equal(16, t.ValorBinario!.Length); });
        }
        finally { try { Directory.Delete(pasta, true); } catch { } }
    }

    [Fact]
    public void Defender_agressivo_e_exclusoes_usam_comandos_literais_do_original()
    {
        Assert.Contains("sc.exe stop WinDefend", OtimizacoesSistema.ScriptDefenderAgressivo);
        Assert.Contains("WinDefend /v Start /t REG_DWORD /d 4", OtimizacoesSistema.ScriptDefenderAgressivo);
        Assert.Contains("WdFilter /v Start /t REG_DWORD /d 4", OtimizacoesSistema.ScriptDefenderAgressivo);
        Assert.Contains("WinDefend /v Start /t REG_DWORD /d 2", OtimizacoesSistema.ScriptDefenderRestaurar);
        // validação de caminho antes de chamar Add-MpPreference
        Assert.False(OtimizacoesSistema.AdicionarExclusaoDefender("x'; calc").Ok);
        Assert.False(OtimizacoesSistema.RemoverExclusaoDefender("").Ok);
    }
}
