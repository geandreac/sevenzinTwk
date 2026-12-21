using Sevenzin.Diagnostics;
using Xunit;

namespace Sevenzin.Tests;

/// <summary>Integridade do mapa de grupos da tela Ajustes (416 tweaks → 40 controles, ~90% menos itens)
/// e comportamento em lote do executor (aplicar/desfazer com releitura do estado real).</summary>
public class GruposAjustesTests
{
    sealed class RegFake : IRegistro
    {
        public readonly Dictionary<string, int> D = new();
        public readonly Dictionary<string, string> S = new();
        public readonly Dictionary<string, byte[]> B = new();
        public readonly HashSet<string> Bloquear = new();
        static string K(Colmeia h, string c, string n) => $"{h}|{c}|{n}";
        public int? LerDword(Colmeia h, string c, string n) => D.TryGetValue(K(h, c, n), out var v) ? v : null;
        public void EscreverDword(Colmeia h, string c, string n, int v)
        {
            if (Bloquear.Contains(n)) throw new UnauthorizedAccessException("chave protegida");
            D[K(h, c, n)] = v;
        }
        public string? LerString(Colmeia h, string c, string n) => S.TryGetValue(K(h, c, n), out var s) ? s : null;
        public void EscreverString(Colmeia h, string c, string n, string s) => S[K(h, c, n)] = s;
        public byte[]? LerBinario(Colmeia h, string c, string n) => B.TryGetValue(K(h, c, n), out var b) ? b : null;
        public void EscreverBinario(Colmeia h, string c, string n, byte[] v) => B[K(h, c, n)] = v;
        public void ApagarValor(Colmeia h, string c, string n) { D.Remove(K(h, c, n)); S.Remove(K(h, c, n)); B.Remove(K(h, c, n)); }
    }

    static string PastaTemp() => Path.Combine(Path.GetTempPath(), "sevenzin-grupos-" + Guid.NewGuid().ToString("N"));

    [Fact]
    public void Mapa_cobre_os_416_tweaks_em_40_grupos_com_reducao_de_90_por_cento()
    {
        var todos = CatalogoTweaks.Todos;
        Assert.Equal(416, todos.Count);
        Assert.Equal(40, GruposAjustes.Todos.Count);

        var idsCatalogo = todos.Select(t => t.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var vistos = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var g in GruposAjustes.Todos)
        {
            Assert.False(string.IsNullOrWhiteSpace(g.Id));
            Assert.False(string.IsNullOrWhiteSpace(g.Secao));
            Assert.False(string.IsNullOrWhiteSpace(g.Titulo));
            Assert.False(string.IsNullOrWhiteSpace(g.Descricao));
            Assert.NotEmpty(g.IdsTweaks);
            foreach (var id in g.IdsTweaks)
            {
                Assert.True(idsCatalogo.Contains(id), $"id '{id}' do grupo {g.Id} não existe no catálogo");
                Assert.False(vistos.ContainsKey(id), $"id '{id}' repetido em {vistos.GetValueOrDefault(id)} e {g.Id}");
                vistos[id] = g.Id;
            }
            // a resolução preserva a ordem declarada
            var resolvidos = GruposAjustes.TweaksDe(g);
            Assert.Equal(g.IdsTweaks, resolvidos.Select(t => t.Id));
        }
        Assert.Equal(todos.Count, vistos.Count);
        Assert.Equal(todos.Select(t => t.Id).OrderBy(x => x), vistos.Keys.OrderBy(x => x));
        Assert.Equal(todos.Count, GruposAjustes.Todos.SelectMany(g => g.IdsTweaks).Distinct(StringComparer.OrdinalIgnoreCase).Count());

        // 416 → 40: redução de 90,4% (pelo menos 90%)
        Assert.True(GruposAjustes.Todos.Count <= Math.Floor(todos.Count * 0.10),
            $"40 grupos deveriam ser ≤ 10% de {todos.Count}");
        double reducao = 1 - (double)GruposAjustes.Todos.Count / todos.Count;
        Assert.True(reducao >= 0.90, $"redução {reducao:P1} menor que 90%");
    }

