# 08 — Build `honest.exe` (02/12/2026): triagem, diff e otimizações

> **Alvo:** `Z:\Computador\Downloads\honest (1)\honest.exe` → cópia de trabalho `C:\re\honest\honest.exe`
> **SHA-256:** `39B5D1CCD2A0395DB0266AB8B62BD5C11ABEBEF9A1B8056101D827588EB9ADAA` · **57.481.728 bytes**
> **Método:** engenharia reversa **estática** — o binário **nunca foi executado**. Toda afirmação é
> `[CONFIRMADO]` (lido do arquivo/código descompilado), `[INFERIDO]` ou `[LACUNA]`.

## 1. Identidade e estrutura

| item | valor | confiança |
|---|---|---|
| PE | PE32+ x64, 2 seções (`.text` 57.355.084 / `.rsrc` 125.782), subsystem GUI | [CONFIRMADO] |
| Timestamp PE | 1796236134 → **2026-12-02** (build mais novo que o `geandre_v4` de 17/11/2026) | [CONFIRMADO] |
| CLR / metadados | v4.0.30319, runtime v2.5, Eazfuscator (stream `#-`) | [CONFIRMADO] |
| Assembly | **Honest Tech 2.5.1.0** (mesmo nome/versão do v3/v4) | [CONFIRMADO] |
| Tabelas | TypeDef 1131 · MethodDef 24105 · Field 5738 · ManifestResource 115 · AssemblyRef 1.000.013 (13 reais + 1M falsas) | [CONFIRMADO] |
| Recursos | 115 manifestos (113 idênticos ao v4), 14 `.resources` ofuscados idênticos, mesmos ícones/fontes/scripts | [CONFIRMADO] |

**Cadeia de builds analisados:**

| build | SHA-256 | bytes | arquivos |
|---|---|---|---|
| v3 (out/2026) | `70DC5163…AFCB72` | 68.518.400 | `C:\re\geandre_v3\` + `docs/engenharia-reversa/00–06` |
| v4 (17/11/2026) | `D5FDDC8D…A0491` | 57.389.568 | `C:\re\geandre_v4\` |
| **honest (02/12/2026)** | **`39B5D1CC…ADAA`** | **57.481.728** | **`C:\re\honest\`** |

## 2. Como foi descompilado (estática, sem executar)

1. **Triagem** (`C:\re\honest\triagem.py`) — PE/CLR/streams/tabelas/strings (60.488 ASCII, 680 UTF-16, 184 PNG, 110 JPEG).
2. **Cleaner** (`C:\re\honest\tools\clean.py`, adaptado da v3) — remove os 1.000.000 `AssemblyRef` falsos,
   reescreve o bloco de metadados e substitui os 14.528 sites da cifra inline por `ldstr "<texto>"`:
   `AssemblyRef 1.000.013 → 13`; metadados `29.025.252 → 1.495.676` bytes; `#US 3.304 → 475.276` bytes;
   **14.528 strings decriptadas (7.203 únicas), 0 falhas**; decoder = MethodDef RID **331** (`string(byte[],int,int)`).
