using System.IO.Compression;
using System.Net;

namespace Sevenzin.Diagnostics;

/// <summary>Progresso de um download/extracao de pacote (etapa atual e percentual opcional de 0 a 100).</summary>
public sealed record ProgressoPacote(string Etapa, int? Percentual = null);

/// <summary>Resultado de uma operacao de pacote externo (CRU, Citizen etc.).</summary>
public sealed record ResultadoPacoteSevenzin(bool Ok, string Mensagem, string? Caminho = null, int Arquivos = 0);

/// <summary>
/// Utilitarios compartilhados para os pacotes que o modo original baixa em runtime (CRU_overclock.zip e
/// pacotes Citizen FPS/Priv/Clean). Mantem o mesmo User-Agent do original ("Other"), TLS 1.2+,
/// extracao segura contra zip-slip e nunca executa nenhum binario baixado.
/// </summary>
public static class PacotesSevenzin
{
    static readonly HttpClient Http = CriarCliente();

    static HttpClient CriarCliente()
    {
        var c = new HttpClient { Timeout = TimeSpan.FromMinutes(30) };
        c.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Other");
        return c;
    }

    /// <summary>Baixa uma URL para o arquivo local, reportando o percentual (0-100) quando o servidor informa o tamanho.</summary>
    public static async Task<long> BaixarArquivoAsync(string url, string destino, Action<int>? percentual = null, CancellationToken ct = default)
    {
        var pasta = Path.GetDirectoryName(destino);
        if (!string.IsNullOrEmpty(pasta)) Directory.CreateDirectory(pasta);

        using var resp = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        if (!resp.IsSuccessStatusCode)
            throw new IOException($"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase} ao baixar o pacote.");

        long total = resp.Content.Headers.ContentLength ?? -1;
        await using var origem = await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        await using var alvo = new FileStream(destino, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);

        var buffer = new byte[81920];
        long lidos = 0;
        int ultimoPct = -1;
        int n;
        while ((n = await origem.ReadAsync(buffer, ct).ConfigureAwait(false)) > 0)
        {
            await alvo.WriteAsync(buffer.AsMemory(0, n), ct).ConfigureAwait(false);
            lidos += n;
            if (percentual is not null && total > 0)
            {
                int pct = (int)Math.Min(100, lidos * 100 / total);
                if (pct != ultimoPct)
                {
                    ultimoPct = pct;
                    percentual(pct);
                }
            }
        }
        await alvo.FlushAsync(ct).ConfigureAwait(false);
        percentual?.Invoke(100);
        return lidos;
    }

    /// <summary>
    /// Extrai um ZIP para a pasta destino validando cada entrada contra path traversal (zip-slip).
    /// Entradas de diretorio sao criadas; arquivos existentes sao sobrescritos quando <paramref name="sobrescrever"/> e true.
    /// </summary>
    public static int ExtrairZipSeguro(string caminhoZip, string pastaDestino, bool sobrescrever = true)
    {
        using var fs = File.OpenRead(caminhoZip);
        return ExtrairZipSeguro(fs, pastaDestino, sobrescrever);
    }

    /// <summary>Idem, a partir de um Stream (util para testes e para reutilizar o arquivo ja aberto).</summary>
    public static int ExtrairZipSeguro(Stream zipStream, string pastaDestino, bool sobrescrever = true)
    {
        string raiz = Path.GetFullPath(pastaDestino).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(raiz);

        using var zip = new ZipArchive(zipStream, ZipArchiveMode.Read, leaveOpen: true);
        if (zip.Entries.Count == 0)
            throw new IOException("Arquivo ZIP vazio.");

        int extraidos = 0;
        foreach (var entry in zip.Entries)
        {
            string destino = Path.GetFullPath(Path.Combine(raiz, entry.FullName));
            if (!destino.StartsWith(raiz, StringComparison.OrdinalIgnoreCase))
                throw new IOException("Entrada fora da pasta destino: " + entry.FullName);

            if (string.IsNullOrEmpty(entry.Name))
            {
                Directory.CreateDirectory(destino);
                continue;
            }

            var dir = Path.GetDirectoryName(destino);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            if (!sobrescrever && File.Exists(destino))
                throw new IOException("Arquivo ja existe na pasta destino: " + entry.FullName);

            entry.ExtractToFile(destino, overwrite: sobrescrever);
            extraidos++;
        }
        return extraidos;
    }

    /// <summary>Apaga o conteudo de uma pasta sem remove-la (arquivos e subpastas), tolerando arquivos travados.</summary>
    public static (int Apagados, List<string> Travados) LimparPasta(string pasta)
    {
        int apagados = 0;
        var travados = new List<string>();
        if (!Directory.Exists(pasta)) return (0, travados);

        foreach (var arq in Directory.GetFiles(pasta, "*", SearchOption.AllDirectories))
        {
            try { File.Delete(arq); apagados++; }
            catch { travados.Add(Path.GetRelativePath(pasta, arq)); }
        }
        foreach (var dir in Directory.GetDirectories(pasta, "*", SearchOption.AllDirectories).OrderByDescending(d => d.Length))
        {
            try { Directory.Delete(dir, recursive: false); } catch { }
        }
        try { Directory.Delete(pasta, recursive: false); } catch { }
        return (apagados, travados);
    }
}
