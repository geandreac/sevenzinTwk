# Ledger — fechamento do original `honest.exe` (02/12/2026) — atualizado 21/12/2026

> Fonte: `Z:\Computador\Downloads\honest (1)\honest.exe` — SHA-256
> `39B5D1CCD2A0395DB0266AB8B62BD5C11ABEBEF9A1B8056101D827588EB9ADAA` (57.481.728 bytes).
> Dados literais verbatim em [`../original/honest/otimizacoes/`](../original/honest/otimizacoes/).
> Relatório de RE: [`engenharia-reversa/08_honest_build_dez2026.md`](engenharia-reversa/08_honest_build_dez2026.md).

Os estados terminais ② e ③ **foram eliminados por ordem do dono (21/12/2026): tudo foi implementado**. O que não
tem constante literal no código (valores dinâmicos/estado interno — 23 chaves) está classificado abaixo e coberto
pelas funções equivalentes quando o efeito existe.

## 1. Registro — 400 chaves únicas `(hive, chave, nome)`

| estado | nº | itens |
|---|---:|---|
| **① Implementado no SevenzinTwks** | **377** | `Tweaks.cs` 84 + `TweaksHonest.cs` 218 + **`TweaksOriginaisRestantes.cs` 114** (HKEY_USERS `.DEFAULT`, REG_BINARY, IFEO PerfOptions/Mitigation, FpsApp estado, Photo Viewer, ConsentStore, Desktop…) = **416 itens no catálogo**; + `GpuDriverTweaks.cs` cobre 41 valores GPU/AMD (os `DeviceGuard` do dump são re-map de `OpenSubKey("...\Class\" + driverSubkey)` — caminho real da classe de display, nomes confirmados em `GpuDriverTweaks.cs`); + `CacheEscrita.cs` cobre 4 valores de write-cache por disco (`CacheIsPowerProtected`/`UserWriteCacheSetting`) |
| **③ Dinâmico / estado interno (sem literal)** | **23** | valores que no original são calculados em runtime ou são bookkeeping do app: `FpsNvidia` `ActiveProfile`/`TweakDriver`; `MSIIRQ` (4: `MSISupported`, `DevicePriority`, `DevicePolicy`, `MessageNumberLimit`); `UserGpuPreferences` por jogo `CpuPriorityClass`/`IoPriority` (efeito coberto em `PerfilJogo.Prioridade`/Jogos); `NetBT\Interfaces` `CpuPriorityClass`/`IoPriority`; `VisualEffects` `DevicePolicy`/`DevicePriority`; `Power` `MSISupported`/`MessageNumberLimit`; `Enum` `EnableIdlePowerManagement`; `honestTweaks` `OptActive`/`OptTotal`; `WinDefenderTweak.Mode`; `tool\VisualFX`; `HonestTech` `AnalysisHistory`/`License`; `Desktop\Wallpaper`; `lsass\PerfOptions\AssignmentSetOverride` (binário calculado); `MsiIrq` é diagnóstico somente-leitura (`MsiIrq.cs`) |
| **② Excluído** | **0** | — (todos os antes excluídos foram implementados: IFEO `lsass CpuPriorityClass=4` CRÍTICO com confirmação em `TweaksOriginaisRestantes.cs`; HKEY_USERS via `Colmeia.Usuarios`) |
| **Total** | **400** | 377 + 23 = **400** · **pendente = 0** |

### Suporte novo no motor (`Tweaks.cs`/`RegistroWindows.cs`)
- `Colmeia.Usuarios` → `Registry.Users` (HKEY_USERS; exige admin). Invariante atualizada: `ExigeAdmin ⇔ Colmeia ≠ UsuarioAtual`.
- `TipoValor.Binary` + `Tweak.ValorBinario` (`byte[]`) + `IRegistro.LerBinario/EscreverBinario` (default na interface p/ fakes antigos; real em `RegistroWindows` com `RegistryValueKind.Binary`); `ValorAnterior.EraBinario` (backup em base64 no JSON, desfazer restaura bytes originais).
- `TweaksOriginaisRestantes.Todos` encadeado em `CatalogoTweaks.Todos` (84+218+114 = **416**).

## 2. Comandos — 348 strings únicas do código descompilado

