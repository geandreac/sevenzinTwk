using System.IO.Compression;
using Sevenzin.Diagnostics;
using Xunit;

namespace Sevenzin.Tests;

public class PacotesSevenzinParidadeTests
{
    static string PastaTemp()
    {
        var p = Path.Combine(Path.GetTempPath(), "SevenzinPacotes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(p);
        return p;
    }

    static string CriarZip(string caminho, params (string Nome, string Conteudo)[] entradas)
    {
        using var fs = File.Create(caminho);
        using var zip = new ZipArchive(fs, ZipArchiveMode.Create);
        foreach (var (nome, conteudo) in entradas)
        {
            var e = zip.CreateEntry(nome);
            using var w = new StreamWriter(e.Open());
            w.Write(conteudo);
        }
        return caminho;
    }

    [Fact]
    public void ExtrairZipSeguro_extrai_normalmente_e_bloqueia_zip_slip()
    {
        string tmp = PastaTemp();
        try
        {
            string okZip = CriarZip(Path.Combine(tmp, "ok.zip"), ("pasta/arquivo.txt", "ola"), ("pasta/sub/b.txt", "mundo"));
            string destino = Path.Combine(tmp, "destino");
            int n = PacotesSevenzin.ExtrairZipSeguro(okZip, destino);
            Assert.Equal(2, n);
            Assert.Equal("ola", File.ReadAllText(Path.Combine(destino, "pasta", "arquivo.txt")));
            Assert.Equal("mundo", File.ReadAllText(Path.Combine(destino, "pasta", "sub", "b.txt")));

            string mauZip = CriarZip(Path.Combine(tmp, "mau.zip"), ("../fora.txt", "invasao"));
            string destino2 = Path.Combine(tmp, "destino2");
            Assert.Throws<IOException>(() => PacotesSevenzin.ExtrairZipSeguro(mauZip, destino2));
            Assert.False(File.Exists(Path.Combine(tmp, "fora.txt")));
        }
        finally { try { Directory.Delete(tmp, true); } catch { } }
    }

    [Fact]
    public void CruOverclock_extrai_mesma_estrutura_na_area_de_trabalho_sem_executar()
    {
        string tmp = PastaTemp();
        try
        {
            string zip = CriarZip(Path.Combine(tmp, "CRU_overclock.zip"),
                ("CRU overclock/CRU.exe", "binario-fake"),
                ("CRU overclock/reset-all.exe", "binario-fake"),
                ("CRU overclock/restart64.exe", "binario-fake"));
            string desktop = Path.Combine(tmp, "Desktop");
            var r = CruOverclock.ExtrairZipLocal(zip, desktop);
            Assert.True(r.Ok, r.Mensagem);
            Assert.Equal(3, r.Arquivos);
            Assert.True(File.Exists(Path.Combine(desktop, "CRU overclock", "CRU.exe")));
            Assert.True(File.Exists(Path.Combine(desktop, "CRU overclock", "reset-all.exe")));
            Assert.True(File.Exists(Path.Combine(desktop, "CRU overclock", "restart64.exe")));
            Assert.Equal(Path.Combine(desktop, "CRU overclock"), CruOverclock.CaminhoDestino(desktop));

            // Sem sobrescrever, a pasta existente nao e apagada silenciosamente.
            Assert.False(CruOverclock.ExtrairZipLocal(zip, desktop, sobrescrever: false).Ok);
            File.WriteAllText(Path.Combine(desktop, "CRU overclock", "marca.txt"), "x");
            Assert.True(CruOverclock.ExtrairZipLocal(zip, desktop, sobrescrever: true).Ok);
            Assert.False(File.Exists(Path.Combine(desktop, "CRU overclock", "marca.txt")));
            Assert.Contains("CRU_overclock.zip", CruOverclock.UrlZip);
        }
        finally { try { Directory.Delete(tmp, true); } catch { } }
    }

    [Fact]
    public void CitizenFiveM_xml_potato_e_clean_reproduzem_os_settings_do_original()
    {
        string potato = CitizenFiveM.GerarXmlPcPotato("NVIDIA GeForce RTX 4070");
        string clean = CitizenFiveM.GerarXmlPcClean("NVIDIA GeForce RTX 4070");
        foreach (var (xml, w, h, hz, vsync) in new[] { (potato, 1280, 1024, 75, 1), (clean, 1920, 1080, 60, 0) })
        {
            Assert.StartsWith("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\r\n<Settings>\r\n", xml);
            Assert.EndsWith("<VideoCardDescription>NVIDIA GeForce RTX 4070</VideoCardDescription>\r\n</Settings>", xml);
            Assert.Contains($"<ScreenWidth value=\"{w}\" />\r\n", xml);
            Assert.Contains($"<ScreenHeight value=\"{h}\" />\r\n", xml);
            Assert.Contains($"<RefreshRate value=\"{hz}\" />\r\n", xml);
            Assert.Contains($"<VSync value=\"{vsync}\" />\r\n", xml);
            Assert.Contains("<Tessellation value=\"0\" />\r\n", xml);
            Assert.Contains("<PedLodBias value=\"-0.150000\" />\r\n", xml);
            Assert.Contains("<PedVarietyMultiplier value=\"-4.600000\" />\r\n", xml);
            Assert.Contains("<maxFileStoreSize value=\"65536\" />\r\n", xml);
            Assert.DoesNotContain("\n", xml.Replace("\r\n", "")); // somente CRLF
        }
        Assert.Equal(2402 - 5 + "NVIDIA GeForce RTX 4070".Length, potato.Length);
        Assert.Equal(potato.Length, clean.Length);
        Assert.Contains("&lt;GPU &amp; &quot;x&quot;&gt;", CitizenFiveM.GerarXmlPcPotato("<GPU & \"x\">"));
    }

    [Fact]
    public void CitizenFiveM_cria_xmls_nas_pastas_do_usuario_e_exige_fivem()
    {
        string tmp = PastaTemp();
        try
        {
            string fiveM = Path.Combine(tmp, "FiveM.app");
            Directory.CreateDirectory(fiveM);
            string roaming = Path.Combine(tmp, "Roaming");
            var r1 = CitizenFiveM.CriarPcPotato(fiveM, roaming, "RTX 4060");
            Assert.True(r1.Ok, r1.Mensagem);
            Assert.Equal(Path.Combine(roaming, "CitizenFX", "PC Potato.xml"), r1.Caminho);
            Assert.Contains("<ScreenWidth value=\"1280\" />", File.ReadAllText(r1.Caminho!));
            Assert.Contains("<VideoCardDescription>RTX 4060</VideoCardDescription>", File.ReadAllText(r1.Caminho!));

            var r2 = CitizenFiveM.CriarPcClean(fiveM, roaming, "RTX 4060");
            Assert.True(r2.Ok, r2.Mensagem);
            Assert.Contains("<ScreenWidth value=\"1920\" />", File.ReadAllText(r2.Caminho!));
            Assert.Contains("<RefreshRate value=\"60\" />", File.ReadAllText(r2.Caminho!));

            var semFiveM = CitizenFiveM.CriarPcPotato(Path.Combine(tmp, "nao-existe"), roaming, "RTX 4060");
            Assert.False(semFiveM.Ok);
        }
        finally { try { Directory.Delete(tmp, true); } catch { } }
    }

    [Fact]
    public void CitizenFiveM_catalogo_tem_os_tres_pacotes_e_urls_originais()
    {
        Assert.Equal(new[] { "Citizen Priv", "Citizen FPS", "Citizen Clean" }, CitizenFiveM.Pacotes.Select(p => p.Nome).ToArray());
        Assert.Contains("2.zip", CitizenFiveM.ObterPacote("citizen_priv")!.Url);
        Assert.Contains("1.zip", CitizenFiveM.ObterPacote("citizen_fps")!.Url);
        Assert.Contains("4.zip", CitizenFiveM.ObterPacote("citizen_clean")!.Url);
    }

    [Fact]
    public void CitizenFiveM_aplica_local_com_backup_e_restaura_estado_anterior()
    {
        string tmp = PastaTemp();
        try
        {
            string fiveM = Path.Combine(tmp, "FiveM.app");
            string citizen = Path.Combine(fiveM, "citizen");
            Directory.CreateDirectory(Path.Combine(citizen, "sub"));
            File.WriteAllText(Path.Combine(citizen, "antigo.txt"), "versao-original");
            File.WriteAllText(Path.Combine(citizen, "sub", "x.txt"), "x");

            string zip = CriarZip(Path.Combine(tmp, "1.zip"),
                ("citizen/novo.txt", "citizen-novo"),
                ("citizen/sub/arquivo.txt", "novo-arquivo"));
            string backups = Path.Combine(tmp, "Backups");

            var r = CitizenFiveM.AplicarZipLocal(zip, fiveM, backups);
            Assert.True(r.Ok, r.Mensagem);
            Assert.Equal(2, r.Arquivos);
            Assert.False(File.Exists(Path.Combine(citizen, "antigo.txt")));
            Assert.True(File.Exists(Path.Combine(citizen, "novo.txt")));
            Assert.True(File.Exists(Path.Combine(citizen, "sub", "arquivo.txt")));

            string backup = CitizenFiveM.UltimoBackup(backups)!;
            Assert.NotNull(backup);
            Assert.Equal("versao-original", File.ReadAllText(Path.Combine(backup, "antigo.txt")));

            var rest = CitizenFiveM.RestaurarUltimoBackup(fiveM, backups);
            Assert.True(rest.Ok, rest.Mensagem);
            Assert.Equal("versao-original", File.ReadAllText(Path.Combine(citizen, "antigo.txt")));
            Assert.False(File.Exists(Path.Combine(citizen, "novo.txt")));

            // Pacote com zip-slip e recusado antes de tocar no citizen atual.
            string mau = CriarZip(Path.Combine(tmp, "mau.zip"), ("../fuga.txt", "x"));
            var rm = CitizenFiveM.AplicarZipLocal(mau, fiveM, backups);
            Assert.False(rm.Ok);
            Assert.True(File.Exists(Path.Combine(citizen, "antigo.txt")));
        }
        finally { try { Directory.Delete(tmp, true); } catch { } }
    }

    [Fact]
    public void CitizenFiveM_sem_fivem_instalado_retorna_erro()
    {
        string tmp = PastaTemp();
        try
        {
            string zip = CriarZip(Path.Combine(tmp, "ok.zip"), ("citizen/a.txt", "a"));
            var r = CitizenFiveM.AplicarZipLocal(zip, Path.Combine(tmp, "FiveM.app"), Path.Combine(tmp, "Backups"));
            Assert.False(r.Ok);
            Assert.Contains("FiveM nao instalado", r.Mensagem);
        }
        finally { try { Directory.Delete(tmp, true); } catch { } }
    }

    [Fact]
    public void MsiIrqFerramentas_parse_mascara_bytes_politicas_e_prioridades()
    {
        Assert.True(MsiIrqFerramentas.ParseMascaraAfinidade("0xFF", out ulong m1, out _));
        Assert.Equal(255ul, m1);
        Assert.True(MsiIrqFerramentas.ParseMascaraAfinidade("255", out ulong m2, out _));
        Assert.Equal(255ul, m2);
        Assert.False(MsiIrqFerramentas.ParseMascaraAfinidade("0", out _, out string? e1));
        Assert.NotNull(e1);
        Assert.False(MsiIrqFerramentas.ParseMascaraAfinidade("xyz", out _, out _));
        Assert.False(MsiIrqFerramentas.ParseMascaraAfinidade("", out _, out _));

        var bytes = MsiIrqFerramentas.MascaraParaBytes(0x0102030405060708ul);
        Assert.Equal(new byte[] { 0x08, 0x07, 0x06, 0x05, 0x04, 0x03, 0x02, 0x01 }, bytes);
        Assert.Equal(0x0102030405060708ul, MsiIrqFerramentas.BytesParaMascara(bytes));
        Assert.Equal(0x0Ful, MsiIrqFerramentas.BytesParaMascara(new byte[] { 0x0F, 0x00 }));
        Assert.Equal(0x0Ful, MsiIrqFerramentas.BytesParaMascara(15));

        Assert.Equal("Undefined (remover)", MsiIrqFerramentas.NomePrioridade(0));
        Assert.Equal("High (3)", MsiIrqFerramentas.NomePrioridade(3));
        Assert.Equal("Invalida", MsiIrqFerramentas.NomePrioridade(4));
        Assert.Contains("Machine default", MsiIrqFerramentas.NomePolitica(0));
        Assert.Contains("Specified", MsiIrqFerramentas.NomePolitica(4));
        Assert.Equal("Inválida", MsiIrqFerramentas.NomePolitica(6));
    }

    [Fact]
    public void MsiIrqFerramentas_rejeita_prioridade_politica_limite_e_caminho_invalidos()
    {
        Assert.False(MsiIrqFerramentas.AplicarMsiUtil("C:\\invalido", true, null, 1).Ok);
        Assert.False(MsiIrqFerramentas.AplicarPoliticaInterrupcao("C:\\invalido", 4, "0x1").Ok);
        // Caminho valido mas inexistente nao altera nada.
        Assert.False(MsiIrqFerramentas.AplicarMsiUtil(@"SYSTEM\CurrentControlSet\Enum\PCI\VEN_0000&DEV_0000\NAOEXISTE", true, null, 1).Ok);
        Assert.False(MsiIrqFerramentas.AplicarPoliticaInterrupcao(@"SYSTEM\CurrentControlSet\Enum\PCI\VEN_0000&DEV_0000\NAOEXISTE", 4, "0x1").Ok);
    }
}
