using Sevenzin.Diagnostics;
using Xunit;

namespace Sevenzin.Tests;

/// <summary>Adaptação ao hardware: perfil detectado (CPU + GPUs) e filtro de tweaks/grupos por componente.
/// Ex.: numa máquina Intel + NVIDIA os ajustes de GPU AMD (Radeon/DVR/amdkmdap/FpsApp) ficam ocultos;
/// numa máquina com GPU AMD eles aparecem; tweaks universais aparecem sempre.</summary>
public class HardwareAdaptacaoTests
{
    static PerfilHardware Perfil(FabricanteCpu cpu, params FabricanteGpu[] gpus) => new(cpu, "CPU teste", gpus);

    [Fact]
    public void Perfil_detecta_cpu_e_gpus_por_fabricante_e_resume()
    {
        Assert.Equal(FabricanteCpu.Intel, PerfilHardware.DetectarCpu("GenuineIntel", "12th Gen Intel(R) Core(TM) i7-12700K"));
        Assert.Equal(FabricanteCpu.Amd, PerfilHardware.DetectarCpu("AuthenticAMD", "AMD Ryzen 7 5800X 8-Core Processor"));
        Assert.Equal(FabricanteCpu.Intel, PerfilHardware.DetectarCpu(null, "Intel(R) Core(TM) i5-10400 CPU"));
        Assert.Equal(FabricanteCpu.Amd, PerfilHardware.DetectarCpu("", "AMD Ryzen 5 5600"));
        Assert.Equal(FabricanteCpu.Outro, PerfilHardware.DetectarCpu("HygonGenuine", "Hygon C86 3250"));
        Assert.Equal(FabricanteCpu.Desconhecido, PerfilHardware.DetectarCpu(null, null));

        var gpus = PerfilHardware.DetectarGpus(new string?[]
        {
            "NVIDIA GeForce RTX 4070", "Intel(R) UHD Graphics 770", "NVIDIA GeForce RTX 4070",
            "Microsoft Basic Display Adapter", null, "Advanced Micro Devices, Inc.",
        });
        Assert.Equal(new[] { FabricanteGpu.Nvidia, FabricanteGpu.Intel, FabricanteGpu.Amd }, gpus);

        var p = Perfil(FabricanteCpu.Intel, FabricanteGpu.Nvidia, FabricanteGpu.Intel);
        Assert.True(p.TemCpuIntel);
        Assert.False(p.TemCpuAmd);
        Assert.True(p.TemGpuNvidia);
        Assert.True(p.TemGpuIntel);
        Assert.False(p.TemGpuAmd);
        Assert.Equal(FabricanteGpu.Nvidia, p.GpuPrincipal); // dedicada antes da Intel
        Assert.Contains("CPU Intel", p.Resumo);
        Assert.Contains("GPU NVIDIA", p.Resumo);
        Assert.Contains("GPU Intel", p.Resumo);

        var amd = Perfil(FabricanteCpu.Amd, FabricanteGpu.Amd);
        Assert.True(amd.TemCpuAmd);
        Assert.Equal(FabricanteGpu.Amd, amd.GpuPrincipal);
        var desconhecido = Perfil(FabricanteCpu.Desconhecido);
        Assert.Equal(FabricanteGpu.Desconhecido, desconhecido.GpuPrincipal);
        Assert.Contains("GPU não identificada", desconhecido.Resumo);
    }