    [Fact]
    public void Grupos_nao_repetem_chave_e_os_dois_presets_de_prioridade_ficam_separados()
    {
        foreach (var g in GruposAjustes.Todos)
        {
            var chaves = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var t in GruposAjustes.TweaksDe(g))
            {
                var k = $"{t.Colmeia}|{t.Caminho}|{t.NomeValor}";
                Assert.True(chaves.Add(k), $"chave {k} repetida no grupo {g.Id} ({t.Id})");
            }
            // todo grupo que contém item de risco/confirmação avisa isso já na descrição exibida
            if (GruposAjustes.TweaksDe(g).Any(t => t.ExigeConfirmacao))
                Assert.Contains("confirma", g.Descricao, StringComparison.OrdinalIgnoreCase);
        }

        string GrupoDe(string tweakId) =>
            GruposAjustes.Todos.Single(g => g.IdsTweaks.Contains(tweakId, StringComparer.OrdinalIgnoreCase)).Id;
        // Win32PrioritySeparation 38 x 26 são alternativos: não podem dividir o mesmo toggle
        Assert.NotEqual(GrupoDe("priority-separation"), GrupoDe("priority-separation-26"));
        Assert.Equal("g-perf-prioridade-26", GrupoDe("priority-separation-26"));
    }

    [Fact]
    public void OperacaoGrupo_aplica_e_desfaz_um_grupo_inteiro_com_leitura_real()
    {
        var pasta = PastaTemp();
        try
        {
            var reg = new RegFake();
            var motor = new MotorTweaks(reg, pasta);
            var grupo = GruposAjustes.Todos.Single(g => g.Id == "g-visual-barra");
            var tweaks = GruposAjustes.TweaksDe(grupo);

            var r1 = OperacaoGrupo.Aplicar(motor, tweaks);
            Assert.True(r1.TudoOk);
            Assert.Equal(tweaks.Count, r1.Sucesso);
            Assert.All(tweaks, t => Assert.True(motor.Aplicado(t)));
            Assert.All(tweaks, t => Assert.True(motor.TemBackup(t.Id)));

            // aplicar de novo é idempotente (não regrava backups)
            var backupAntes = File.ReadAllText(Path.Combine(pasta, "tweaks-backup.json"));
            var r2 = OperacaoGrupo.Aplicar(motor, tweaks);
            Assert.True(r2.TudoOk);
            Assert.Equal(tweaks.Count, r2.Sucesso);
            Assert.Equal(backupAntes, File.ReadAllText(Path.Combine(pasta, "tweaks-backup.json")));

            var r3 = OperacaoGrupo.Desfazer(motor, tweaks);
            Assert.True(r3.TudoOk);
            Assert.Equal(tweaks.Count, r3.Sucesso);
            Assert.All(tweaks, t => Assert.False(motor.Aplicado(t)));
            Assert.All(tweaks, t => Assert.False(motor.TemBackup(t.Id)));
        }
        finally { try { Directory.Delete(pasta, true); } catch { } }
    }

    [Fact]
    public void OperacaoGrupo_conta_bloqueios_sem_parar_os_demais_itens()
    {
        var pasta = PastaTemp();
        try
        {
            var reg = new RegFake();
            var motor = new MotorTweaks(reg, pasta);
            var a = new Tweak("teste-a", "A", "d", "Teste", Colmeia.UsuarioAtual, @"Software\SevenzinTeste", "A", 1, "Baixo", false);
            var b = new Tweak("teste-b", "Bloqueado", "d", "Teste", Colmeia.UsuarioAtual, @"Software\SevenzinTeste", "Bloqueado", 1, "Baixo", false);
            var c = new Tweak("teste-c", "C", "d", "Teste", Colmeia.UsuarioAtual, @"Software\SevenzinTeste", "C", 1, "Baixo", false);
            reg.Bloquear.Add("Bloqueado");

            var r = OperacaoGrupo.Aplicar(motor, new[] { a, b, c });
            Assert.Equal(2, r.Sucesso);
            Assert.Equal(new[] { "Bloqueado" }, r.Bloqueados);
            Assert.Empty(r.Erros);
            Assert.False(r.TudoOk);
            Assert.True(motor.Aplicado(a));
            Assert.False(motor.Aplicado(b));
            Assert.True(motor.Aplicado(c));
        }
        finally { try { Directory.Delete(pasta, true); } catch { } }
    }
}
