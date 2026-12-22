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
- **Atualização (23/12/2026):** o dono indicou `C:\Users\geandreac\AppData\Roaming\honest`, que contém
  `CorePin.exe` (24.113.664 bytes, SHA-256 `28194B24…6997`), `CoreTuner.exe` (31.337.472 bytes, SHA-256
  `750A2341…0E50`) e `GameMode.exe` (1.959.424 bytes, SHA-256 `3D8E5756…12D`). Eles não são referenciados pelo
  `honest.exe` analisado (foram colocados/baixados por outra versão ou instalador). Análise estática inicial:
  `CorePin.exe` é um app .NET Eazfuscator que instala a tarefa `CorePin` no logon e, enquanto um jogo da lista
  (`cs2`, `csgo`, `VALORANT-Win64-Shipping`, `FortniteClient-Win64-Shipping`, `r5apex`, `r5apex_dx12`, `GTA5`,
  `GTA5_Enhanced`, `RustClient`, `rust`, `PUBG-Win64-Shipping`, `TslGame`, `cod`) roda, fixa a afinidade dos
  demais processos não protegidos nos últimos núcleos (máscara calculada pelos núcleos lógicos) e restaura ao
  fechar; `CoreTuner.exe` (KeyAuth + `clrjit_host`) e `GameMode.exe` estão protegidos/ofuscados e ainda não
  foram portados. O equivalente funcional de afinidade por jogo já existe em `Jogos.cs`/`GestorJogos`, mas a
  isolação automática de processos de fundo do CorePin ainda não foi implementada.

## 2. Programas auxiliares que o `honest.exe` realmente baixa/executa (às vezes ocultos)
| Programa (origem no original) | Para que o original usa | No SevenzinTwks |
|---|---|---|
| `MSI_util_v3.exe` (Dropbox → `C:\Honest Programs`) | Ferramenta de MSI/IRQ (todas as funções) | **Implementado nativamente**: `MsiIrqFerramentas.cs` (MSI, limite, prioridade por dispositivo PCI) na tela Windows › MSI e IRQ; `MsiIrqOriginal.cs` mantém o modo automático Honest 2.0 |
| `intPolicy_x64.exe` (Dropbox → `C:\Honest Programs`) | Política de interrupção/afinidade (`DevicePolicy` + `AssignmentSetOverride`) | **Implementado nativamente**: `MsiIrqFerramentas.AplicarPoliticaInterrupcao` (mesmos valores/campos) |
| `nvidiaProfileInspector.exe` (Dropbox) | Aplicar os 7 perfis `.nip` no Base Profile NVIDIA | **Implementado nativamente**: `NvidiaDrs.cs` + `NvidiaPerfisOriginais.cs` gravam exatamente os 7 `.nip` originais (66 IDs, inclusive valor binário) via `nvapi64.dll`; `GpuDriverTweaks.GerarNipXml` exporta o mesmo `.nip` |
| `PowerRun.exe` (Dropbox → `C:\Honest Programs`) | Executar processos como System/TrustedInstaller | Não usado: o SevenzinTwks já roda elevado e usa desinstaladores oficiais |
| `MinSudo.exe` (Dropbox → `C:\Honest Programs`) | Remover Appx protegidos (Debloat) | Não usado (evita binário externo); `DebloatAppxOriginal.cs` roda com a elevação do app |
| `SCEWIN_64.exe` (dentro de `SCEWIN.zip`, Dropbox) | Exportar/importar/editar ajustes de BIOS/NVRAM (presets `.bpreset`) | **Não implementado** — `BiosView` é apenas leitura (Secure Boot/TPM) |
| `CRU_overclock` (Custom Resolution Utility, Dropbox) | Extrair `CRU_overclock.zip` (CRU.exe/reset-all.exe/restart64.exe) na Área de Trabalho; não executa | **Implementado**: `CruOverclock.cs` baixa o mesmo ZIP e extrai a pasta `CRU overclock` na Área de Trabalho (com proteção zip-slip e confirmação), sem executar; botão na tela GPU |
| `7z.exe` / `7zr.exe` / `NanaZipC.exe` | Extrair pacotes baixados (drivers, zips) | Extração nativa .NET onde necessário |
| Pacotes `Citizen FPS` / `Citizen Priv` / `Citizen Clean` (`1.zip`, `2.zip`, `4.zip`) | Baixar, limpar `FiveM.app\citizen` e extrair o pacote | **Implementado**: `CitizenFiveM.cs` baixa das mesmas URLs, guarda backup da pasta `citizen`, limpa/extrai com zip-slip e restaura; botões na tela Jogos + PC Potato/Clean idênticos (`%APPDATA%\CitizenFX`) |
| Catálogo de 56 instaladores (Steam, Chrome, DDU, HWiNFO, CPU-Z, etc.) | Downloads/instalação sob demanda | `Instaladores.cs` (70 utilitários com fontes/assinatura verificadas) |

## 3. Execução oculta no SevenzinTwks
- `ProcessoOculto.cs` centraliza `sc.exe`, `schtasks.exe`, `taskkill.exe`, `cmd.exe` e PowerShell sempre com
  `CreateNoWindow` + `WindowStyle.Hidden`, com timeout e saída capturada.
- Nenhum executável de Dropbox/espelho é baixado ou executado pelo SevenzinTwks. Os ZIPs de CRU/Citizen são
  baixados das mesmas URLs do original e apenas extraídos (nunca executados); MSI/intPolicy/NVIDIA são feitos
  nativamente (detalhes em `docs/paridade_ferramentas_originais.md`).

## 4. Pendências reais identificadas
1. Portar o `CorePin` nativo (isolação automática de processos de fundo durante jogos) e analisar
   `CoreTuner.exe`/`GameMode.exe` (protegidos) se o dono quiser esses três aplicativos de `%APPDATA%\honest`
   também embutidos no SevenzinTwks.
2. Se quiser paridade com o auxiliar restante de BIOS: portar **SCEWIN (presets de BIOS)** — alto risco (grava
   NVRAM da BIOS) e exige confirmação explícita.
