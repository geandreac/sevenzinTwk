# Adaptação ao hardware do PC (21/12/2026)

> **Pedido do dono:** o app deve se adaptar a cada computador: se a CPU/GPU for Intel, mostrar apenas o que
> se aplica à Intel; se houver AMD, mostrar o que se aplica à AMD — cada ajuste para o seu componente e a
> otimização completa para cada componente presente.

## 1. Detecção — `PerfilHardware` (Diagnostics)
- **CPU** (`FabricanteCpu`: Intel, AMD, Outro, Desconhecido): lê `HKLM\HARDWARE\DESCRIPTION\System\CentralProcessor\0`
  (`VendorIdentifier` + `ProcessorNameString`), com fallback WMI `Win32_Processor` (`GenuineIntel`/`AuthenticAMD`).
- **GPUs** (`FabricanteGpu`: NVIDIA, AMD, Intel, Desconhecido): combina WMI `Win32_VideoController`
  (`DiagnosticoGpu.Coletar`), `PlacasVideoPci.Coletar` (placa no PCI, inclusive sem driver) e as chaves de classe
  de display `HKLM\SYSTEM\CurrentControlSet\Control\Class\{4d36e968-…}\####` (`DriverDesc`/`ProviderName`).
- `PerfilHardware.Atual` detecta uma vez por processo (thread-safe). `GpuPrincipal` prefere a GPU dedicada
  NVIDIA/AMD à Intel integrada. `Resumo` exibe ex.: `CPU Intel · GPU NVIDIA · GPU Intel`.
- Funções puras testáveis: `DetectarCpu(fabricante, nome)`, `DetectarGpus(nomes)`.

## 2. Requisitos por tweak — `RequisitosHardware` (Diagnostics)
- `[Flags] ComponenteHardware`: `Nenhum` (universal), `CpuIntel`, `CpuAmd`, `GpuNvidia`, `GpuAmd`, `GpuIntel`.
- Mapa por id de tweak (e por grupo inteiro, ex.: `g-app-fpsapp` → `GpuAmd`):
  - **GPU AMD (59 tweaks)**: 11 `amd-*` (Radeon/AMD), 8 de `HKCU\Software\AMD\DVR`, 3 do driver `amdkmdap`,
    37 do estado `FpsApp\Tweaking` (Registry-Mod/AMD).
  - Todo o resto do catálogo (357 tweaks) é **universal** (Windows, kernel, energia, áudio, rede, mouse, etc.).
- `EhAplicavel(tweak, perfil)` / `Filtrar(tweaks, perfil)` / `FiltrarGrupos(perfil)`:
  - Tweaks universais aparecem em qualquer PC.
  - Tweaks `GpuAmd` só aparecem se o PC tiver **GPU AMD detectada**.
  - Grupos que só têm itens de outro hardware somem inteiros (ex.: tela Ajustes numa máquina Intel + NVIDIA
    esconde `AMD: Radeon Chill e power gating`, `AMD DVR` e `FpsApp`); grupos mistos (ex.: `DPC, watchdog e driver
    AMD (amdkmdap)`) mantêm a parte universal e escondem só a parte AMD.
  - A arquitetura já aceita `CpuIntel`/`CpuAmd`/`GpuNvidia`/`GpuIntel` para novos tweaks.

### Números por perfil (verificado em `HardwareAdaptacaoTests`)
| Perfil | Grupos visíveis | Tweaks visíveis | Ocultos |
|---|---:|---:|---:|
| Intel + NVIDIA (ou Intel/desconhecido sem GPU AMD) | 37 de 40 | 357 de 416 | 59 (GPU AMD) |
| Qualquer PC com GPU AMD (ex.: AMD + AMD, Intel + AMD) | 40 de 40 | 416 de 416 | 0 |

## 3. Onde o filtro atua
- **`AjustesView`**: monta as seções/grupos com `RequisitosHardware.FiltrarGrupos(_perfil)`. O cabeçalho mostra
  `"X de N grupos ativos"` (N = grupos aplicáveis) e `"A de B ajustes aplicados · <perfil> · K ajustes de outros
  hardwares ocultos"`. A busca, os toggles em grupo e "Ver ajustes" trabalham só sobre os itens aplicáveis.
- **`GpuView`**: seções de driver NVIDIA e AMD independentes (aparecem só se o fabricante estiver presente; se o PC
  tiver as duas, aparecem as duas); "Overclock (NVIDIA)" só aparece com NVIDIA; para GPU Intel aparece aviso com os
  ajustes do sistema gráfico (HAGS/TDR), já que o original não traz valores de registro específicos para Intel.
- **`InicioView`**: a "Prontidão para jogos" usa `PerfilHardware.Atual.GpuPrincipal` (dedicada antes da iGPU) —
  corrige notebooks Intel + NVIDIA, onde antes o adaptador Intel podia ser escolhido e os grupos de driver NVIDIA
  não entravam na prontidão.

## 4. Honestidade sobre "cada plataforma"
- O `honest.exe` (02/12/2026) traz valores literais específicos de **GPU AMD** (Radeon/DVR/amdkmdap/FpsApp) e
  grupos de driver **NVIDIA/AMD** (`GpuDriverTweaks`, tela GPU). **Não** existem no original tweaks literais
  exclusivos de CPU Intel/AMD nem de GPU Intel; os ajustes de CPU/Windows são universais. Nada foi inventado:
  os tweaks universais aparecem para todos e os específicos existentes só para o fabricante correspondente.
- Se o dono quiser, é possível acrescentar novos tweaks `CpuIntel`/`CpuAmd`/`GpuNvidia`/`GpuIntel` (com valores
  documentados) e eles já serão filtrados automaticamente por `RequisitosHardware`.
