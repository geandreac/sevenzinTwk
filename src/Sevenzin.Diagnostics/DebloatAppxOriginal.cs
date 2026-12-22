using System.Text;

namespace Sevenzin.Diagnostics;

/// <summary>Um app do Debloat do modo original: Id do pacote Appx, nome exibido e StoreId (quando havia).</summary>
public sealed record AppDebloatOriginal(string Id, string Nome, string? StoreId = null);

/// <summary>Ajuste "Debloat" do modo original (02/12/2026): remove 44 apps pré-instalados (pacote provisionado +
/// pacote de todos os usuários) via PowerShell oculto, sem baixar binário externo (o MinSudo do original não é
/// usado; roda com a elevação do próprio SevenzinTwks). Lista literal do código descompilado.</summary>
public static class DebloatAppxOriginal
{
    public static readonly IReadOnlyList<AppDebloatOriginal> Apps = new AppDebloatOriginal[]
    {
        new("Microsoft.BingNews", "Bing News", "9WZDNCRFHVFW"),
        new("Microsoft.BingWeather", "Bing Weather", "9WZDNCRFJ3Q8"),
        new("Microsoft.BingSearch", "Bing Search", null),
        new("Microsoft.GetHelp", "Get Help", "9PKDZBMV1H3T"),
        new("Microsoft.Getstarted", "Get Started (descontinuado)", null),
        new("Microsoft.Microsoft3DViewer", "3D Viewer", "9NBLGGH42THS"),
        new("Microsoft.WindowsFeedbackHub", "Feedback Hub", "9NBLGGH4R32N"),
        new("Microsoft.WindowsAlarms", "Alarms & Clock", "9WZDNCRFJ3PR"),
        new("Microsoft.WindowsSoundRecorder", "Sound Recorder", "9WZDNCRFHWKN"),
        new("Microsoft.MicrosoftStickyNotes", "Sticky Notes", "9NBLGGH4QGHW"),
        new("Microsoft.Todos", "To Do", "9NBLGGH5R558"),
        new("Microsoft.MSPaint", "Paint 3D", null),
        new("Microsoft.Microsoft.Whiteboard", "Whiteboard", null),
        new("Microsoft.Windows.Photos", "Photos UWP (substituiu pelo Photos novo)", null),
        new("Microsoft.WindowsCamera", "Camera", null),
        new("Microsoft.ZuneVideo", "Movies & TV", "9WZDNCRFJ3P2"),
        new("Microsoft.ZuneMusic", "Windows Media Player (ex-Groove)", "9WZDNCRFJ3PT"),
        new("Microsoft.MixedReality.Portal", "Mixed Reality Portal", "9NG1H8B3ZC7M"),
        new("Microsoft.MicrosoftOfficeHub", "Microsoft 365 (ex-Office Hub)", "9WZDNCRD29V9"),
        new("Microsoft.Office.OneNote", "OneNote UWP (descontinuado)", null),
        new("Microsoft.Office.Excel", "Excel UWP", null),
        new("Microsoft.Office.PowerPoint", "PowerPoint UWP", null),
        new("Microsoft.Office.Word", "Word UWP", null),
        new("Microsoft.OutlookForWindows", "Outlook (novo)", "9NRX63209R7B"),
        new("microsoft.windowscommunicationsapps", "Mail & Calendar (antigo)", "9WZDNCRFHVQM"),
        new("Microsoft.MicrosoftPowerBIForWindows", "Power BI", null),
        new("Microsoft.PowerAutomateDesktop", "Power Automate Desktop", "9NFTCH6J7FHV"),
        new("Microsoft.SkypeApp", "Skype (descontinuado)", null),
        new("MicrosoftTeams", "Teams consumer (descontinuado)", null),
        new("MSTeams", "MS Teams (corporate)", null),
        new("Microsoft.People", "People (descontinuado)", null),
        new("Microsoft.YourPhone", "Phone Link", "9NMPJ99VJBWV"),
        new("Microsoft.Copilot", "Copilot", null),
        new("Microsoft.549981C3F5F10", "Cortana (descontinuada)", null),
        new("Microsoft.Edge.GameAssist", "Edge Game Assist", null),
        new("Microsoft.Windows.DevHome", "Windows Advanced Settings (ex-Dev Home)", "9N8MHTPHNGVV"),
        new("Microsoft.WindowsMaps", "Maps (descontinuado)", null),
        new("Microsoft.MicrosoftSolitaireCollection", "Solitaire Collection (descontinuado)", null),
        new("Microsoft.Wallet", "Wallet (descontinuado)", null),
        new("MicrosoftCorporationII.MicrosoftFamily", "Microsoft Family Safety", null),
        new("MicrosoftCorporationII.QuickAssist", "Quick Assist", "9P7BP5VNWKX5"),
        new("Clipchamp.Clipchamp", "Clipchamp", "9P1J8S7CCWWT"),
        new("SpotifyAB.SpotifyMusic", "Spotify", "9NCBCSZSJRSB"),
        new("Disney.37853FC22B2CE", "Disney+", "9NXQXXLFST89"),
    };

