# Ledger — fechamento contábil do original `honest.exe` (02/12/2026)

> Fonte: `Z:\Computador\Downloads\honest (1)\honest.exe` — SHA-256
> `39B5D1CCD2A0395DB0266AB8B62BD5C11ABEBEF9A1B8056101D827588EB9ADAA` (57.481.728 bytes).
> Dados literais verbatim em [`../original/honest/otimizacoes/`](../original/honest/otimizacoes/)
> (`registro_setvalues.json` = 464 chamadas / 400 chaves únicas; `comandos_originais.json` = 348 strings).
> Relatório de RE: [`engenharia-reversa/08_honest_build_dez2026.md`](engenharia-reversa/08_honest_build_dez2026.md).

## Regra do ledger

Cada item do original termina em **um** dos estados terminais:

| estado | significado |
|---|---|
| **① Implementado no SevenzinTwks** | valor/comando reproduzido literalmente e reversível (código + teste) |
| **② Excluído por decisão** | não implementado por risco técnico/segurança, com justificativa documentada |
| **③ Não aplicável** | não é otimização (estado interno do app, valor dinâmico/condicional, helper) |

`Pendente = 0` ⇒ **fechamento contábil 100%** do build honest.exe.

## 1. Registro — 400 chaves únicas `(hive, chave, nome)`

| estado | nº | itens |
|---|---:|---|
| **① Implementado no catálogo** | **228** | `Tweaks.cs` (84, incluindo `wu-drivers-off` agora em `SOFTWARE\Microsoft\WindowsUpdate\UX\Settings`) + `TweaksHonest.cs` (218) — `CatalogoTweaks.Todos` = **302** |
| **② Excluído por decisão** | **10** | `IFEO PerfOptions` (6): `Discord.exe\CpuPriorityClass=2`, `lsass.exe\CpuPriorityClass=4` (Realtime em processo crítico — risco de travar o SO), `AssignmentSetOverride`, `DevicePolicy`; `HKEY_USERS\.DEFAULT\Control Panel\{Mouse,Sound}` (4): `Beep`/`ExtendedSounds` — hive não modelado pela `Colmeia` (só HKCU/HKLM) e som padrão do usuário |
| **③ Não aplicável** | **162** | **55** chaves de estado interno do próprio app (`FpsApp\Tweaking`, `FpsNvidia`, `HonestTech`, `honestTweaks`, `DpcOptimization`, `MemoryManagementTweak`, `MSIIRQ`, `*Tweak\Applied` etc. — bookkeeping, não otimização) · **107** valores dinâmicos/condicionais/não-otimização (ex.: `PhotoViewer.FileAssoc.*` (11 associações), `Control Panel\Desktop` wallpaper/fontes, `ConsentStore` permissões, `UserGpuPreferences` por jogo, `Tenant...`, atributos binários de mitigação, `DpcWatchdog*=0` [mascararia instabilidade], reativações contextuais) |
| **Total** | **400** | 228 + 10 + 162 = **400** · **pendente = 0** |

## 2. Comandos — 348 strings únicas do código descompilado

