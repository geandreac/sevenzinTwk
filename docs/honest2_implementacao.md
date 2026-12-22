# Honest 2.0 — implementação completa do original no SevenzinTwks

> **Ordem do dono (21/12/2026):** "O programa original Honest deve ser completamente implementado. Deixe os
> programas ocultos e até mesmo todos os ajustes dentro do aplicativo. Eu quero que ele seja um Honest 2.0.
> … até 31 de dezembro. Dia 1 de janeiro é o lançamento do SevenzinTwks."
> **Fonte:** `honest.exe` (SHA-256 `39B5D1CC…ADAA`, 02/12/2026), `original/honest/descompilado/---.cs`.
> **Regra:** tudo embutido no app; processos auxiliares sempre ocultos (`ProcessoOculto`: `CreateNoWindow` +
> `WindowStyle.Hidden`); toda ação no Windows pede confirmação e tem restauração quando possível.

## 1. Implementado neste ciclo (21/12/2026)

O ledger anterior (400 chaves `SetValue`) cobria só as escritas diretas de registro. O código descompilado
revelou grupos do original aplicados por **helpers, `sc.exe`, `schtasks`/Schedule.Service e PowerShell**
(listas de serviços, tarefas, apps, políticas do Defender). Eles foram recuperados e implementados:

| Grupo do original | Módulo (Diagnostics) | Literais recuperados | Reversão |
|---|---|---|---|
| **Serviços** (`_0002_2000_2004`) | `ServicosOriginais.cs` | **49 serviços** (`sc config "<svc>" start= disabled`) + tarefa `UCPD velocity`; amostra de estado (4 serviços, ≥3 com `Start=4`) | backup JSON do `Start` de cada serviço existente (`%LOCALAPPDATA%\Sevenzin\servicos-originais-backup.json`); restaurar usa o backup (ou `demand`) e reabilita a tarefa UCPD |
| **Tarefas agendadas** (`_0008_2001_2004`) | `TarefasAgendadasOriginais.cs` | **71 tarefas** exatas; script COM `Schedule.Service` (só desativa `Enabled` e salva snapshot `SchedTasks.snap` em `HKCU\SOFTWARE\Classes\Interface\{9F8B4A2D-…}\ProxyStubClsid32`, marcador `SchedTasks` — mesma chave/nomes do original) | restaura pelo snapshot (ou lista completa se não houver); apaga marcador/snapshot |
| **Debloat** (`_000E_2000_2004`) | `DebloatAppxOriginal.cs` | **44 apps** (Id, nome, StoreId quando havia): `Get-AppxProvisionedPackage`/`Remove-AppxProvisionedPackage` + `Get-AppxPackage -AllUsers`/`Remove-AppxPackage` | irreversível (reinstalar pela Store). **Divergência:** não baixa o `MinSudo.exe` do Dropbox do original; roda com a elevação do SevenzinTwks |
| **Windows Defender** (`_0005_2008`, `_000F_2008`, `_0008_2003`) | `DefenderOriginal.cs` | **Modo Seguro:** 11 escritas; **Modo Agressivo:** 40 escritas + 16 serviços `Start=4` + 6 serviços parados + 5 tarefas desativadas + IFEO `smartscreen.exe` + script/tarefa de persistência; **Restauração:** 43 escritas + 15 serviços restaurados + 5 tarefas reabilitadas + `Set-MpPreference 1/2`; marcador `HKLM\SOFTWARE\WinDefenderTweak` (`Applied`/`Mode` = `Safe`/`Aggressive`) | restauração completa ao padrão do Windows |
| **MSI/IRQ Features** (`_0006_2001`, `_0008()`, `_000E()`, `_0006()`, helpers `377754–378202`) | `MsiIrqOriginal.cs` | **1 GPU dedicada** (primeira em `Enum\PCI` com `VEN_10DE`/`VEN_1002`, classe `4d36e968`, exclui Intel UHD/HD e Radeon Vega/APU, exige GeForce/RTX/GTX/Radeon RX/R9/R7) + **todos os controladores USB** (classe `36fc9e60`, USB controller/host/xHCI/EHCI) + **todos os dispositivos de áudio** (`DeviceDesc` contém "audio"); para cada um: `MSISupported=1`, apaga `MessageNumberLimit`, `DevicePolicy=0`, apaga `AssignmentSetOverride` e `DevicePriority`; marcador `HKLM\SOFTWARE\MSIIRQ` (`MSIIRQ=1`) | backup JSON em `%LOCALAPPDATA%\Sevenzin\msi-irq-backup.json` com os mesmos campos do `msi_backup.json` original (`DeviceName`/`DeviceType`/`RegistryPath`/`MSISupported`/`MessageNumberLimit`/`DevicePriority`/`DevicePolicy`); restaurar lê também o backup do original em `%APPDATA%\honestTweaks\msi_backup.json` se o nosso não existir; sem backup, remove os valores dos dispositivos atuais (lógica literal do original) |
| **Dispositivos USB (USB Power)** (`_000E_2008_2004`) | `UsbPowerOriginal.cs` | `EnhancedPowerManagementEnabled` (dispositivo) + `AllowIdleIrpInD3`, `EnableSelectiveSuspend`, `SelectiveSuspendEnabled`, `SelectiveSuspendOn` (`Device Parameters`) zerados em cada dispositivo de `HKLM\SYSTEM\CurrentControlSet\Enum\USB`; marcador `HKLM\SOFTWARE\USBPowerTweak` | backup JSON dos valores originais (`usb-power-backup.json`) restaurado item a item |
| **Game Mode** (revisão) | — (conclusão de RE) | **Auditoria do descompilado (21/12/2026):** o toggle "Game Mode" do original (`_0006_2001_2000`) é **só visual** — nenhum código lê seu estado nem há detector de jogo/handler ligado a ele (as únicas referências são a criação do controle e a lista de UI). O original não implementa o Game Mode anunciado. | No SevenzinTwks o efeito já é coberto de forma real em `Jogos.cs`/`GestorJogos` (prioridade/afinidade P-cores/working set/timer por jogo, aplicado ao abrir e revertido ao fechar). |
| **Win32 priority** (`_0002` presets) | `Win32PrioridadeOriginal.cs` | **5 presets:** `0x1A` (26), `0x2A` (42), `0x26` (38), `0x28` (40), `0x0FFFF311`; `0x1A`/`0x26` reutilizam os tweaks do catálogo (`priority-separation-26`/`priority-separation`) | `MotorTweaks` (backup/desfazer/auditoria por preset) |

