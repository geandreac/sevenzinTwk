using System.Diagnostics;
using System.Text;

namespace Sevenzin.Diagnostics;

/// <summary>Executa processos auxiliares (sc, schtasks, reg, powershell) sempre ocultos (CreateNoWindow +
/// WindowStyle.Hidden), com timeout e captura de saída. Nenhum utilitário abre janela visível.</summary>
internal static class ProcessoOculto
{
    public static (int Codigo, string Saida, string Erro) Executar(string arquivo, IReadOnlyList<string> args, int timeoutMs = 300000)
    {
        try
        {
            var psi = new ProcessStartInfo(arquivo)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
            };
            foreach (var a in args) psi.ArgumentList.Add(a);
            using var p = Process.Start(psi);
            if (p is null) return (-1, "", $"Não foi possível iniciar {arquivo}.");
            var tOut = p.StandardOutput.ReadToEndAsync();
            var tErr = p.StandardError.ReadToEndAsync();
            if (!p.WaitForExit(timeoutMs))
            {
                try { p.Kill(true); } catch { }
                return (-1, "", $"Tempo esgotado ao executar {arquivo}.");
            }
            return (p.ExitCode, tOut.GetAwaiter().GetResult(), tErr.GetAwaiter().GetResult());
        }
        catch (Exception ex) { return (-1, "", ex.Message); }
    }

    public static (int Codigo, string Saida, string Erro) PowerShell(string script, int timeoutMs = 300000) =>
        Executar("powershell.exe", new[]
        {
            "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-WindowStyle", "Hidden", "-EncodedCommand",
            Convert.ToBase64String(Encoding.Unicode.GetBytes(script)),
        }, timeoutMs);

    public static (int Codigo, string Saida, string Erro) PowerShellArquivo(string caminho, int timeoutMs = 300000) =>
        Executar("powershell.exe", new[]
        {
            "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-WindowStyle", "Hidden", "-File", caminho,
        }, timeoutMs);
}
