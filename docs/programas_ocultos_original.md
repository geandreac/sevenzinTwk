# Programas executados ocultamente pelo `honest.exe` — auditoria (22/12/2026)

> Pedido do dono: "Aplicativos como CoreTuner, CorePin, e entre outros que rodam ocultamente no Windows via
> Honest.exe também devem ser executados no SevenzinTwks."
> **Método:** análise estática do `honest.exe` (SHA-256 `39B5D1CC…ADAA`, 02/12/2026): 386.792 linhas de IL
> descompilado, 14.528 strings decriptadas (7.203 únicas), 115 recursos embutidos, 93 URLs, 348 comandos e o
> catálogo de 56 instaladores. Nada foi executado.

## 1. CoreTuner / CorePin
- **Não existem referências** a `CoreTuner`, `CorePin`, `CoreTune`, `Core Tuner` ou `Core Pin` no binário, nos
  recursos, nas strings decriptadas, nas URLs ou no código descompilado (busca textual e binária).
- Também não há URL de download, recurso ou comando que os mencione. O `honest.exe` analisado **não baixa nem
  executa** esses dois aplicativos.
- O que o original tem com nome parecido é **funcionalidade interna**: `Core affinity and benchmark`,
  `Core profile per game`, `P-cores`, `1º CCD`, `CPU Sets`, `coretuningoff` (BIOS `Core Tuning Config`). No
  SevenzinTwks isso já está implementado nativamente em `Jogos.cs` / `JogosView` / `GestorJogos`
  (afinidade, P-cores, excluir Core 0, sem SMT, 1º CCD, CPU Sets, prioridade, working set, timer, GPU
  preference, compatibilidade FSE/DPI, aplicar ao abrir e reverter ao fechar) e `BenchmarkView`.
- **Ação:** se o dono viu `CoreTuner`/`CorePin` no Gerenciador de Tarefas em outra máquina/build, é necessário
  informar o caminho do executável, print ou versão do Honest para análise estática antes de portar.

## 2. Programas auxiliares que o `honest.exe` realmente baixa/executa (às vezes ocultos)
| Programa (origem no original) | Para que o original usa | No SevenzinTwks |
|---|---|---|
| `MSI_util_v3.exe` (Dropbox → `C:\Honest Programs`) | Ferramenta de MSI/IRQ (ações do grupo MSI/IRQ) | **Substituído nativamente** por `MsiIrqOriginal.cs` (não baixa executável) |
| `intPolicy_x64.exe` (Dropbox → `C:\Honest Programs`) | Política de interrupção/MSI por dispositivo | **Substituído nativamente** por `MsiIrqOriginal.cs` (`DevicePolicy`/`DevicePriority`/`MSISupported`) |
| `nvidiaProfileInspector.exe` (Dropbox) | Aplicar perfis `.nip` no driver NVIDIA | **Substituído nativamente** por `NvidiaDrs.cs` + `GpuDriverTweaks.cs` |
| `PowerRun.exe` (Dropbox → `C:\Honest Programs`) | Executar processos como System/TrustedInstaller | Não usado: o SevenzinTwks já roda elevado e usa desinstaladores oficiais |
| `MinSudo.exe` (Dropbox → `C:\Honest Programs`) | Remover Appx protegidos (Debloat) | Não usado (evita binário externo); `DebloatAppxOriginal.cs` roda com a elevação do app |
| `SCEWIN_64.exe` (dentro de `SCEWIN.zip`, Dropbox) | Exportar/importar/editar ajustes de BIOS/NVRAM (presets `.bpreset`) | **Não implementado** — `BiosView` é apenas leitura (Secure Boot/TPM) |
| `CRU_overclock` (Custom Resolution Utility, Dropbox) | Resolução/refresh personalizados (overclock de monitor) | **Não implementado** — só leitura de modos (DEVMODE) em `GpuView` |
| `7z.exe` / `7zr.exe` / `NanaZipC.exe` | Extrair pacotes baixados (drivers, zips) | Extração nativa .NET onde necessário |
| Pacotes `Citizen FPS` / `Citizen Priv` / `Citizen Clean` (`1.zip`, `2.zip`, `4.zip`) | Pacotes externos de tweaks baixados e aplicados pelo original | Não portados (conteúdo externo; sem análise) |
| Catálogo de 56 instaladores (Steam, Chrome, DDU, HWiNFO, CPU-Z, etc.) | Downloads/instalação sob demanda | `Instaladores.cs` (70 utilitários com fontes/assinatura verificadas) |

## 3. Execução oculta no SevenzinTwks
- `ProcessoOculto.cs` centraliza `sc.exe`, `schtasks.exe`, `taskkill.exe`, `cmd.exe` e PowerShell sempre com
  `CreateNoWindow` + `WindowStyle.Hidden`, com timeout e saída capturada.
- Nenhum binário de Dropbox/espelho é baixado ou executado pelo SevenzinTwks.

## 4. Pendências reais identificadas
1. Confirmar com o dono o que são `CoreTuner`/`CorePin` (caminho, print ou build onde aparecem).
2. Se quiser paridade com os auxiliares restantes do original: portar nativamente os fluxos de **SCEWIN (BIOS
   presets)** e **CRU (resolução/refresh)** — ambos de alto risco (gravam NVRAM da BIOS / modo de vídeo) e
   exigiriam confirmação explícita antes de qualquer implementação.
