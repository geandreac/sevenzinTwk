using Microsoft.Win32;

namespace Sevenzin.Diagnostics;

public enum FabricanteCpu { Intel, Amd, Outro, Desconhecido }

/// <summary>Componentes detectados neste PC (CPU + GPUs) para a tela Ajustes mostrar apenas o que se aplica
/// ao hardware real: tweaks universais + tweaks do fabricante de CPU/GPU presente. Somente leitura.</summary>
public sealed record PerfilHardware(FabricanteCpu Cpu, string? NomeCpu, IReadOnlyList<FabricanteGpu> Gpus)
{
    public bool TemCpuIntel => Cpu == FabricanteCpu.Intel;
    public bool TemCpuAmd => Cpu == FabricanteCpu.Amd;
    public bool TemGpuNvidia => Gpus.Contains(FabricanteGpu.Nvidia);
    public bool TemGpuAmd => Gpus.Contains(FabricanteGpu.Amd);
    public bool TemGpuIntel => Gpus.Contains(FabricanteGpu.Intel);

    /// <summary>GPU usada como principal para perfis/prontidão: dedicada NVIDIA/AMD antes da Intel.</summary>
    public FabricanteGpu GpuPrincipal =>
        TemGpuNvidia ? FabricanteGpu.Nvidia :
        TemGpuAmd ? FabricanteGpu.Amd :
        TemGpuIntel ? FabricanteGpu.Intel : FabricanteGpu.Desconhecido;

    public string Resumo
    {
        get
        {
            var partes = new List<string>
            {
                Cpu switch
                {
                    FabricanteCpu.Intel => "CPU Intel",
                    FabricanteCpu.Amd => "CPU AMD",
                    FabricanteCpu.Outro => "CPU (outro fabricante)",
                    _ => "CPU não identificada",
                },
            };
            foreach (var g in Gpus.Where(g => g != FabricanteGpu.Desconhecido).Distinct())
                partes.Add(g switch
                {
                    FabricanteGpu.Nvidia => "GPU NVIDIA",
                    FabricanteGpu.Amd => "GPU AMD",
                    FabricanteGpu.Intel => "GPU Intel",
                    _ => "GPU",
                });
            if (Gpus.All(g => g == FabricanteGpu.Desconhecido)) partes.Add("GPU não identificada");
            return string.Join(" · ", partes);
        }
    }

    /// <summary>Decide o fabricante da CPU a partir do VendorIdentifier/Manufacturer + nome.</summary>
    public static FabricanteCpu DetectarCpu(string? fabricante, string? nome)
    {
        var f = (fabricante ?? "").ToLowerInvariant();
        var n = (nome ?? "").ToLowerInvariant();
        if (f.Contains("genuineintel") || f.Contains("intel") || (f.Length == 0 && (n.Contains("intel") || n.Contains("core(tm)") || n.Contains("celeron") || n.Contains("pentium"))))
            return FabricanteCpu.Intel;
        if (f.Contains("authenticamd") || f.Contains("amd") || (f.Length == 0 && (n.Contains("amd") || n.Contains("ryzen") || n.Contains("athlon") || n.Contains("epyc"))))
            return FabricanteCpu.Amd;
        return f.Length == 0 && n.Length == 0 ? FabricanteCpu.Desconhecido : FabricanteCpu.Outro;
    }

    static FabricanteCpu LerCpuRegistro(out string? nome)
    {
        nome = null;
        try
        {
            using var k = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
            if (k is null) return FabricanteCpu.Desconhecido;
            var vendor = k.GetValue("VendorIdentifier") as string;
            nome = k.GetValue("ProcessorNameString") as string;
            return DetectarCpu(vendor, nome);
        }
        catch { return FabricanteCpu.Desconhecido; }
    }

    /// <summary>Detecta fabricantes das GPUs pelos nomes (WMI, PCI e chaves de classe de display).</summary>
    public static IReadOnlyList<FabricanteGpu> DetectarGpus(IEnumerable<string?> nomes)
    {
        var lista = new List<FabricanteGpu>();
        foreach (var n in nomes)
        {
            // ProviderName de driver AMD costuma ser "Advanced Micro Devices, Inc." (DriverGpu.Detectar espera AMD/Radeon).
            var nome = n?.Replace("Advanced Micro Devices", "AMD", StringComparison.OrdinalIgnoreCase);
            var f = DriverGpu.Detectar(nome);
            if (f != FabricanteGpu.Desconhecido && !lista.Contains(f)) lista.Add(f);
        }
        return lista;
    }

    /// <summary>Lê CPU (registro, fallback WMI) e todas as GPUs presentes (WMI + PCI + classe de display).</summary>
    public static PerfilHardware Detectar()
    {
        var cpu = LerCpuRegistro(out var nomeCpu);
        if (cpu == FabricanteCpu.Desconhecido)
        {
            try
            {
                foreach (var mo in Wmi.Query("SELECT Name,Manufacturer FROM Win32_Processor"))
                {
                    nomeCpu ??= Wmi.Str(mo, "Name");
                    cpu = DetectarCpu(Wmi.Str(mo, "Manufacturer"), Wmi.Str(mo, "Name"));
                    if (cpu != FabricanteCpu.Desconhecido) break;
                }
            }
            catch { }
        }

        var nomes = new List<string?>();
        try { foreach (var g in DiagnosticoGpu.Coletar()) nomes.Add(g.Adaptador); } catch { }
        try { foreach (var p in PlacasVideoPci.Coletar()) nomes.Add(p.Nome); } catch { }
        try
        {
            using var raiz = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}");
            if (raiz is not null)
                foreach (var sub in raiz.GetSubKeyNames())
                {
                    if (sub.Length != 4 || !sub.All(char.IsDigit)) continue;
                    try
                    {
                        using var sk = raiz.OpenSubKey(sub);
                        nomes.Add(sk?.GetValue("DriverDesc") as string);
                        nomes.Add(sk?.GetValue("ProviderName") as string);
                    }
                    catch { }
                }
        }
        catch { }
        return new PerfilHardware(cpu, nomeCpu, DetectarGpus(nomes));
    }

    static readonly Lazy<PerfilHardware> _atual = new(Detectar, isThreadSafe: true);

    /// <summary>Perfil desta máquina, detectado uma vez por processo (o hardware não muda durante a sessão).</summary>
    public static PerfilHardware Atual => _atual.Value;
}