3. **ILSpy 8.2** (`ilspycmd -p -r refs`, com `DOTNET_ROLL_FORWARD=Major`) → `C:\re\honest\src_ilspy\---.cs`
   (14,5 MB, 386.792 linhas de C# legível com strings literais).

> O ILSpy original travava na tabela inflada de `AssemblyRef`; o cleaner foi o que abriu o caminho (mesma técnica da v3).

## 3. Diff estrutural honest × v4 × v3

### 3.1 Metadados
- **honest vs v4:** +2 tipos, +5 campos, **+95 métodos**, +1 `MemberRef` (`ContainsKey`), +2 `NestedClass`,
  −5 `Param`, −3 `StandAloneSig`. TypeDef 1131 (v4: 1129), MethodDef 24105 (v4: 24010).
- **Recursos:** 113 de 115 idênticos ao v4. Mudaram só: `Honest.native.clrjit_host.dll`
  (6.683.136 → **6.744.576** bytes — runtime embutido) e 1 blob cifrado (140.548 B, re-chaveado pela
  ofuscação). Todos os `.resources`, scripts, ícones, fontes, `PciIds` e `manifest.json` idênticos.
- **Strings decriptadas:** v4 14.427 (7.119 únicas) → honest **14.528 (7.203 únicas)**: **+133 novas, −49 removidas**.

### 3.2 Funcionalidades removidas no honest (vs v4)
- Remoção do pacote Copilot (`Get-AppxPackage -AllUsers Microsoft.Copilot* | Remove-AppxPackage` e mensagens
  "Copilot removido com sucesso!" etc.) — **a política `TurnOffWindowsCopilot=1` continua**.
- Comandos `reg add` de **desligar VBS/HVCI/DeviceGuard** e `VulnerableDriverBlocklistEnable=0`
  (não estão mais nas strings de otimização; o helper de proteção `DeviceGuard\...\Enabled=1` permanece).
- `HideRecommendedSection` (3 `reg add`), `Start_TrackDocs/Progs/IrisRecommendations/AccountNotifications`,
  tweaks de ASPM/PCIe (`EnableDIPM`, `EnableHIPM`, `EnableHDDParking`, `SelectiveSuspendTimeout`),
  `WdfDirectedPowerTransitionEnable`, `D3ColdSupported`, `SystemInputSuppressionEnabled`, `SuppressInputInCS`.
- **Nenhum** desses itens existia no catálogo do SevenzinTwk (ver §5) — não houve remoção no app.

### 3.3 Funcionalidades/otimizações NOVAS no honest
1. **Novo grupo de otimizações** — método descompilado `_0008()` (linha 41870 do `---.cs`): **113 escritas
   `SetValue(...)`** em 35 chaves: Áudio (HKLM + WOW6432Node + HKCU), DWM (`SOFTWARE\Microsoft\Windows\Dwm`),
   Energia (`Control\Power`, `Hibernate...`, `AllowHibernate`), Kernel (`Session Manager\kernel`,
   `Executive`, `Power`), Scheduler de GPU (`GraphicsDrivers\Scheduler`), 10 chaves extras de
   `GraphicsDrivers`, `WMI\Autologger\<22 loggers> Start=0`, `usbflags`, `SYSTEM\Input`, `Wdf`, `Storage`,
   `Diagnostics\Performance`, `CurrentVersion\Windows`, policies de `SystemRestore`/idiomas.
2. **`DirectXUserGlobalSettings`** (HKCU, REG_SZ): `"SwapEffectUpgradeEnable=1;VRROptimizeEnable=0;"`.
3. **`MouseSensitivity="10"`** (HKCU `Control Panel\Mouse`, REG_SZ).
4. **Perfil de jogo: item "CPU/IO"** ("High process priority" / "Prioridade alta no processo",
   chave interna `gameCpuIo`) — corresponde no SevenzinTwk a `PerfilJogo.Prioridade = Alta` (já coberto).
5. Textos de UI novos: "Aplicado agora", "Aplicando {0} de {1}…", "Clique de novo p/ reverter",
   "Detectada · ajustes NVIDIA/AMD liberados/disponíveis" (trilíngue EN/PT/ES).

### 3.4 Valores divergentes entre builds (registradores)
- `GlobalTimerResolutionRequests`: o "aplicar tudo" grava **1** (linha 41842) e o novo grupo grava **0**
  (linha 41887); a chamada ao novo grupo ocorre depois → **efetivo 0**. O SevenzinTwk mantém a opção
  `timer-global-1ms` (=1) e não cria a conflitante (=0) — **documentado**.
- `Win32PrioritySeparation`: continua **dinâmico** `(int)obj._0002` (no novo grupo há `22` literal à parte) —
  SevenzinTwk mantém 38/26 (divergência já registrada).
- `VisualFXSetting`: `2` em um caminho, `3` em outro, e `DeleteValue` em um terceiro — valores contextuais.
- `HibernateEnabledDefault`: 0 no "apply" principal; 1 em outro ponto (dinâmico).
- `MinAnimate`: `"0"` REG_SZ no catálogo antigo; uma ocorrência `"1"` String no honest (outro contexto).

## 4. Catálogo extraído (`SetValue`) do `honest.exe`

- Extração sequencial do `---.cs`: **464 chamadas `SetValue`**, **400 chaves únicas** `(hive, chave, nome)`.
- Desses: 49 são estado interno do app (`FpsApp`, `FpsNvidia`, `HonestTech`, `honestTweaks`, `DpcOptimization`,
  `MemoryManagementTweak`, `MSIIRQ`, `.DEFAULT` etc.), ~70 são itens situacionais/por-dispositivo/dinâmicos
  (write-cache por disco, IFEO por processo, atributos de mitigações binários, `UserGpuPreferences` por jogo,
  associações do Photo Viewer, consentimentos etc.), **124 já estavam cobertos** no código do SevenzinTwk.
- **218 itens novos** entraram no catálogo do SevenzinTwk (`TweaksHonest.cs`, ver §5): 172 literais dos
  3 métodos de "aplicar" + 17 extras limpos + 22 autologgers WMI + 13 do grupo Internet/Steam/Teclado.

**Lacunas/decision no honest (documentadas):**
- `HKEY_USERS\.DEFAULT\Control Panel\{Mouse,Sound}` (`Beep`, `ExtendedSounds`) — `Colmeia` do app só modela
  HKCU/HKLM; não implementado.
- `IFEO PerfOptions` (`Discord.exe\CpuPriorityClass=2`, `lsass.exe\CpuPriorityClass=4` [Realtime / crítico]) —
  **não implementado** por risco (mesma decisão anterior).
- `DpcWatchdogPeriod/DpcTimeout/DpcWatchdogProfileOffset=0` — **não implementado** (mascara instabilidade).
- Valores dinâmicos (`Dpc...`, `DevicePolicy`, `MessageNumberLimit`, `AssignmentSetOverride` etc.) —
  impossíveis de fixar literalmente; [LACUNA].
- `DeviceGuard` (VBS/HVCI=1) — é reabilitação de proteção, não otimização; o catálogo já tem `hvci-off`.

## 5. O que foi implementado no SevenzinTwk (02/12/2026)

| item | onde | detalhe |
|---|---|---|
| **218 tweaks novos** | `src/Sevenzin.Diagnostics/TweaksHonest.cs` (novo) | 172 literais dos 3 métodos de "aplicar" do honest − `HKEY_USERS`/IFEO + 17 extras limpos + 22 autologgers + 13 (Internet/Steam/Teclado); concatenados em `CatalogoTweaks.Todos` (84 → **302**) |
| Categorias novas | — | `Áudio` 21 · `Kernel` 10 · `Energia` 27 · `Armazenamento` 3 · `Sistema` 5 · `Diagnóstico` 1 · `Rede` 3 · `Teclado` 3 (além de Visual/Telemetria/Desempenho/GPU/Segurança/Jogos/Privacidade/Mouse) |
| Segurança | — | 6 itens novos em `Segurança` com `ExigeConfirmacao=true` e risco `ALTO` (SEHOP/CFG/DriveRemapping/UAC virtualization/installer detection) |
| String REG_SZ | — | `DirectXUserGlobalSettings` = `SwapEffectUpgradeEnable=1;VRROptimizeEnable=0;` (e `MouseSensitivity="10"`, `InitialKeyboardIndicators`/`KeyboardDelay`/`KeyboardSpeed`) |
| Arquivos originais | `original/honest/` (novo) | 115 recursos byte-idênticos + `descompilado/*.cs` (ILSpy verbatim) + `otimizacoes/*.json` (464 SetValue, 348 comandos, strings decriptadas) + `manifest.json` (SIZE+SHA-256) — ver §6 |
| Rede global | `RedeGlobal.cs` | + `timestamps=disabled` no aplicar e `timestamps=default` no restaurar (comandos literais do honest); `wu-drivers-off` corrigido para a chave exata do original `SOFTWARE\Microsoft\WindowsUpdate\UX\Settings` |
| Testes | `tests/Sevenzin.Tests/TweaksHonestTests.cs`, `RedeGlobalTests.cs` | 4+1 testes: 218 únicos, invariantes (admin⇔HKLM), literais, regra de Segurança, aplicar/desfazer no `MotorTweaks`, parse de timestamps EN/PT; `GuiasENotificacoesTests` ajustado (Mouse: 4 → 5) |
| Build/testes | — | `dotnet build` 0/0 · `dotnet test` **380/380** |

**Distribuição dos 218 por categoria:** Visual 56 · Energia 27 · Telemetria 27 · Áudio 21 · Desempenho 20 ·
GPU 20 · Jogos 13 · Kernel 10 · Segurança 6 · Sistema 5 · Armazenamento 3 · Rede 3 · Teclado 3 ·
Privacidade 2 · Diagnóstico 1 · Mouse 1.

## 6. Arquivos ORIGINAIS no repositório (`original/honest/`)

Cópia **verbatim** dos arquivos do `honest.exe` para dentro do repositório (sem alteração e sem
refatoração de linguagem), com `manifest.json` (tamanho + SHA-256 de cada arquivo) e `README.md`:

- `recursos/` — os **115 recursos embutidos** no binário, byte-idênticos (ícones, fontes, scripts
  PowerShell, JSON, `PciIds`, DLLs nativas/Costura, `.resources`; nomes ofuscados sanitizados para
  arquivo e mapeados em `manifest.json` → `nome_original`). ~19,6 MB.
- `descompilado/` — a saída do ILSpy 8.2 (6 arquivos `.cs`, incluindo `---.cs` com 14,5 MB), exatamente
  como gerada (identificadores ofuscados preservados, strings decifradas pelo cleaner). ~15,2 MB.
- `otimizacoes/registro_setvalues.json` — 464 chamadas `SetValue(...)` (linha, hive, chave, nome, valor, tipo),
  sem filtro.
- `otimizacoes/comandos_originais.json` — 348 comandos únicos (`powercfg`, `netsh`, `bcdedit`, …), com a linha.
- `otimizacoes/strings_decriptadas.json` — 14.528 strings (7.203 únicas) decriptadas do código.

O executável original (57 MB) **não** é versionado; permanece em `Z:\Computador\Downloads\honest (1)\`
(SHA-256 `39B5D1CC…ADAA`).

> Nota de qualidade: os 218 itens novos usam **nome técnico = nome do valor** (ex.: `DisableAudioEnhancements`)
> e descrição literal (`<nome>=<valor> em HKLM\<chave>`), pois o honest os aplica em bloco e não há rótulo
> individual de UI recuperável para cada um. Todos são reversíveis pelo `MotorTweaks` (backup/desfazer/auditoria).
> Os itens com "requer reinício" trazem isso na descrição/risco.
