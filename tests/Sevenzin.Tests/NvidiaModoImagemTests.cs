using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Sevenzin.Diagnostics;
using Xunit;

namespace Sevenzin.Tests;

public class NvidiaModoImagemTests
{
    // Hash SHA-256 canonico (id|tipo|valor|nome, na ordem do .nip) dos 7 arquivos .nip distribuidos pelo honest.exe.
    static readonly (string Id, int Count, string Sha256)[] PerfisOriginais =
    {
        ("basic", 20, "fec25629e398204dae7ad3ea5acc5e713759fbfd203f7803b604c43507cbbd1c"),
        ("casual", 52, "c0f9dacbdafc0c5d4cc366ab86090a228fb1d2e615e02e4955839618a939866f"),
        ("competitive", 52, "645ceaa8a9b752567e187711f0f5a15aaa91edd264733ea7fff71d800487a2a7"),
        ("fps", 52, "55ec89ed271979d1f1ec8594c64c2b54f87219b99314a756c964c08318111790"),
        ("fps2", 14, "bde8b9d690e048780a7c17a1698e6992c26e254cb2c7f843b8e0a70f5db3e4b4"),
        ("latency", 38, "21b61a6a08eb0232d29aa9542ec9a9775aa8a31cca021254131ce842a76ebf2c"),
        ("advanced", 33, "ddd37545e40987d1837119f3330fe1b8cd1432c23d250c564f4f4e1a965d238a"),
    };

    static string Canonico(IReadOnlyList<ParametroDrsNvidia> ps) =>
        string.Join("\n", ps.Select(p =>
            $"{p.SettingId}|{(p.EhBinario ? "Binary" : "Dword")}|{(p.ValorBinario is { } b ? Convert.ToBase64String(b) : p.Valor.ToString(System.Globalization.CultureInfo.InvariantCulture))}|{p.Nome}"));

    [Fact]
    public void Os_7_perfis_sao_identicos_aos_nip_originais_do_honest()
    {
        foreach (var (id, count, hash) in PerfisOriginais)
        {
            var ps = NvidiaDrs.ObterParametrosPerfil(id);
            Assert.Equal(count, ps.Count);
            string sha = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Canonico(ps)))).ToLowerInvariant();
            Assert.Equal(hash, sha);
        }
        // ID desconhecido cai no honest2.nip (basico), como no switch original.
        Assert.Equal(20, NvidiaDrs.ObterParametrosPerfil("nao-existe").Count);
        Assert.Equal(66, NvidiaDrs.TodosSettingIdsGerenciados.Distinct().Count());
    }

    [Fact]
    public void Valores_binarios_e_dword_criticos_batem_com_os_nip()
    {
        var basic = NvidiaDrs.ObterParametrosPerfil("basic");
        Assert.Equal(138504007u, basic.First(p => p.SettingId == 0x00A879CF).Valor); // Vertical Sync Force Off
        Assert.Equal(20u, basic.First(p => p.SettingId == 0x00CE2691).Valor);
        Assert.Equal(2u, basic.First(p => p.SettingId == 0x20C1221E).Valor);
        Assert.Contains(basic, p => p.SettingId == 0x1094F1F7 && p.Valor == 0); // VRR requested state

        var casual = NvidiaDrs.ObterParametrosPerfil("casual");
        var bin = Assert.Single(casual, p => p.SettingId == 0x000F00FF);
        Assert.True(bin.EhBinario);
        Assert.Equal(new byte[] { 0x00, 0x00, 0x00, 0x40, 0x00, 0x00, 0x00, 0x00 }, bin.ValorBinario);

        var fps = NvidiaDrs.ObterParametrosPerfil("fps");
        Assert.Equal(0u, fps.First(p => p.SettingId == 0x00DE429A).Valor); // DXR_ENABLE=0 no FPS.nip
        Assert.Equal(2u, fps.First(p => p.SettingId == 0x20C1221E).Valor);
        Assert.Equal(3u, fps.First(p => p.SettingId == 0x00738E8F).Valor);

        var fps2 = NvidiaDrs.ObterParametrosPerfil("fps2");
        Assert.DoesNotContain(fps2, p => p.SettingId == 0x00A879CF);

        var latency = NvidiaDrs.ObterParametrosPerfil("latency");
        Assert.Equal(2570617088u, latency.First(p => p.SettingId == 0x0085F725).Valor);
        Assert.Equal(138504007u, latency.First(p => p.SettingId == 0x00A879CF).Valor);
    }

    [Fact]
    public void GerarNipXml_roundtrip_preserva_todos_os_parametros_sem_extras()
    {
        foreach (var perfil in GpuDriverTweaks.PerfisGraficos)
        {
            var ps = NvidiaDrs.ObterParametrosPerfil(perfil.Id);
            var doc = GpuDriverTweaks.GerarNipXml(perfil);
            Assert.Equal("ArrayOfProfile", doc.Root!.Name.LocalName);
            var profile = doc.Root.Element("Profile")!;
            Assert.Equal("Base Profile", profile.Element("ProfileName")!.Value);
            var settings = profile.Element("Settings")!.Elements("ProfileSetting").ToList();
            Assert.Equal(ps.Count, settings.Count);
            for (int i = 0; i < ps.Count; i++)
            {
                Assert.Equal(ps[i].SettingId.ToString(), settings[i].Element("SettingID")!.Value);
                Assert.Equal(ps[i].EhBinario ? "Binary" : "Dword", settings[i].Element("ValueType")!.Value);
                string esperado = ps[i].ValorBinario is { } b ? Convert.ToBase64String(b) : ps[i].Valor.ToString();
                Assert.Equal(esperado, settings[i].Element("SettingValue")!.Value);
            }
            Assert.DoesNotContain(settings, s => s.Element("SettingNameInfo")?.Value == "Ray Tracing (DXR) Support");
        }
    }

    [Fact]
    public void PreencherStructBinario_grava_tipo_binario_tamanho_e_dados_no_layout_v1()
    {
        IntPtr ptr = Marshal.AllocHGlobal(NvidiaDrs.TamanhoNvdrsSettingV1);
        try
        {
            var dados = new byte[] { 0x00, 0x00, 0x00, 0x40, 0x00, 0x00, 0x00, 0x00 };
            NvidiaDrs.PreencherStructBinario(ptr, 0x000F00FF, dados);
            Assert.Equal(unchecked((int)NvidiaDrs.VersaoNvdrsSettingV1), Marshal.ReadInt32(ptr, 0));
            Assert.Equal(0x000F00FF, Marshal.ReadInt32(ptr, 4100));
            Assert.Equal(1, Marshal.ReadInt32(ptr, 4104)); // NVDRS_BINARY_TYPE
            Assert.Equal(0, Marshal.ReadInt32(ptr, 4108)); // NVDRS_CURRENT_PROFILE_LOCATION
            Assert.Equal(dados.Length, Marshal.ReadInt32(ptr, 8220));
            var lidos = new byte[dados.Length];
            Marshal.Copy(IntPtr.Add(ptr, 8224), lidos, 0, dados.Length);
            Assert.Equal(dados, lidos);
        }
        finally { Marshal.FreeHGlobal(ptr); }
    }

    [Fact]
    public void Todos_os_ids_gerenciados_incluem_vrr_e_removem_perfil_completo() =>
        Assert.Contains(NvidiaDrs.IdVrrRequestedState, NvidiaDrs.TodosSettingIdsGerenciados);
}
