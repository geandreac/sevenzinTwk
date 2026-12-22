using Microsoft.Win32;

namespace Sevenzin.Diagnostics;

/// <summary>Um preset de Win32PrioritySeparation do modo original (os cinco botões da tela original).</summary>
public sealed record PresetWin32(string Rotulo, int Valor, string? IdCatalogo = null);

/// <summary>Presets de Win32PrioritySeparation do modo original (02/12/2026): 0x1A, 0x2A, 0x26, 0x28 e 0xFFFF311.
/// 0x1A e 0x26 reutilizam os tweaks já existentes no catálogo (mesmo id/backup); os demais são criados
/// na hora pelo MotorTweaks (mesma chave, backup, desfazer e auditoria).</summary>
public static class Win32PrioridadeOriginal
{
    public static readonly IReadOnlyList<PresetWin32> Presets = new[]
    {
        new PresetWin32("1A (26)", 0x1A, "priority-separation-26"),
        new PresetWin32("2A (42)", 0x2A),
        new PresetWin32("26 (38)", 0x26, "priority-separation"),
        new PresetWin32("28 (40)", 0x28),
        new PresetWin32("FFFF311", 0x0FFFF311),
    };

    public const string Caminho = @"SYSTEM\CurrentControlSet\Control\PriorityControl";
    public const string NomeValor = "Win32PrioritySeparation";

    public static Tweak ObterTweak(PresetWin32 p)
    {
        if (p.IdCatalogo is not null && CatalogoTweaks.Todos.FirstOrDefault(t => t.Id == p.IdCatalogo) is { } existente)
            return existente;
        return new Tweak(
            $"win32-priority-{p.Valor:X}", $"Win32PrioritySeparation — preset {p.Rotulo}",
            $"Preset do Sevenzin: Win32PrioritySeparation=0x{p.Valor:X} ({p.Rotulo}) em HKLM\\{Caminho}. Reversível (MotorTweaks). Médio — meça A/B; requer reinício.",
            "Desempenho", Colmeia.MaquinaLocal, Caminho, NomeValor, p.Valor,
            "Médio — prioridade de threads foreground; meça A/B; requer reinício", true);
    }

    public static int? LerAtual()
    {
        try
        {
            using var k = Registry.LocalMachine.OpenSubKey(Caminho);
            return k?.GetValue(NomeValor) is int v ? v : null;
        }
        catch { return null; }
    }
}
