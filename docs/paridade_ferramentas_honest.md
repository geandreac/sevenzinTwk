# Paridade com as ferramentas externas do `honest.exe` (23/12/2026)

Pedido do dono: atuar da mesma forma que o `honest.exe` em relação a `nvidiaProfileInspector.exe`,
`MSI_util_v3.exe`, `intPolicy_x64.exe`, `CRU_overclock` e os pacotes `Citizen FPS/Priv/Clean`
(`1.zip`, `2.zip`, `4.zip`).

Os binários/ZIPs referenciados pelo original foram baixados **somente para análise estática** em
`C:\re\honest\downloads_analise` (nada foi executado). O `honest.exe` em si continua só analisado
estaticamente.

## Resumo do que o original faz e o que o SevenzinTwks faz agora

| Item | Original (`honest.exe`) | SevenzinTwks |
|---|---|---|
| **nvidiaProfileInspector.exe** | Baixa `nvidiaProfileInspector.exe`, `Reference.xml` e um dos 7 `.nip` (`honest2.nip`, `Casual.nip`, `Competitive.nip`, `FPS.nip`, `honest.nip`, `Latency.nip`, `honest1.nip`) para `%TEMP%\HiddenFolder`, executa o Profile Inspector oculto com o `.nip` e apaga os arquivos. | **Nativo e equivalente**: `NvidiaDrs` grava no *Base Profile* via `nvapi64.dll` exatamente os mesmos SettingIDs, ordem, tipos e valores dos 7 `.nip` (66 IDs únicos; 20/52/52/52/14/38/33 parâmetros; inclui o valor binário `0x000F00FF`). `GpuDriverTweaks.GerarNipXml` exporta o `.nip` com a mesma estrutura. Não baixa nem executa `nvidiaProfileInspector.exe`. |
| **MSI_util_v3.exe** | Baixa para `C:\Honest Programs` e abre a ferramenta. Ela lista todos os dispositivos PCI com `Device Parameters\Interrupt Management` e grava `MSISupported` (1/0), `MessageNumberLimit` (inteiro ou remove) e `DevicePriority` em `Affinity Policy` (0=Undefined/remove, 1=Low, 2=Normal, 3=High). | **Nativo**: `MsiIrqFerramentas` (tela Windows › MSI e IRQ) lista os mesmos dispositivos PCI e aplica os mesmos valores/lógica de remoção. O modo automático "Honest 2.0" (`MsiIrqOriginal`) continua disponível em Ajustes. |
| **intPolicy_x64.exe** | Ferramenta Microsoft de Política de Afinidade de Interrupção: grava `DevicePolicy` (0..5) em `Affinity Policy` e `AssignmentSetOverride` (máscara de CPUs little-endian, usada quando `DevicePolicy=4`) e oferece reiniciar o dispositivo. | **Nativo**: `MsiIrqFerramentas.AplicarPoliticaInterrupcao` grava `DevicePolicy` e `AssignmentSetOverride` (REG_BINARY de 8 bytes little-endian) para o dispositivo escolhido; o efeito vale após reiniciar o dispositivo/PC. |
| **CRU_overclock** | Baixa `CRU_overclock.zip` (CRU.exe, reset-all.exe, restart64.exe da ToastyX) para a Área de Trabalho, extrai a pasta `CRU overclock` e avisa "Extração Concluída"; **não executa** os utilitários. | **Mesmo fluxo**: `CruOverclock` baixa o mesmo `CRU_overclock.zip`, valida e extrai com proteção zip-slip para `%USERPROFILE%\Desktop\CRU overclock` (pede confirmação se a pasta já existir). Botão na tela GPU › Ferramentas extras (Honest). Não executa os `.exe`. |
| **Citizen Priv / FPS / Clean** (`2.zip`, `1.zip`, `4.zip`) | Baixa o ZIP das URLs do Dropbox, apaga o conteúdo de `%LOCALAPPDATA%\FiveM\FiveM.app\citizen` e extrai o pacote (raiz `citizen/`) em `FiveM.app`. | **Mesmo fluxo + backup**: `CitizenFiveM` baixa da mesma URL, valida o ZIP, move a pasta `citizen` atual para `%LOCALAPPDATA%\Sevenzin\Backups\FiveM\backup_*`, limpa/extrai o pacote em `FiveM.app` e oferece "Restaurar backup do Citizen". Botões na tela Jogos. |
| **GTA V — PC Potato / PC Clean** (mesma tela) | Cria `%APPDATA%\CitizenFX\PC Potato.xml` (1280×1024@75, VSync=1) ou `PC Clean.xml` (1920×1080@60, VSync=0), com XML de gráficos no mínimo/limpo e `<VideoCardDescription>` da primeira GPU via WMI. | **Idêntico**: `CitizenFiveM.GerarXmlPcPotato/GerarXmlPcClean` reproduzem o template literal do original (só mudam os 4 campos de vídeo e a GPU); `CriarPcPotato/CriarPcClean` gravam em `%APPDATA%\CitizenFX` com o mesmo nome. Botões GTA V na tela Jogos. |

