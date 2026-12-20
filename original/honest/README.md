# Arquivos ORIGINAIS do honest.exe (verbatim)

Conteúdo **extraído estaticamente** do executável original
`Z:\Computador\Downloads\honest (1)\honest.exe` — sem executar o binário, sem alterar valores e sem
reescrever/refatorar nada. A cópia serve de fonte de verdade 1:1 para o SevenzinTwks.

| | valor |
|---|---|
| Arquivo | `honest.exe` |
| SHA-256 | `39B5D1CCD2A0395DB0266AB8B62BD5C11ABEBEF9A1B8056101D827588EB9ADAA` |
| Tamanho | 57.481.728 bytes |
| Build | 2026-12-02 (PE timestamp 1796236134) |
| Assembly | Honest Tech 2.5.1.0 (.NET Framework, PE32+ x64, Eazfuscator) |

> O executável original **não** é versionado aqui (57 MB); ele permanece em `Z:\Computador\Downloads\honest (1)\`.
> A integridade dos arquivos desta pasta está em [`manifest.json`](manifest.json) (tamanho + SHA-256 por arquivo).

## O que há aqui

### `recursos/` — os 115 recursos embutidos no binário (byte-idênticos)
Todos os `ManifestResource` do executável, extraídos sem transformação: ícones `Honest.UI.Icons.*`,
fontes (Geist/Inter), scripts PowerShell (`Honest.Tweaks.EdgeBrowserUninstall.ps1`,
`Honest.Tweaks.OneDriveUninstall.ps1`), `Honest.UI.Icons.manifest.json`, `Honest.Nvidia.PciIds`,
imagens, DLLs nativas (`auth_native.dll`, `clrjit_host.dll`), DLLs Costura compactadas, `.resources`
e os demais exatamente como gravados no PE.

- Os nomes de arquivo são os nomes originais sempre que possíveis em nome de arquivo do Windows.
  14 recursos têm nomes ofuscados com caracteres de controle/invisíveis (Eazfuscator); para esses, o
  arquivo foi salvo como `obfuscado_NN_<hash>.resources` e o **nome original exato** está em
  `manifest.json` → `recursos[].nome_original` (com escapes JSON).
- Tamanho total: ~19,6 MB.

### `descompilado/` — o C# recuperado pelo ILSpy (saída verbatim)
Saída do ILSpy 8.2 sobre o assembly após o *cleaner* (que só removeu os 1.000.000 `AssemblyRef` falsos e
decifrou os 14.528 literais inline para `ldstr`; nada do código-fonte original foi editado):

| arquivo | conteúdo |
|---|---|
| `---.cs` | classe principal (14,5 MB; 386.792 linhas) — telas, tweaks, fluxos |
| `--.cs` | classes auxiliares (664 KB) |
| `-.cs`, `D.cs` | tipos pequenos |
| `Honest.Properties.Settings.cs`, `Properties.AssemblyInfo.cs` | settings e atributos do assembly |

Nomes de tipos/métodos permanecem ofuscados (`_0002`, `_0008`…) — é a saída direta do decompilador,
não houve renomeação nem refatoração.

### `otimizacoes/` — os dados literais do original
- `registro_setvalues.json` — **464 chamadas `SetValue(...)`** lidas linha a linha do código descompilado
  (`linha`, `hive`, `key`, `name`, `value`, `kind`), na ordem em que aparecem (sem filtragem).
- `comandos_originais.json` — **348 comandos únicos** (`powercfg`, `netsh`, `bcdedit`, `schtasks`,
  `sc.exe`, `Reg.exe`, `Disable-NetAdapter*`, `Set-*`, `Remove-*`, `Get-AppxPackage`…) com a linha do fonte.
- `strings_decriptadas.json` — as **14.528 strings decriptadas (7.203 únicas)** do código, com os
  endereços/locais onde aparecem.

## Como isto foi obtido (só análise estática)
1. Triagem do PE/CLR/metadados (`C:\re\honest\triagem.py`).
2. `clean.py` adaptado: removeu os `AssemblyRef` falsos (1.000.013 → 13) e substituiu cada chamada da
   cifra de strings (14.528) por `ldstr "<texto>"`; decoder = MethodDef RID 331; `#US` 3.304 → 475.276 B.
3. ILSpy 8.2 (`ilspycmd -p -r refs`) → `src_ilspy` (copiado para `descompilado/`).
4. Extração dos recursos (`manifest.json`) e dos literais (`otimizacoes/`) por script em Python.

## Uso no SevenzinTwks
- O catálogo de otimizações do SevenzinTwks é construído a partir destes dados
  (`docs/engenharia-reversa/08_honest_build_dez2026.md`; `TweaksHonest.cs`).
- Contagens e lacunas do original estão no relatório citado e em `docs/validacao_paridade.md` §12.

## Licenças
O binário e o código descompilado são do aplicativo original do próprio autor do projeto
("Honest Tech", `geandreac`). As DLLs de terceiros embutidas pelo Costura (Guna.UI2, SkiaSharp,
Newtonsoft.Json, System.* etc.), as fontes (Geist, Inter) e os demais componentes de terceiros mantêm
as licenças originais — esta pasta é uma cópia de referência interna do original, não uma redistribuição.