| grupo | nº | estado |
|---|---:|---|
| `powercfg` (AC+DC) | 273 | ① Implementado — `IndicesEnergiaOriginal` (AC+DC) + `GestorEnergia` |
| `Reg.exe add` (mouse, teclado, Steam, temas, 7-Zip…) | 34 | ① Implementado no catálogo (valores equivalentes) · helpers genéricos → ③ |
| `Disable-NetAdapter*` (21) | 21 | ① `OtimizacoesSistema.ComandosDesativarRedeOriginal`/`ComandosRestaurarRedeOriginal` |
| `$n=Get-NetAdapter…Set-NetAdapterAdvancedProperty` (+ reversão) | 2 | ① `ScriptKeywordsAdaptador`/`ScriptKeywordsAdaptadorRestaurar` |
| `Set-NetTCPSetting -MinRto 300 -ScalingHeuristics disabled` (+ reversão) | 2 | ① `AplicarTcpInternet`/`RestaurarTcpInternet` |
| `Disable-MMAgent` | 1 | ① `DesativarMmAgent` |
| `Set-MpPreference` (privacidade: MAPSReporting 0, SubmitSamplesConsent 2 + reversão 2/1) | 4 | ① `AplicarDefenderPrivacidade`/`RestaurarDefenderPrivacidade` + cartão na `AjustesView` |
| **`sc.exe stop MDCoreSvc/WinDefend/WdNisSvc` + `reg add …Start=4` (agressivo)** | 2 | **① AGORA IMPLEMENTADO** — `OtimizacoesSistema.ScriptDefenderAgressivo`/`DesativarDefenderAgressivo` + `ScriptDefenderRestaurar`/`RestaurarDefenderAgressivo` (valores de fábrica de reversão: WinDefend=2, WdNisSvc/MDCoreSvc/WdNisDrv=3, WdBoot/WdFilter=0). *Divergência registrada: não recria a tarefa agendada `honestOS-DefenderDisable`/`C:\Honest Programs\honestOS-DD.ps1` do original (aplicação imediata)* |
| **`Add-MpPreference -ExclusionPath/-ExclusionProcess`** | 2 | **① AGORA IMPLEMENTADO** — `OtimizacoesSistema.AdicionarExclusaoDefender(caminho, processo)` / `RemoverExclusaoDefender` (valida aspas/quebras; reversão `Remove-MpPreference`) |
| `Set-ExecutionPolicy -ExecutionPolicy Unrestricted` | 1 | ③ helper (não é otimização) |
| `Set-ItemProperty`/`Remove-ItemProperty -Path` (templates) | 2 | ③ helpers genéricos |
| `schtasks.exe`, `Get/Add/Remove-AppxPackage`, `netsh`, `sc.exe` isolados | — | ③ strings/argumento separados; `bcdedit`/`netsh` implementados via `TimersBoot`/`RedeGlobal` |

## 3. Implementado neste ciclo (21/12/2026)
- `TweaksOriginaisRestantes.cs` (114): ① 104 literais (ints/strings/REG_BINARY/IFEO/ estado FpsApp/Photo Viewer/ConsentStore/Desktop/HKEY_USERS) — categorias novas: `FpsApp (estado do original)`, `Estado do app original`.
- `OtimizacoesSistema.cs`: `ScriptDefenderAgressivo`/`DesativarDefenderAgressivo`, `ScriptDefenderRestaurar`/`RestaurarDefenderAgressivo`, `AdicionarExclusaoDefender`/`RemoverExclusaoDefender`.
- `Tweaks.cs`/`RegistroWindows.cs`: `Colmeia.Usuarios`, `TipoValor.Binary`, `ValorBinario`, `LerBinario/EscreverBinario`.
- Testes: `TweaksOriginaisRestantesTests` (3), `RedeAvancadaTests`, `TweaksHonestTests`, `TweaksTests`, `NovosAjustesUXTests` (fake binário) → **385/385**.

## 4. Números finais
- Registro: **400** únicos → ① **377** implementados · ③ **23** dinâmicos/estado interno (sem literal) · ② **0** · **pendente 0**.
- Comandos: **348** → implementados (powercfg/rede/Defender/privacidade/agressivo/exclusões) · ③ helpers.
- **Fechamento contábil: 100% (0 itens sem classificação).**

> **Honestidade:** o fechamento é contábil e de implementação de código/testes. A validação **em máquina real**
> (aplicar → reler → desfazer) dos itens novos ainda precisa ser executada em ambiente controlado. Os 23
> dinâmicos não têm constante literal (são calculados/estado interno do original) e permanecem como lacuna
> de valor não-fixável — documentados item a item.

### Correção (21/12/2026): IFEO MitigationOptions — 12 itens por processo
Os `MitigationOptions`/`MitigationAuditOptions` (0x22×16) do honest são gravados por **processo** num loop
(`m__0008_2002 = [dwm.exe, lsass.exe, svchost.exe, WmiPrvSE.exe, winlogon.exe, csrss.exe]`), não na chave-raiz
`…\Image File Execution Options`. Corrigido: 2 itens de raiz → **12 itens** `orig-ifeo-<proc>-mitigation(options|auditoptions)`
em `TweaksOriginaisRestantes.cs` → total **114** (catálogo **84 + 218 + 114 = 416**).
Contagem do honest (400 chaves únicas extraídas, que sumarizam o loop em 1 chave-raiz): ① **377** (330 diretos +
2 IFEO + 41 GPU em `GpuDriverTweaks` + 4 write-cache em `CacheEscrita`) · ③ **23** dinâmicos sem literal ·
② 0 · pendente 0.


## 5. Honest 2.0 — grupos por script/serviço fora do ledger de SetValue (21/12/2026)