### Onde fica na interface
- `AjustesView` → seção **"Honest 2.0 — avançado do original (embutido)"** (cartão após "Defender: privacidade"):
  Serviços (49), Tarefas agendadas (71), Debloat (44), Windows Defender completo (Seguro/Agressivo/Restaurar),
  USB Power (Aplicar/Restaurar), MSI/IRQ Features (Aplicar/Restaurar) e Win32 priority (5 presets).
- Todos os botões: exigem administrador (prompt de elevação), confirmam antes de aplicar, executam em segundo
  plano (`Task.Run`) com **processos auxiliares ocultos**, mostram status lido do estado real e registram
  notificação + toast.
- O contador de grupos da tela Ajustes continua **40 grupos / 416 tweaks** (os itens acima são ações de
  script/serviço, não tweaks de registro por valor).

### Testes
`tests/Sevenzin.Tests/OriginaisAvancadosTests.cs` (7 testes): listas literais (49 serviços, 71 tarefas, 44 apps),
scripts (inclui todas as entradas; `-EncodedCommand` < 30.000 chars), Debloat sem `MinSudo`/Dropbox, literais e
listas do Defender (seguro 11, agressivo 40 + 16 serviços, restauração 43 + 15 serviços/5 tarefas), USB Power,
filtros + formato de backup do MSI/IRQ e presets Win32. **`dotnet test` 396/396 · `dotnet build` 0/0.**

## 2. O que ainda falta para 31/12 (transparência)

1. ~~MSI/IRQ Features~~ — **implementado** (`MsiIrqOriginal.cs` + cartão na tela Ajustes + teste).
2. ~~Game Mode~~ — **revisado**: o toggle do original é só visual (sem lógica); o SevenzinTwks já cobre o
   efeito real por jogo em `Jogos.cs`/`GestorJogos`.
3. **Validar em máquina real** (aplicar → reler → desfazer) os grupos novos e os 416 tweaks em Windows 10 e 11,
   em PCs Intel/AMD e NVIDIA/AMD/Intel — em especial Defender/agendador/COM, serviços protegidos e MSI/IRQ.
4. **Pendências já conhecidas:** 23 valores dinâmicos/estado interno do app original no ledger (não são ajustes
   fixos); `Troubleshooting fixes` (Localização/Isolamento de núcleo/Notificações restaurar) já existem como
   tweaks/grupos, falta conferir o fluxo de "restaurar padrão" específico.
5. **Publicação:** nova versão (2.3.2 ou 3.0 "Honest 2.0") com portátil + instalador + release no GitHub depois
   das validações; o atual publicado é 2.3.1.