    [Fact]
    public void Maquina_Intel_NVIDIA_oculta_os_59_tweaks_de_GPU_AMD_e_mantem_os_universais()
    {
        var p = Perfil(FabricanteCpu.Intel, FabricanteGpu.Nvidia, FabricanteGpu.Intel);
        Assert.Equal(59, RequisitosHardware.Ocultos(p));

        foreach (var id in new[]
        {
            "amd-pstate-off", "amd-chill-off", "amd-ulps-off", "amd-power-containment-off",
            "orig-performancemonitoropacitywa", "orig-dvrenabled", "orig-activesceneid",
            "orig-kmd-pxforcevideoplaybacktointegrated", "orig-amdtweaksenabled", "orig-ace",
            "orig-rmpcielinkspeed", "orig-rmgc6feature",
        })
        {
            var t = CatalogoTweaks.Todos.Single(x => x.Id == id);
            Assert.False(RequisitosHardware.EhAplicavel(t, p), $"{id} é de GPU AMD e deveria ficar oculto");
            Assert.Equal(ComponenteHardware.GpuAmd, RequisitosHardware.ParaTweak(id));
        }

        foreach (var id in new[] { "gamedvr-off", "priority-separation", "hags", "tdr-delay", "mouse-aceleracao-off", "sevenzin-enableaeropeek" })
        {
            var t = CatalogoTweaks.Todos.Single(x => x.Id == id);
            Assert.True(RequisitosHardware.EhAplicavel(t, p), $"{id} é universal e deveria aparecer");
            Assert.Equal(ComponenteHardware.Nenhum, RequisitosHardware.ParaTweak(id));
        }

        // grupos inteiros somem quando só têm tweaks de outro hardware
        Assert.Equal(3, RequisitosHardware.GruposOcultos(p));
        Assert.DoesNotContain(GruposAjustes.TweaksDe(GruposAjustes.Todos.Single(g => g.Id == "g-gpu-amd")), t => RequisitosHardware.EhAplicavel(t, p));
        Assert.DoesNotContain(GruposAjustes.TweaksDe(GruposAjustes.Todos.Single(g => g.Id == "g-app-fpsapp")), t => RequisitosHardware.EhAplicavel(t, p));
        Assert.DoesNotContain(GruposAjustes.TweaksDe(GruposAjustes.Todos.Single(g => g.Id == "g-sistema-amd-dvr")), t => RequisitosHardware.EhAplicavel(t, p));

        // grupo misto (DPC universal + driver amdkmdap AMD) mantém só a parte universal
        var dpc = RequisitosHardware.Filtrar(GruposAjustes.TweaksDe(GruposAjustes.Todos.Single(g => g.Id == "g-sistema-dpc-amdkmd")), p);
        Assert.Equal(4, dpc.Count);
        Assert.DoesNotContain(dpc, t => t.Id.StartsWith("orig-kmd-", StringComparison.OrdinalIgnoreCase));

        var grupos = RequisitosHardware.FiltrarGrupos(p);
        Assert.Equal(37, grupos.Count);
        Assert.Equal(357, grupos.Sum(g => g.Tweaks.Count));
        Assert.DoesNotContain(grupos, g => g.Grupo.Id == "g-gpu-amd");
        Assert.All(grupos, g => Assert.NotEmpty(g.Tweaks));
        Assert.All(grupos.SelectMany(g => g.Tweaks), t => Assert.True(RequisitosHardware.EhAplicavel(t, p)));
    }

    [Fact]
    public void Maquina_com_GPU_AMD_mostra_todos_os_grupos_e_tweaks_sem_filtro()
    {
        var p = Perfil(FabricanteCpu.Amd, FabricanteGpu.Amd);
        Assert.Equal(0, RequisitosHardware.Ocultos(p));
        Assert.Equal(0, RequisitosHardware.GruposOcultos(p));

        var grupos = RequisitosHardware.FiltrarGrupos(p);
        Assert.Equal(40, grupos.Count);
        Assert.Equal(416, grupos.Sum(g => g.Tweaks.Count));
        Assert.Equal(11, grupos.Single(g => g.Grupo.Id == "g-gpu-amd").Tweaks.Count);
        Assert.Equal(37, grupos.Single(g => g.Grupo.Id == "g-app-fpsapp").Tweaks.Count);
        Assert.Equal(7, grupos.Single(g => g.Grupo.Id == "g-sistema-dpc-amdkmd").Tweaks.Count);
        Assert.All(CatalogoTweaks.Todos, t => Assert.True(RequisitosHardware.EhAplicavel(t, p)));
    }

    [Fact]
    public void Cpu_AMD_sem_GPU_AMD_nao_mostra_tweaks_de_gpu_AMD_e_perfil_desconhecido_mostra_so_universais()
    {
        // CPU AMD + GPU NVIDIA: os tweaks AMD são de GPU (não de CPU), então continuam ocultos.
        var amdCpuNvidia = Perfil(FabricanteCpu.Amd, FabricanteGpu.Nvidia);
        Assert.True(RequisitosHardware.Atende(ComponenteHardware.CpuAmd, amdCpuNvidia));
        Assert.False(RequisitosHardware.Atende(ComponenteHardware.GpuAmd, amdCpuNvidia));
        Assert.Equal(59, RequisitosHardware.Ocultos(amdCpuNvidia));

        // GPU Intel integrada: também sem tweaks AMD.
        var intelIgpu = Perfil(FabricanteCpu.Intel, FabricanteGpu.Intel);
        Assert.Equal(59, RequisitosHardware.Ocultos(intelIgpu));

        var desconhecido = Perfil(FabricanteCpu.Desconhecido);
        Assert.Equal(59, RequisitosHardware.Ocultos(desconhecido));
        Assert.Equal(357, RequisitosHardware.FiltrarGrupos(desconhecido).Sum(g => g.Tweaks.Count));
    }
}