O levantamento de `SetValue` (400 chaves) não incluía os grupos que o original aplica por helpers,
`sc.exe`, `schtasks`/Schedule.Service e PowerShell. Recuperados do descompilado e implementados embutidos:

- **Serviços** (`ServicosOriginais.cs`): 49 serviços + tarefa UCPD velocity; backup JSON do Start e restauração.
- **Tarefas agendadas** (`TarefasAgendadasOriginais.cs`): 71 tarefas; script COM Schedule.Service com snapshot
  `SchedTasks.snap` na mesma chave HKCU do original; desativar/restaurar.
- **Debloat** (`DebloatAppxOriginal.cs`): 44 apps Appx (Id/nome/StoreId) via PowerShell oculto, sem MinSudo.
- **Windows Defender** (`DefenderOriginal.cs`): Modo Seguro (11 escritas), Modo Agressivo (40 escritas + 16
  serviços Start=4 + 6 serviços parados + 5 tarefas + IFEO SmartScreen + persistência) e Restauração (43
  escritas + 15 serviços + 5 tarefas + Set-MpPreference 1/2).
- **USB Power** (`UsbPowerOriginal.cs`): 5 valores por dispositivo USB (`Enum\USB`), backup/restauração.
- **Win32 priority** (`Win32PrioridadeOriginal.cs`): 5 presets (0x1A, 0x2A, 0x26, 0x28, 0x0FFFF311), usando
  `MotorTweaks` (0x1A/0x26 reutilizam `priority-separation-26`/`priority-separation` do catálogo).
- **Processos auxiliares ocultos** (`ProcessoOculto.cs`): `sc`, `schtasks`, `taskkill` e PowerShell sempre com
  `CreateNoWindow` + `WindowStyle.Hidden`.
- **Testes:** `OriginaisAvancadosTests` (6) → **395/395**; `dotnet build` 0/0.
- **Pendências registradas:** MSI/IRQ por dispositivo (original ativa MSI + DevicePriority/DevicePolicy/
  AssignmentSetOverride; `MsiIrq.cs` segue só leitura), revisão do Game Mode automático e validação em máquina
  real (Windows 10/11, Intel/AMD/NVIDIA). Detalhes em [`honest2_implementacao.md`](honest2_implementacao.md).


### MSI/IRQ + revisão do Game Mode (21/12/2026)
- **MSI/IRQ Features** (`MsiIrqOriginal.cs`): filtros literais do original — 1 GPU dedicada (VEN_10DE/1002, classe
  4d36e968, exclui iGPU Intel UHD/HD e Radeon Vega/APU), todos os controladores USB (classe 36fc9e60) e todos os
  dispositivos de áudio (`DeviceDesc` contém "audio"); aplica `MSISupported=1`, apaga `MessageNumberLimit`,
  `DevicePolicy=0`, apaga `AssignmentSetOverride`/`DevicePriority`; marcador `HKLM\SOFTWARE\MSIIRQ` (`MSIIRQ=1`).
  Backup JSON com os mesmos campos do `msi_backup.json` original (lê também o backup original em
  `%APPDATA%\honestTweaks\msi_backup.json` na restauração); sem backup, remove os valores dos dispositivos atuais.
- **Game Mode (revisão):** o toggle "Game Mode" do original (`_0006_2001_2000`) é só visual — nenhum código lê seu
  estado nem há detector de jogo/handler; o efeito real já é coberto no SevenzinTwks por `Jogos.cs`/`GestorJogos`.
- Testes: `OriginaisAvancadosTests` agora com 7 testes → **396/396**; build 0/0.


### Adaptação ao hardware do PC (21/12/2026)
- `PerfilHardware` (novo): detecta CPU (Intel/AMD/Outro; registro `CentralProcessor\0` + fallback WMI) e todas as
  GPUs presentes (WMI + PCI + classe de display), com `GpuPrincipal` (dedicada antes da iGPU) e `Resumo`.
- `RequisitosHardware` (novo): classifica tweaks por `ComponenteHardware` (Nenhum/universal, CpuIntel, CpuAmd,
  GpuNvidia, GpuAmd, GpuIntel) — 59 tweaks de GPU AMD (11 `amd-*`, 8 DVR, 3 amdkmdap, 37 grupo FpsApp); 357
  universais. `Filtrar`/`FiltrarGrupos` escondem os de outro hardware e grupos vazios.
- `AjustesView`: seções/grupos montados com `FiltrarGrupos(PerfilHardware.Atual)`; cabeçalho mostra perfil e
  contagem de ocultos (Intel+NVIDIA → 37 grupos/357 tweaks; com GPU AMD → 40/416).
- `GpuView`: seções NVIDIA e AMD independentes (ambas se houver ambas), Overclock NVIDIA só com NVIDIA, aviso
  para GPU Intel (sem valores literais no original).
- `InicioView`: prontidão usa `GpuPrincipal` (corrige notebook Intel iGPU + NVIDIA dGPU).
- Testes: `HardwareAdaptacaoTests` (4) → **400/400**; build 0/0. Detalhes em [`adaptacao-hardware.md`](adaptacao-hardware.md).