| grupo | nº strings | estado | onde |
|---|---:|---|---|
| `powercfg` (índices AC+DC do plano + hibernate + duplicação) | 273 | ① Implementado | `IndicesEnergiaOriginal.cs` (AC+DC literais) + `GestorEnergia` (`-duplicatescheme`, `-changename`, `-setactive`, `-hibernate off`; plano "SevenzinTwks" com os índices; fábrica intacta; reversível) |
| `Reg.exe add` (mouse, teclado, Steam, temas, Ctrl Panel, MM…) | 34 | ① Implementado (como itens do catálogo) | valores equivalentes em `Tweaks.cs` / `TweaksHonest.cs` (ex.: `MouseSpeed`, `MouseThreshold1/2`, `KeyboardDelay/Speed/InitialKeyboardIndicators`, 7 chaves do Steam, `NoLazyMode`, `NetworkThrottlingIndex`, `SystemResponsiveness`, `UseOLEDTaskbarTransparency`…); os 3 templates genéricos (`reg.exe add "{_0008}"…`) são ③ não aplicáveis |
| `Disable-NetAdapter*` (21: 7 offloads/QoS/PowerMgmt + 14 bindings `ms_*`) | 21 | ① Implementado | `OtimizacoesSistema.ComandosDesativarRedeOriginal` / `ComandosRestaurarRedeOriginal` (+ cartão em Ajustes → "Rede avançada") |
| `$n=Get-NetAdapter…Set-NetAdapterAdvancedProperty` (keywords) + reversão | 2 | ① Implementado | `OtimizacoesSistema.ScriptKeywordsAdaptador` / `ScriptKeywordsAdaptadorRestaurar` (literais) |
| `Set-NetTCPSetting -SettingName internet -MinRto 300 -ScalingHeuristics disabled` (+ reversão) | 2 | ① Implementado | `OtimizacoesSistema.AplicarTcpInternet` / `RestaurarTcpInternet` |
| `Disable-MMAgent -MemoryCompression -ApplicationPreLaunch` | 1 | ① Implementado | `OtimizacoesSistema.DesativarMmAgent` (já existia) |
| `Set-MpPreference` (privacidade: `-SubmitSamplesConsent 2`, `-MAPSReporting 0` + reversão `1`/`2`) | 4 | ① Implementado | `OtimizacoesSistema.AplicarDefenderPrivacidade` / `RestaurarDefenderPrivacidade` (+ cartão em Ajustes) |
| `netsh int tcp set global/supplemental …` (autotuning, congestion, timestamps) | (literais em argumentos) | ① Implementado | `RedeGlobal` (autotuninglevel=normal, ctcp via `set supplemental`, `timestamps=disabled`; reversão `timestamps=default`/congestion default) |
| `bcdedit /set disabledynamictick yes` | (literal em argumento) | ① Implementado | `TimersBoot` (chaves de boot do original: disabledynamictick, useplatformtick, tscsyncpolicy — com leitura e reversão) |
| `sc.exe stop MDCoreSvc/WinDefend/WdNisSvc` + `reg add …\WinDefend … Start=4` + `schtasks.exe` (tarefa `honestOS-DefenderDisable`) | 3 | ② Excluído por decisão | desligar o Defender por completo (serviços + tarefa na inicialização) — risco de segurança; o SevenzinTwks mantém apenas os tweaks de registro com confirmação explícita e o `Set-MpPreference` de privacidade |
| `Add-MpPreference -ExclusionPath/-ExclusionProcess` | 2 | ② Excluído por decisão | exclusão de pastas/processos inteiros do antivírus — não é otimização; risco de segurança |
| `Set-ExecutionPolicy -ExecutionPolicy Unrestricted` | 1 | ③ Não aplicável | helper interno do original para executar scripts |
| `Set-ItemProperty` / `Remove-ItemProperty -Path` (templates) | 2 | ③ Não aplicável | helpers genéricos de script (valores dinâmicos) |
| `Get-AppxPackage`/`Add-AppxPackage`/`Remove-AppxPackage` e helpers (`netsh`, `sc.exe`, `schtasks.exe`, `reg.exe` isolados) | — | ③ Não aplicável / ② | strings de programa/argumento separadas; removida a desinstalação de Copilot/Edge no próprio original (ver §3) |

## 3. O que o honest.exe removeu em relação ao build anterior (v4/v3)

Registrado no §3.2 de `08_honest_build_dez2026.md`: uninstall do Copilot, `reg add` de VBS/HVCI/DeviceGuard,
`VulnerableDriverBlocklistEnable=0`, `HideRecommendedSection`, `ASPM/DIPM/HIPM/HDDParking`,
`Start_TrackDocs`, `WdfDirectedPowerTransitionEnable`, `D3ColdSupported`, etc. — **nenhum desses
existia no SevenzinTwks**, não houve remoção no app.

## 4. Arquivos e funcionalidades implementadas (resumo)

| área | arquivo |
|---|---|
| Catálogo honest (218) | `src/Sevenzin.Diagnostics/TweaksHonest.cs` (concatenado em `CatalogoTweaks.Todos`, `Tweaks.cs`) |
| Rede global / timestamps | `src/Sevenzin.Diagnostics/RedeGlobal.cs`; UI em `AjustesView` |
| Rede avançada (TCPSetting, keywords, 21 bindings/offloads) + Defender privacidade (Set-MpPreference) | `src/Sevenzin.Diagnostics/OtimizacoesSistema.cs`; UI em `AjustesView` (cartões novos) |
| Energia (134 AC + 134 DC) | `IndicesEnergiaOriginal.cs` + `Energia.cs` |
| Boot (bcdedit) | `TimersBoot.cs` |
| Arquivos originais verbatim (recursos/descompilado/otimizações) | `original/honest/` + `.gitattributes` (`original/** -text`) |
| Testes | `TweaksHonestTests`, `RedeAvancadaTests`, `RedeGlobalTests`, `TweaksTests` … |

**Build/testes:** `dotnet build` 0/0 · `dotnet test` **382/382**.

## 5. Números finais

- Registro do honest: **400** chaves únicas → ① 228 · ② 10 · ③ 162 · **pendente 0**.
- Comandos do honest: **348** strings → ① implementados (powercfg, rede, MMAgent, Defender privacidade…)
  · ② excluídos (desligar Defender via serviços/tarefa, exclusões de antivírus) · ③ helpers/não aplicáveis.
- **Fechamento contábil: 100% (0 itens sem classificação).**

> Honestidade: o fechamento é **contábil** (todos os itens do build classificado em estado terminal).
> A validação **em máquina real** (aplicar → reler → desfazer) dos itens ① ainda precisa ser executada em
> ambiente controlado — é a pendência de campo, não de cobertura.