## Arquivos e pontos de entrada

- `src/Sevenzin.Diagnostics/NvidiaPerfisOriginais.cs` — tabelas literais dos 7 `.nip` originais.
- `src/Sevenzin.Diagnostics/NvidiaDrs.cs` — suporte a valor binário no `NVDRS_SETTING_V1` (`PreencherStructBinario`),
  remoção de todos os 66 IDs ao restaurar, sem adaptação por notebook (os `.nip` são fixos).
- `src/Sevenzin.Diagnostics/GpuDriverTweaks.cs` — `PerfisGraficos` sem tweaks extras inventados; `GerarNipXml`
  idêntico ao `.nip` do original (Dword/Binary, sem SettingID extra de Ray Tracing).
- `src/Sevenzin.Diagnostics/MsiIrqFerramentas.cs` — MSI_util_v3 + intPolicy nativos, backup/restauração
  (`%LOCALAPPDATA%\Sevenzin\interrupcao-backup.json`).
- `src/Sevenzin.Diagnostics/PacotesHonest.cs` — download com User-Agent "Other", extração segura zip-slip e limpeza.
- `src/Sevenzin.Diagnostics/CruOverclock.cs` — fluxo CRU_overclock (extração na Área de Trabalho, sem execução).
- `src/Sevenzin.Diagnostics/CitizenFiveM.cs` — pacotes Citizen, backup/restauração e XMLs PC Potato/Clean.
- `src/Sevenzin.Wpf/Views/WindowsView.xaml.cs` — cartão "MSI e IRQ" com as ferramentas nativas.
- `src/Sevenzin.Wpf/Views/GpuView.xaml.cs` — cartão "CRU Overclock" e mensagens dos perfis usando o `.nip` real.
- `src/Sevenzin.Wpf/Views/JogosView.xaml.cs` — cartão "FiveM e GTA V — extras do Honest".
- `tests/Sevenzin.Tests/PacotesHonestParidadeTests.cs` e `NvidiaModoImagemTests.cs` — testes de paridade (412/412).

## Divergências intencionais e segurança

1. **Nenhum executável externo é baixado/executado**: em vez de rodar `nvidiaProfileInspector.exe`,
   `MSI_util_v3.exe` e `intPolicy_x64.exe` (o original até os abre/executa ocultos), o SevenzinTwks grava
   diretamente os mesmos valores (NvAPI DRS / Registro do Windows). Os ZIPs de CRU e Citizen são baixados das
   mesmas URLs, mas apenas extraídos — nunca executados.
2. **Reversibilidade**: perfis NVIDIA restauram os 66 IDs; MSI/IRQ salva os 5 valores originais por dispositivo
   em JSON; Citizen guarda backup da pasta `citizen`; CRU apenas extrai e pede confirmação para substituir.
3. **Diferenças pequenas**: o original apaga `citizen` sem backup, abre o Explorer após criar PC Potato/Clean e
   encerra processos "Everything" antes de aplicar o perfil NVIDIA; o SevenzinTwks não apaga o usuário sem
   backup, não abre janelas sozinho e não encerra processos de terceiros.
4. **Rede**: CRU e Citizen são baixados em runtime (como no original); perfis NVIDIA/MSI/IRQ funcionam sem rede.
   O código da NVIDIA continua funcionando sem `nvapi64.dll` (só exporta o `.nip` e avisa).
5. **Reinício**: MSI/IRQ e política de interrupção só valem após reiniciar o dispositivo ou o PC (o intPolicy
   original podia reiniciar o dispositivo na hora via SetupAPI; aqui não é feito automaticamente).

## Validação

- `dotnet build`: 0 erros, 2 avisos pré-existentes (`xUnit1031` em `NvidiaRedeTests`).
- `dotnet test`: **412/412** aprovados (400 anteriores + 12 novos de paridade/pacotes).
- Nenhuma alteração foi aplicada no Windows durante o desenvolvimento; os testes usam pastas temporárias e
  nunca tocam `HKLM` real.
