namespace Sevenzin.Diagnostics;

/// <summary>Resumo de uma operação de grupo (aplicar/desfazer): itens efetivados, bloqueados e erros.</summary>
public sealed record ResultadoGrupo(int Sucesso, IReadOnlyList<string> Bloqueados, IReadOnlyList<string> Erros)
{
    public bool TudoOk => Bloqueados.Count == 0 && Erros.Count == 0;
}

/// <summary>Executa um grupo de tweaks pelo MotorTweaks, sempre relendo o estado real após cada escrita.
/// Itens já no estado desejado são ignorados (Aplicar não regrava nem sobrescreve o backup); falhas de
/// permissão/proteção não interrompem os demais itens e são devolvidas para a tela resumir.</summary>
public static class OperacaoGrupo
{
    public static ResultadoGrupo Aplicar(MotorTweaks motor, IEnumerable<Tweak> tweaks)
    {
        int ok = 0;
        var bloqueados = new List<string>();
        var erros = new List<string>();
        foreach (var t in tweaks)
        {
            if (motor.Aplicado(t)) { ok++; continue; }
            try
            {
                motor.Aplicar(t);
                if (motor.Aplicado(t)) ok++;
                else bloqueados.Add(t.Nome);
            }
            catch (UnauthorizedAccessException) { bloqueados.Add(t.Nome); }
            catch (Exception ex) { erros.Add($"{t.Nome}: {ex.Message}"); }
        }
        return new(ok, bloqueados, erros);
    }

    public static ResultadoGrupo Desfazer(MotorTweaks motor, IEnumerable<Tweak> tweaks)
    {
        int ok = 0;
        var bloqueados = new List<string>();
        var erros = new List<string>();
        foreach (var t in tweaks)
        {
            try
            {
                bool ativo = motor.Aplicado(t);
                if (!ativo && !motor.TemBackup(t.Id)) continue;
                if (motor.Desativar(t)) ok++;
                else bloqueados.Add(t.Nome);
            }
            catch (UnauthorizedAccessException) { bloqueados.Add(t.Nome); }
            catch (Exception ex) { erros.Add($"{t.Nome}: {ex.Message}"); }
        }
        return new(ok, bloqueados, erros);
    }
}