    /// <summary>Gera o script PowerShell de desinstalação (Try-Uninstall por padrão id*). Puro/testável.</summary>
    public static string MontarScriptDesinstalar(IEnumerable<AppDebloatOriginal>? apps = null)
    {
        var lista = (apps ?? Apps).ToList();
        var sb = new StringBuilder();
        sb.AppendLine("$ProgressPreference = 'SilentlyContinue'");
        sb.AppendLine("$ErrorActionPreference = 'SilentlyContinue'");
        sb.AppendLine("function Try-Uninstall($pattern) {");
        sb.AppendLine("  $prov = @(Get-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue | Where-Object { $_.DisplayName -like $pattern })");
        sb.AppendLine("  foreach ($p in $prov) {");
        sb.AppendLine("    try { Remove-AppxProvisionedPackage -PackageName $p.PackageName -Online -AllUsers -ErrorAction Stop | Out-Null } catch {}");
        sb.AppendLine("  }");
        sb.AppendLine("  $pkgs = @(Get-AppxPackage -AllUsers $pattern -ErrorAction SilentlyContinue)");
        sb.AppendLine("  foreach ($p in $pkgs) {");
        sb.AppendLine("    try { Remove-AppxPackage -Package $p.PackageFullName -AllUsers -ErrorAction Stop } catch {}");
        sb.AppendLine("  }");
        sb.AppendLine("}");
        foreach (var a in lista)
            sb.AppendLine("Try-Uninstall '" + a.Id.Replace("'", "''") + "*'");
        return sb.ToString();
    }

    /// <summary>Executa o Debloat com PowerShell oculto (script temporário apagado no fim).</summary>
    public static ResultadoOtimizacaoSistema Executar(IEnumerable<AppDebloatOriginal>? apps = null, int timeoutMs = 300000)
    {
        var lista = (apps ?? Apps).ToList();
        string? arq = null;
        try
        {
            arq = Path.Combine(Path.GetTempPath(), "sevenzin-debloat-" + Guid.NewGuid().ToString("N") + ".ps1");
            File.WriteAllText(arq, MontarScriptDesinstalar(lista), new UTF8Encoding(false));
            var r = ProcessoOculto.PowerShellArquivo(arq, timeoutMs);
            return r.Codigo == 0
                ? new(true, $"Debloat do original executado ({lista.Count} apps; pacotes ausentes são ignorados).")
                : new(false, "Debloat terminou com erro: " + (r.Erro.Length > 0 ? r.Erro.Trim() : $"código {r.Codigo}"));
        }
        catch (Exception ex) { return new(false, ex.Message); }
        finally { try { if (arq is not null && File.Exists(arq)) File.Delete(arq); } catch { } }
    }
}
