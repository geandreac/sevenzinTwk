namespace Sevenzin.Diagnostics;

/// <summary>Grupo com a lista de tweaks já filtrada para o hardware detectado (nunca vazia).</summary>
public sealed record GrupoFiltrado(GrupoAjustes Grupo, IReadOnlyList<Tweak> Tweaks);

/// <summary>Componente de hardware necessário para um tweak (Nenhum = universal, aparece em todo PC).</summary>
[Flags]
public enum ComponenteHardware
{
    Nenhum = 0,
    CpuIntel = 1,
    CpuAmd = 2,
    GpuNvidia = 4,
    GpuAmd = 8,
    GpuIntel = 16,
}

/// <summary>Classifica cada tweak do catálogo pelo hardware a que se aplica e filtra pelo perfil detectado.
/// Tweaks sem requisito (Nenhum) são universais; os específicos só aparecem se o fabricante estiver presente.
/// Hoje os específicos são os do original para GPU AMD (Radeon/AMD DVR/amdkmdap/FpsApp AMD); a arquitetura já
/// suporta CPU Intel/AMD e GPU NVIDIA/Intel para novos itens.</summary>
public static class RequisitosHardware
{
    // Tweaks AMD-only do catálogo (Tweaks.cs amd-*; DVR/AMD; driver amdkmdap; FpsApp AMD).
    static readonly string[] AmdGpuTweaks =
    {
        "amd-pstate-off", "amd-chill-off", "amd-gmm-powergate-off", "amd-samu-powergate-off", "amd-vcn-powergate-off",
        "amd-drmdma-powergate-off", "amd-ulps-off", "amd-asic-lowpower-off", "amd-gpu-powerdown-off",
        "amd-sclk-deepsleep-off", "amd-power-containment-off",
        "orig-performancemonitoropacitywa", "orig-dvrenabled", "orig-activesceneid", "orig-previnstantreplayenable",
        "orig-previngamereplayenabled", "orig-previnstantgifenabled", "orig-remoteserverstatus", "orig-showrsoverlay",
        "orig-kmd-pxforcevideoplaybacktointegrated", "orig-kmd-aplusisharedminisegmentoptions", "orig-kmd-aplusisharedminisegmentsize",
        "orig-amdtweaksenabled", "orig-amdpciesettingsenabled",
    };

    // Grupos inteiros específicos de um hardware (ex.: estado FpsApp/Registry-Mod = GPU AMD).
    static readonly (string GrupoId, ComponenteHardware Requisito)[] GruposEspecificos =
    {
        ("g-app-fpsapp", ComponenteHardware.GpuAmd),
    };

    static readonly Lazy<Dictionary<string, ComponenteHardware>> Mapa = new(ConstruirMapa, isThreadSafe: true);

    static Dictionary<string, ComponenteHardware> ConstruirMapa()
    {
        var d = new Dictionary<string, ComponenteHardware>(StringComparer.OrdinalIgnoreCase);
        foreach (var id in AmdGpuTweaks) d[id] = ComponenteHardware.GpuAmd;
        foreach (var (grupoId, requisito) in GruposEspecificos)
        {
            if (GruposAjustes.Todos.FirstOrDefault(g => g.Id == grupoId) is { } grupo)
                foreach (var id in grupo.IdsTweaks) d[id] = requisito;
        }
        return d;
    }

    /// <summary>Requisito de um tweak pelo id (Nenhum = universal).</summary>
    public static ComponenteHardware ParaTweak(string id) =>
        Mapa.Value.TryGetValue(id, out var c) ? c : ComponenteHardware.Nenhum;

    /// <summary>O requisito é satisfeito pelos componentes detectados? (Nenhum sempre é).</summary>
    public static bool Atende(ComponenteHardware requisito, PerfilHardware perfil)
    {
        if (requisito == ComponenteHardware.Nenhum) return true;
        if (requisito.HasFlag(ComponenteHardware.CpuIntel) && perfil.TemCpuIntel) return true;
        if (requisito.HasFlag(ComponenteHardware.CpuAmd) && perfil.TemCpuAmd) return true;
        if (requisito.HasFlag(ComponenteHardware.GpuNvidia) && perfil.TemGpuNvidia) return true;
        if (requisito.HasFlag(ComponenteHardware.GpuAmd) && perfil.TemGpuAmd) return true;
        if (requisito.HasFlag(ComponenteHardware.GpuIntel) && perfil.TemGpuIntel) return true;
        return false;
    }

    public static bool EhAplicavel(Tweak t, PerfilHardware perfil) => Atende(ParaTweak(t.Id), perfil);

    /// <summary>Mantém só os tweaks aplicáveis ao hardware detectado, preservando a ordem.</summary>
    public static IReadOnlyList<Tweak> Filtrar(IEnumerable<Tweak> tweaks, PerfilHardware perfil) =>
        tweaks.Where(t => EhAplicavel(t, perfil)).ToArray();

    /// <summary>Quantos tweaks do catálogo ficam ocultos por não se aplicarem a este hardware.</summary>
    public static int Ocultos(PerfilHardware perfil) =>
        CatalogoTweaks.Todos.Count(t => !EhAplicavel(t, perfil));

    /// <summary>Grupos (na ordem original) com apenas os tweaks aplicáveis a este PC; grupos vazios saem.</summary>
    public static IReadOnlyList<GrupoFiltrado> FiltrarGrupos(PerfilHardware perfil) =>
        GruposAjustes.Todos
            .Select(g => new GrupoFiltrado(g, Filtrar(GruposAjustes.TweaksDe(g), perfil)))
            .Where(x => x.Tweaks.Count > 0)
            .ToList();

    /// <summary>Quantos dos 40 grupos ficam ocultos (só tinham tweaks de outro hardware).</summary>
    public static int GruposOcultos(PerfilHardware perfil) =>
        GruposAjustes.Todos.Count(g => Filtrar(GruposAjustes.TweaksDe(g), perfil).Count == 0);
}
