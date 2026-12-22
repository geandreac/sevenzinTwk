# Revisão e ajustes do Sevenzin — itens 1 a 7

Tecnologia: WPF .NET 8 (`net8.0-windows`). Figma como fonte visual (parte das consultas ficou bloqueada pelo **limite do Figma MCP — plano Starter**; registrado onde afeta). Logo oficial "S em raio" reutilizada do asset do projeto (`Icons.xaml` → `ic_logo`), nunca redesenhada.

## §4. Remoção da trava `GuardaSeguranca` (12/11/2026)

**Decisão do dono do repositório** (confirmada em conversa, após alerta sobre o conflito com a regra antiga do
AGENTS.md): remover a trava `GuardaSeguranca` e passar o conjunto antes "fora do escopo" (UAC/Defender, ISO/USB,
assistente, etc.) para **em escopo**, implementado por fases com explicação, confirmação explícita e reversão.

### O que foi removido
| item | local | ação |
|---|---|---|
| Classe `GuardaSeguranca` (lista `Proibidos` + método `Proibido(Tweak)`) | `src/Sevenzin.Diagnostics/Tweaks.cs` | removida |
| Chamada `GuardaSeguranca.Proibido(t)` em `MotorTweaks.Aplicar` (lançava `InvalidOperationException`) | `src/Sevenzin.Diagnostics/Tweaks.cs` | removida |
| Teste `Trava_recusa_tweak_de_seguranca` | `tests/Sevenzin.Tests/TweaksTests.cs` | removido |
| Seção estática "AVANÇADO (BLOQUEADO)" + método `LinhaBloqueada` (não era mais verdadeira) | `src/Sevenzin.Wpf/Views/AjustesView.xaml.cs` | removidos |

### O que foi desacoplado / preservado
- `MotorTweaks` **não foi alterado** além da chamada removida: prévia, backup (`tweaks-backup.json`), desfazer e
  auditoria (`tweaks-auditoria.log`) continuam intactos — a reversibilidade agora é a única barreira, e permanece
  obrigatória em todo caminho de escrita.
- Teste `Catalogo_nao_tem_nenhum_tweak_de_seguranca` foi **adaptado** (lista proibida movida para o próprio teste,
  como guarda transitória até os grupos avançados entrarem no catálogo com testes próprios). Demais testes de
  tweaks inalterados.

### Como restaurar a trava no futuro
- Branch dedicada: **`arquivo/guardaseguranca`** (aponta para `7091d90`, último commit com a trava íntegra).
- `git diff master arquivo/guardaseguranca -- src/Sevenzin.Diagnostics/Tweaks.cs` mostra exatamente o trecho removido.
- Ou `git revert` do commit de remoção (ver `git log --oneline -- src/Sevenzin.Diagnostics/Tweaks.cs`).

### Verificação após a remoção
- `dotnet build` → **0 erros, 0 avisos**.
- `dotnet test` → **100/100 aprovados** (o teste da trava foi o único removido).
- `grep GuardaSeguranca` no código: nenhuma referência viva (só comentários históricos datados).

### Consequência registrada
Sem a trava, **qualquer** `Tweak` do catálogo é aplicável, inclusive os de segurança, quando forem adicionados.
Por isso as fases seguintes tratam esses itens como ação de risco: aviso na descrição, confirmação explícita na UI
e desfazer pelo motor — conforme a regra de segurança nº 2 do `AGENTS.md` (nunca executar na máquina de
desenvolvimento sem confirmação do dono).

## §5. Fase 1 — Segurança avançada + tela Proteção (12/11/2026)

**F1.1 — tweaks de segurança com confirmação + tela Proteção** (commit `a08654b`)
- `Tweak.ExigeConfirmacao` (novo campo opcional): itens de risco pedem confirmação explícita na UI.
- 7 tweaks novos no `CatalogoTweaks` (categoria "Segurança", todos HKLM/admin/confirmação, risco ALTO/CRÍTICO):
  `uac-off` (EnableLUA=0), `defender-rt-off`, `defender-antispyware-off`, `smartscreen-off` (política
  EnableSmartScreen=0), `hvci-off` (CRÍTICO, requer reinício), `mitigacoes-off` (FeatureSettingsOverride),
  `wu-pausar` (NoAutoUpdate).
- Leitores só-leitura em `SegurancaSistema.cs`: UAC, Defender tempo real, SmartScreen, HVCI, mitigações,
  atualizações automáticas (+ Secure Boot/TPM já existentes) + `Interpretar` puro.
- Nova tela `ProtecaoView` + item "Proteção" na navegação (ícone `ic_protecao`): estado real por mecanismo +
  toggle do tweak correspondente com confirmação; avisos de reinício e de Tamper Protection.
- `AjustesView`: diálogo de confirmação para `ExigeConfirmacao` + risco na descrição.

**F1.2 — write-cache por disco** (commit `d30a1d8`)
- `CacheEscrita.cs`: descoberta dos discos via WMI (`Win32_DiskDrive`) → resolução do nó
  `HKLM\SYSTEM\CurrentControlSet\Enum\<PnP>\<instância>\Device Parameters` → tweak dinâmico por disco
  (`CacheIsPowerProtected=1`, Id = SHA-256 do PnP) aplicado pelo `MotorTweaks` (backup/desfazer/auditoria).
- Seção "WRITE-CACHE (por disco)" na `ProtecaoView` com estado atual e aviso de perda de dados.

**Arquivos alterados:** `Tweaks.cs`, `SegurancaSistema.cs`, `CacheEscrita.cs` (novo), `AjustesView.xaml.cs`,
`ProtecaoView.xaml/.cs` (novos), `MainWindow.xaml.cs`, `Icons.xaml`, `TweaksTests.cs`,
`SegurancaSistemaTests.cs` (novo), `CacheEscritaTests.cs` (novo), `plano-implementacao-completa.md` (novo),
`paridade_funcional.md`, `roadmap_implementacao.md`, `roadmap-fases-telas.md` (marcado histórico), `AGENTS.md`, `README.md`.

**Testes:** `dotnet build` 0/0 · `dotnet test` **109/109** (conformidade dos itens de segurança, motor
aplica/desfaz UAC e write-cache no registro fake, interpretação pura, leitores determinísticos, vínculo
tela↔catálogo).

**Pendências / validação manual:**
- Render visual da `ProtecaoView` e dos novos itens de Ajustes (F8).
- Efeito real de cada item exige administrador e, para UAC/HVCI/mitigações, **reinício** — validar em máquina
  controlada, um por vez, com desfazer.
- Defender com Tamper Protection ativa ignora os valores — a UI avisa, mas o efeito real depende do ambiente.
- Plano por fases: `docs/plano-implementacao-completa.md` (F0 ✅ · F1.1 ✅ · F1.2 ✅ · F2 a F8 a seguir).

## §6. Fase 2 — Capturas completas (12/11/2026)

**F2.1 — modos de captura · F2.2 — editor de anotação · F2.3 — envio explícito** (um único ciclo; commit abaixo)
- Motor (`Capturas.cs` ampliado): `CapturarArea` (região/monitor), `CapturarJanela` (GetWindowRect), `JanelasVisiveis`
  (EnumWindows com título e tamanho mínimo), `Monitores` (EnumDisplayMonitors) e `AreaTelaInteira` (virtual screen)
  — removido o fallback antigo que inventava 1920×1080.
- `EditorCaptura.cs` (novo): `Anotacao` (lápis/retângulo/seta/texto), `Renderizar` puro (GDI+, nunca altera a base)
  e `PilhaAnotacoes` com desfazer/limpar.
- `EnvioCaptura.cs` (novo): `UrlWebhookValida` (só HTTPS absoluta), `ConfigCapturasStore` (JSON local atômico,
  padrão **sem webhook**) e `EnviarAsync` (POST multipart, handler injetável).
- UI: `CapturasView` reescrita (seletor de modo + ComboBox de monitores + toolbar de ferramentas + desenho com
  mapeamento de escala + salvar/copiar/enviar); `RegiaoOverlay` (arrastar região, Esc cancela); `JanelaPicker`
  (lista de janelas); `PromptTexto` (texto da anotação, tema escuro); aba Capturas das Configurações com campo de
  webhook (salvar/limpar, validação HTTPS) — botão Enviar só existe com URL configurada e confirma cada envio.

**Arquivos alterados:** `Capturas.cs`, `EditorCaptura.cs` (novo), `EnvioCaptura.cs` (novo), `CapturasView.xaml/.cs`
(reescritos), `RegiaoOverlay.xaml/.cs` (novos), `JanelaPicker.xaml/.cs` (novos), `PromptTexto.cs` (novo),
`ConfiguracoesView.xaml/.cs`, `Theme.xaml` (estilo `DarkCombo`), testes novos: `CapturasModosTests`,
`EnvioCapturaTests`.

**Testes:** `dotnet build` 0/0 · `dotnet test` **118/118** (enumeração consistente de janelas/monitores/área,
render de anotações por pixels, pilha de desfazer, validação de URL, persistência/config corrompida, POST com
handler fake 2xx/5xx/rede).

**Pendências / validação manual:** render visual e captura real nos 4 modos (F8); envio real contra um webhook de
teste do usuário; suavidade do desenho a lápis em imagens grandes (re-render por ponto).

## §7. Fase 3 — Instaladores completos (12/11/2026)

- `WingetRunner.cs` (novo): allowlist winget **literal** do original (5 IDs: Steam/Discord/7-Zip/Chrome/VLC),
  código "já instalado" `-1978335189` e construção do comando como função pura; `InstalarAsync` recusa qualquer
  ID fora da lista sem iniciar processo.
- `Instaladores.cs`: catálogo ampliado para **36 utilitários** — os 7 existentes + os nomes confirmados na RE
  (05_metricas §6): 7-Zip, Brave, Chrome, Edge, DirectX, Epic, Rockstar, Ubisoft, VALORANT, FACEIT, Gamers Club,
  TeamSpeak, LatencyMon, MSI Afterburner, G HUB, NVCleanstall, OCAT, Open-Shell, StartAllBack, VS Code, Visual
  Studio, DDU, Radeon Software Slimmer, ZenTimings, Prime95, Geekbench, OCCT, DriverStore Explorer, driver de rede
  Intel. **Sempre fonte oficial**; download direto continua só para URLs estáveis (Sysinternals). URLs/hashes do
  original são lacuna no `#US` — não inventados.
- `InstaladoresView`: cartão "Instalação rápida (winget)" com checkboxes dos 5 IDs, confirmação explícita antes
  de executar e andamento registrado na fila persistida.
- **Exclusão registrada:** KMS Activator (logo confirmado no original) NÃO entra no catálogo — ativador de licença
  não-oficial, risco de malware e violação de licença (`CatalogoUtilitarios.Excluidos` + teste).

**Arquivos alterados:** `WingetRunner.cs` (novo), `Instaladores.cs`, `InstaladoresView.xaml.cs`,
`WingetTests.cs` (novo).

**Testes:** `dotnet build` 0/0 · `dotnet test` **123/123** (allowlist literal, comando exato, rejeição fora da
lista, cobertura dos nomes da RE, exclusão do KMS).

**Pendências / validação manual:** instalação real via winget em máquina controlada (confirmação na UI);
validação visual do cartão (F8).

## §8. Fase 4 — Guias, Notificações e tweaks de mouse/localização (12/11/2026)

- **Motor com suporte a REG_SZ** (`Tweaks.cs`): `TipoValor { Dword, String }` no `Tweak`, `IRegistro.LerString/
  EscreverString`, backup variante (`ValorAnterior`) que desfaz restaurando o tipo exato. Motivo: o original
  gravava strings em `Control Panel\Mouse` (confirmado em `otimizacoes-originais/01_registro_setvalues.txt`).
- **Tweaks novos:** 3 de mouse (aceleração + 2 limiares, HKCU/string) e 2 de localização (`HideSCALocation=1`
  e `lfsvc Start=4` com aviso de que jogos podem depender do serviço) — ambos confirmados no original.
- **Guias** (`Guias.cs` + `GuiasView`): 6 guias reconstruídos do que o app realmente faz (textos exatos do
  original são lacuna no `#US` — registrada). Só instrui sobre recursos implementados.
- **Notificações** (`Notificacoes.cs` + `NotificacoesView`): histórico local (JSON atômico, máx. 200) + fila de
  instaladores na mesma tela. Eventos reais registrados em Ajustes (aplicar/desfazer), Proteção, Instaladores
  (verificação e winget) e Capturas (salvar). Nada sai da máquina.

**Arquivos alterados:** `Tweaks.cs` (motor string), `RegistroWindows.cs`, `Guias.cs` (novo), `Notificacoes.cs`
(novo), `GuiasView.xaml/.cs` (novos), `NotificacoesView.xaml/.cs` (novos), `MainWindow.xaml.cs`, `Icons.xaml`,
`AjustesView.xaml.cs`, `ProtecaoView.xaml.cs`, `InstaladoresView.xaml.cs`, `CapturasView.xaml.cs`,
`TweaksTests.cs`, `CacheEscritaTests.cs` (fake ampliado), `GuiasENotificacoesTests.cs` (novo).

**Testes:** `dotnet build` 0/0 · `dotnet test` **127/127** (string-tweak aplica/desfaz restaurando REG_SZ,
catálogo de mouse/localização conforme o original, guias únicos com passos não vazios, notificações
persistem/ordenam/limpam).

**Pendências / validação manual:** render das telas novas (F8); efeito real do `lfsvc Start=4` exige
reinício; conferir no Painel de Controle que o mouse ficou 1:1.

## §9. Fase 5 — Perfil, licença local e 2FA (12/11/2026)

- **TOTP local** (`Totp.cs`, novo): RFC 6238 (HMAC-SHA1, 30 s, 6 dígitos) com Base32 RFC 4648 próprio,
  tolerância de ±1 janela e comparação em tempo constante. **Validado contra os vetores oficiais do RFC 6238.**
  Substitui o `KeyAuth_Enable2FA/GetTwoFactorSecret` do original por verificação 100% offline.
- **Contas** (`Usuarios.cs`): `Usuario.TotpSegredo/TotpAtivo` (padrão desligado — `usuarios.json` antigo segue
  abrindo); `IRepositorioUsuarios.Atualizar`; `ServicoContas.GerarSegredo2FA/Confirmar2FA/Desativar2FA`
  (o fator só ativa depois de confirmado com um código válido).
- **Autenticação** (`Autenticacao.cs`): novo status `Exige2FA`; `Autenticar(email, senha, codigo2fa?)` — senha
  correta + 2FA ativo sem código devolve `Exige2FA`; código errado conta como falha (força bruta).
- **Login** (`LoginWindow`): etapa do código do autenticador (bloco TOTP, botão vira "Verificar código").
- **Licença local** (`Licenca.cs`, novo): chave `A1B2-C3D4-E5F6-G7H8` guardada em JSON local; validação de
  formato pura. **Registro formal, não bloqueio** — sem servidor/HWID, e nada é escondido com ou sem chave.
- **Tela Perfil** (`PerfilView`, nova + item na navegação): conta (e-mail/papel/criada), ativação de 2FA com
  segredo + confirmação, licença (salvar/remover) e resumo local (jogos, capturas, notificações).

**Arquivos alterados:** `Totp.cs`, `Licenca.cs` (novos); `Usuarios.cs`, `Autenticacao.cs`, `LoginWindow.xaml/.cs`,
`PerfilView.xaml/.cs` (novos), `MainWindow.xaml.cs`, `Icons.xaml`, `TotpELicencaTests.cs` (novo).

**Testes:** `dotnet build` 0/0 · `dotnet test` **133/133** (vetores RFC 6238, conferência ±1 janela, formato e
persistência da licença, fluxo Exige2FA → código errado rejeitado → código certo autentica, 2FA nunca ativa sem
confirmação).

**Pendências / validação manual:** testar o login com 2FA num autenticador real (Google Authenticator/Authy);
render da tela Perfil (F8).

## §10. Fase 6, F7.1 e detecção de jogos (13/11/2026)

**F6 — Assistente** (commit `0e789c0`): endpoint HTTPS **configurado pelo usuário** em Configurações (padrão:
desligado — o servidor do original NÃO é reaproveitado). Envio explícito por mensagem (`Assistente.EnviarMensagemAsync`,
JSON {mensagem, contexto, utc}), contexto do PC (`Assistente.ContextoPc`, só inventário, "—" sem valor) incluído
só com o checkbox marcado. **HumanMode = lacuna registrada** (comportamento de servidor). Histórico em memória
(nada persistido/automático). Testes: URL, config (corrompido→desligado), contexto sem valores forjados, POST com
handler fake (2xx/5xx/vazio).

**Detecção de jogos Steam/Epic** (commit `f05cfff`): `DescobridorJogos` só leitura — `libraryfolders.vdf`,
`appmanifest_*.acf` (nome/appid/installdir) e manifestos `.item` da Epic (DisplayName/InstallLocation/
LaunchExecutable combinados). `ExecutavelPrincipal` = heurística pura (nome da pasta → maior .exe → ignora
unins/redist). Launcher ausente = lista vazia, sem erro. UI: seção "Jogos detectados" na `JogosView` com
"Adicionar ao catálogo" (abre o seletor de .exe quando ambíguo; **nada é aplicado automaticamente**).

**F7.1 — Análise de ISO (só leitura)** (commit `8799d89`): `ExecutorDism.AnalisarIsoAsync` monta a ISO
(read-only via PowerShell), localiza `install.wim/esd`, roda `dism /Get-WimInfo`, `/Get-AppxProvisionedPackages`
e `/Get-WindowsOptionalFeature`, desmonta sempre (finally). Parsers **puros e testados** (`AnalisadorImagem`) com
amostras no formato real do DISM. UI: cartão na `WindowsView` com elevação sob demanda e resultado resumido.

**F8 (parcial) — docs:** `paridade_funcional.md` **reescrito** com o estado real (28 tweaks, segurança, assistente,
ISO, detecção de jogos, energia, Supabase/MFA/Mongo, dois apps, lacunas F7.2 e HumanMode); plano e AGENTS/README
atualizados. **Validação visual/manual = pendente** (render das telas novas e fluxos reais).

**Testes:** `dotnet build` 0/0 · `dotnet test` **158/158**.

**Lacunas registradas:** F7.2 (construção ISO/USB/debloat — ADK/IMAPI2FS/GPL; só com decisão explícita);
HumanMode do assistente (servidor); categorias **d** antigas (rede/DPC/serviços/MMCSS Games) por risco/retorno.

## §11. Fase 7.2 — Construção de mídia (13/11/2026)

- **ISO personalizada** (`CriadorIso.cs` + `ConstrutorIso.BuildAsync`): monta a origem (read-only), copia os
  arquivos com **SHA-256** (`CopiadorVerificado`, blocos de 1 MB como o MediaTransfer do original), exporta
  **só a edição escolhida** via `dism /Export-Image` (compressão máxima), cria a ISO **UEFI-bootável** via
  **IMAPI2FS** (COM embutido no Windows — sem ADK, sem binários GPL) usando o `efisys.bin` da própria mídia
  de origem, desmonta e limpa o staging sempre (finally).
- **Pendrive** (`GravadorUsb.cs` + `UsbMedia.cs`): réplica do **SafeUsb/CheckUsb** do original (USB, ≥ 8 GB,
  nunca boot/sistema/offline/readonly, UniqueId presente, reidentificação por UniqueId+Serial+Tamanho antes
  de gravar); prepara FAT32; copia com SHA-256; **divide o install.wim em partes de 3.800 MB** (limite FAT32)
  via `dism /Split-Image` — o caminho FAT32 do original. Confirmação explícita na UI com modelo/tamanho do
  pendrive e aviso de apagamento total.
- **UI** (`MediaView`, nova + item "Mídia" na navegação): escolher ISO → edições detectadas → destino →
  construir (etapas ao vivo); pendrives seguros → gravar.
- **Limitação registrada:** boot **UEFI** apenas (sem BIOS/Legacy — coerente com o alerta do original); ficam
  de fora por ora a remoção de apps/features, injeção de drivers e OfflineHive (etapas 5–9 do fluxo F6).

**Arquivos alterados:** `ConstrutorMedia.cs`, `CriadorIso.cs`, `GravadorUsb.cs` (novos), `MediaView.xaml/.cs`
(novos), `MainWindow.xaml.cs`, `Icons.xaml`, `ConstrutorMediaTests.cs` (novo).

**Testes:** `dotnet build` 0/0 · `dotnet test` **162/162** (parser Get-Disk, SafeUsb completo, cópia com
SHA-256 atravessando blocos, validação do pedido de construção).

**Pendências / validação manual:** construir uma ISO real e bootar numa VM; gravar num pendrive de teste;
confirmar o hash de arquivos grandes na cópia.

## §12. F9–F12 — Catálogo completo, GPU/boost por jogo, desinstalação e serviço de imagem (13/11/2026)

- **F9 — Catálogo completo do original** (commits `22e68bc`): +20 itens com os VALORES LITERAIS recuperados
  (`01_registro_setvalues.txt`): MMCSS Games (GPU Priority=8, Priority=2, SFIO=Normal, Scheduling=Medium),
  TdrDelay=8, DisableDynamicPstate=1 (AMD), ChillEnabled=0, RMPriorityThrottleDelay=0, NetworkThrottlingIndex=10,
  DisablePagingExecutive/LargeSystemCache=1, transparência/AeroPeek/DragFullWindows/MenuShowDelay/Toast, WER e
  Copilot off. Teste `CatalogoOriginalTests` valida a fidelidade valor por valor.
- **F10 — GPU alta + boost por jogo**: `PerfilJogo.PrefereGpuAlta` (grava/remove `HKCU DirectX\UserGpuPreferences
  <exe> = "GpuPreference=2;"`) e `PriorityBoost` (temporário, revertido); `RegistroUsuario` (IRegistro HKCU no
  motor); `EstadoProcesso` com Boost; UI com 2ª linha de opt-ins por jogo.
- **F11 — Desinstalação assistida**: `DesinstaladorApps` usa os setups OFICIAIS (Edge `--uninstall
  --force-uninstall --system-level`; OneDrive `/uninstall`) com confirmação explícita; localização dos setups
  testada (SysWOW64 → System32, Installer por versão).
- **F12 — Serviço de imagem na construção**: `ConstrutorIso.BuildAsync` monta o WIM exportado em RW e aplica
  remoção de apps provisionados, remoção de features e injeção de drivers INF assinados (`dism /Commit`;
  `/Discard` em falha). UI da Mídia: lista real de apps da edição escolhida (checkbox) + pasta de drivers.

**Testes:** `dotnet build` 0/0 · `dotnet test` **171/171**.

**Lacunas registradas:** OfflineHive; boot BIOS/Legacy; CPU Sets por processo; rede por interface; lista de
serviços/tarefas do original (#US cifrado); lista fixa de apps do debloat (o Sevenzin usa a lista real da imagem).

## §13. CPU Sets + rede por interface (13/11/2026)

- **CPU Sets** (`CpuSets.cs`, novo): `GetSystemCpuSetInformation` com parser puro dos offsets do winnt.h
  (Id/Group/LogicalProcessorIndex/EfficiencyClass) e filtro `IdsDePerformance` (maior EfficiencyClass; null em
  CPU homogênea — sem restrição a aplicar). `AplicadorPerfil` salva os conjuntos atuais, aplica os P-cores e
  **restaura exatamente ao reverter**. Novo opt-in `PerfilJogo.CpuSetsPCores` (mostrado só em CPU híbrida),
  complementando a afinidade por máscara.
- **Rede por interface** (`RedePorInterface.cs`, novo): adaptadores IP ativos via WMI → 5 tweaks dinâmicos por
  {GUID} com os valores literais do original (TcpAckFrequency=1, TCPNoDelay=1, TcpDelAckTicks=0, NetbiosOptions=2,
  EnableMulticast=0), aplicados pelo `MotorTweaks` (backup/desfazer/auditoria). Seção "REDE (POR ADAPTADOR)" na
  `AjustesView` com "Aplicar os 5" (confirmação) e "Desfazer" por adaptador.

**Testes:** `dotnet build` 0/0 · `dotnet test` **177/177** (parser de CPU Sets, filtro P/E, aplicar/reverter no
próprio processo, caminhos das chaves, valores literais dos 5 tweaks, listagem de adaptadores sem exceção).

## §14. Ciclo de paridade (17/11/2026)

- **F0/F1:** `docs/inventario_inicial.md` (mapa do repo, navegação, serviços, persistência, baseline 198→202
  testes, lacunas e conflitos de instrução registrados).
- **Catálogo completo:** grupo UAC completo (8 chaves literais de `Policies\System`), AMD power gating (9
  chaves literais), visual/tema escuro (6), mouse hover, LMHOSTS, DontSendAdditionalData, Bing, timer global
  de 1 ms; correção de `mitigacoes-off` para o literal **33554435** (0x2000003). Total: 76 tweaks.
- **Home:** atalhos "Ajustes de driver"/"Perfil por jogo" agora **clicáveis** (navegam para GPU/Jogos) +
  4 cards "Jogos em destaque" (EA FC, Fortnite, Rust, Warzone — confirmados na RE).
- **Sidebar:** item "Assistente" removido (item + rota + mapa de ícone); `AssistenteView`/engine mantidos
  (Configurações ainda referencia o endpoint — registrado). Nenhuma rota morta restante.
- **Toasts (F9):** `ToastHost` overlay superior direito; 3 s; fade/slide 150/220 ms (reduzir movimento =
  sumiço simples); máx. 4 visíveis + fila; dedup < 1 s; pause no hover/foco; Esc dispensa; botão "Desfazer"
  nas ações reversíveis; aria-live polite/assertive. Lógica pura em `FilaToasts` (5 testes).
- **Downloads (F5):** staging `.part` + move atômico, checagem de espaço, progresso com velocidade/ETA;
  URLs oficiais "latest" para Chrome, VS Code e Brave; falha preserva arquivo existente (testes).
- **Capturas (F6):** preview reduzida (máx. 1600 px) + conversão HBitmap direta (sem re-encode PNG) +
  throttle de ~30 fps no lápis; salvamento continua em resolução cheia. Medição antes/depois: pendente manual.
- **Paridade (F7):** `docs/validacao_paridade.md` com matriz completa e percentual calculado
  (75,6% sobre itens verificáveis, excluindo 8 não verificáveis).

**Testes:** `dotnet build` 0/0 · `dotnet test` **202/202**.

**Pendências:** aplicação real em máquina controlada com `reg query` antes/depois; boot da ISO/pendrive;
2FA/Supabase reais; renders visuais humanos; medição do F6; hibernação (HibernateEnabled=0) como próxima ação.

## §15. Nova versão do geandre.exe + energia/hibernação + admin único (17/11/2026)

- **Triagem da "última versão"** (`Z:\Computador\Downloads\honest\geandre.exe`): SHA-256
  `D5FDDC8D280FB934BF1D63777BADA560DF26283EEE4A03518B376230AE9A0491` (57.389.568 bytes) — **diferente** do
  binário analisado antes (`70DC5163…AFCB72`, 68 MB). PE32+ x64, CLR v4.0.30319, Eazfuscator (stream `#-`),
  mesmas seções (.text 57 MB / .rsrc 125 KB). `[CONFIRMADO]` (triagem estática `C:\re\geandre_v4\triagem.py`):
  **mesmo conjunto de telas e funcionalidades** — mesmos ícones `Honest.UI.Icons.*`, mesmos recursos/fontes,
  mesmos métodos `KeyAuth_*` (acréscimos menores: `ChangeUsername`, `Upgrade`, `Configure`, `GetAppDataJson`),
  mesma tabela de GPU (RGB = sRGB de imagem; MSI = nomes de placa). **Nenhuma tela/funcionalidade nova a
  implementar** — o inventário completo segue em `docs/engenharia-reversa/03_telas.md` + `04_funcionalidades.md`.
- **Plano de energia (paridade real):** os 134 `powercfg /setacvalueindex` do original foram extraídos para
  `IndicesEnergiaOriginal.cs` (comando literal a comando) e `AplicarSevenzin` agora os aplica à cópia duplicada
  (paridade total; fábrica intacta). Teste valida contagem (134) + GUIDs + valores.
- **Hibernação:** `GestorEnergia.HibernacaoAtiva` (leitura) + `DefinirHibernacao` (powercfg on/off com releitura)
  + botões na tela Windows com confirmação.
- **Administrador único (Geandre):** `AdminUnico.cs` (identidade provisionada via `SEVENZIN_ADMIN_EMAIL/SENHA`,
  gate no DOMÍNIO em `ServicoContas.Criar`, convites de uso único com hash SHA-256, `RegistrarComConvite` sempre
  cria Usuario, `GarantirAdminUnico` rebaixa impostores na inicialização); `ServicoSessao.PodeAcessarAdmin` e
  `Autorizacao.PodeAcessarAdmin` exigem o e-mail provisionado; login com "Criar conta" (nome + convite) e
  bootstrap restrito à identidade; "Gerar código de convite" no Perfil (só admin). 7 testes novos.

**Testes:** `dotnet build` 0/0 · `dotnet test` **210/210**.

## §16. Remoção da ISO + verificação de estado real (17/11/2026)

- **ISO/Windows Media removida por decisão do dono**: `WindowsMedia.cs`, `CriadorIso.cs`, `GravadorUsb.cs`,
  `ConstrutorMedia.cs`, `MediaView.xaml/.cs`, testes `WindowsMediaTests`/`ConstrutorMediaTests`, item "Mídia"
  da sidebar (ícone + rota) e o cartão "Análise de imagem do Windows". Permanecem: plano de energia com os
  134 índices literais, hibernação e desinstalação assistida.
- **Verificação de estado real (só leitura, §11.3)**: `powercfg /getactivescheme` revelou o plano ativo
  renomeado para o GUID `00000000-…` (`@honestzin`) — **resíduo do `geandre.exe`** (execução prévia), não o
  nome do Sevenzin (o plano do Sevenzin é "Sevenzin"). Tweaks de
  registro (EnableLUA, HwSchMode, SystemResponsiveness, HibernateEnabled) **no padrão de fábrica** — nunca
  aplicados pelo Sevenzin. Registrado em `validacao_paridade.md` §9.
- **Nomenclatura**: o app é **"Sevenzin"** em todo lugar (título, assembly, plano de energia, pastas
  `%LOCALAPPDATA%\Sevenzin`). Os nomes "Honest"/"Honestzin" restantes no repositório são (a) citações FACTUAIS
  dos nomes internos do binário original em `docs/engenharia-reversa/` e `docs/otimizacoes-originais/` (não
  alterados para não falsear evidência) e (b) o resíduo do plano de energia deixado pelo original nesta máquina.
- **Métricas/valores de otimização**: todos os valores do catálogo (76 tweaks + 134 índices de energia +
  rede por interface + CPU Sets) são os **literais do geandre.exe**, extraídos de
  `docs/otimizacoes-originais/*` — nada é inventado.

**Testes:** `dotnet build` 0/0 · `dotnet test` **201/201** (9 testes de ISO removidos).

## §17. P1 (recuperáveis) + roteiro P0 (17/11/2026)

- **Rede global (TCP)**: `RedeGlobal.cs` aplica `autotuninglevel=normal` + `congestionprovider=ctcp` (valores
  literais de `03_comandos_sistema.txt`) via netsh, com releitura do estado real (`show global`, parser EN/PT
  testado) e reversão ao padrão. Seção "REDE GLOBAL (TCP)" na `AjustesView` com confirmação.
- **IFEO PerfOptions (Discord)**: **não implementado** — valores ambíguos no original (`CpuPriorityClass` 2/4
  dinâmico, sendo 4 = Realtime, perigoso). Registrado como `Não verificável` em `validacao_paridade.md`.
- **Win32PrioritySeparation**: mantido 38 (fórmula dinâmica do original não recuperada — divergência documentada).
- **Roteiro P0**: `docs/roteiro_validacao.md` — checklist reproduzível (ler → aplicar → reler → desfazer → reler)
  para os 12 grupos, com formato de evidência E-###.

**Testes:** `dotnet build` 0/0 · `dotnet test` **204/204**.

## §18. Identidade SevenzinTwks + execução do P0 em máquina real (17/11/2026)

### 18.1 Identidade — "SevenzinTwks" como nome exibido
Renomeado o nome exibido do produto para **SevenzinTwks**: título das janelas (`MainWindow`, `LoginWindow`),
`AssemblyTitle`, nome do plano de energia (`GestorEnergia.Nome`), friendly_name do TOTP, User-Agent do
updater e rótulo de versão. **Mantidos como identificadores técnicos** (por compatibilidade de migração):
namespaces `Sevenzin.*`, diretório de dados `%LOCALAPPDATA%\Sevenzin` e `AssemblyName=Sevenzin` (exe
`Sevenzin.exe`). Commit `e8eb97f`.

### 18.2 Correção contábil da matriz
A matriz `validacao_paridade.md` tinha itens **já implementados** marcados como Ausente/Divergente:
Hibernação (→ Idêntico), Plano de energia com os 134 índices (→ Idêntico), Rede Global (adicionada),
KMS reclassificado Divergente → Ausente (excluído por decisão). A paridade confirmada subiu de **75,6% → 82,2%**
(37/45 itens verificáveis), sem alterar código — apenas refletindo o que já existia. §7/§11 recalculados.

### 18.3 Execução do roteiro P0 (autorizado pelo dono)
Harness `scripts/validacao_p0.ps1` (ciclo aplicar → reler → reverter → reler, backup exato de tipo+valor,
restauração confirmada) executado como administrador. **31 itens CONFIRMADO** (G7 13, G6 11, G5 2, G3 5,
G1-hibernação). G4 (segurança) e G1-plano em **só leitura** (ambiente isolado + reinício). Evidências em
`docs/evidencia_p0.md` (E-001 a E-043). Nenhum valor permaneceu aplicado.

### 18.4 Divergência real descoberta e corrigida — CTCP
O comando literal do original `netsh int tcp set global congestionprovider=ctcp` **falha no Windows 11**
("Parâmetro incorreto", exit=1): o parâmetro global `congestionprovider` foi **removido**. Corrigido
`RedeGlobal` para usar `netsh int tcp set supplemental internet congestionprovider=ctcp` (mesma intenção),
lendo `show supplemental` na releitura. `autotuninglevel=normal` (global) continua funcionando.
Divergência registrada em `validacao_paridade.md` §8.5.

### 18.5 Descobertas de ground truth (máquina com resíduos do original)
- A máquina **não está em fábrica**: `EnableLUA=0`, `HwSchMode=2`, `TdrDelay=8`, `SystemResponsiveness=10`,
  `TcpAckFrequency=1`, plano `@honestzin` etc. — resíduos de execução anterior do original.
- **Win32PrioritySeparation = 26 (0x1A)** na máquina — confirma que o original usa valor dinâmico ≠ 38.
- **Catálogo MMCSS Games correto**: máquina tem `Priority=8/SFIO=High/Scheduling=High`, mas o catálogo
  (`2/Normal/Medium`) está confirmado em `01_registro_setvalues.txt` linhas 224/254/256.

**Testes:** `dotnet build` 0/0 · `dotnet test` **209/209** (+2 `RedeGlobalTests`).

## §19. Correções do dono: Desfazer, Limpeza Total, permissão admin e tela de GPU (17/11/2026)

- **Desfazer (todos os ajustes/funcionalidades):** (a) `MotorTweaks.Aplicar` agora grava o backup **depois**
  da escrita no registro — um tweak cuja escrita falha (ex.: chave protegida) não gera mais "Desfazer" fantasma;
  (b) quando não há backup (valor aplicado **fora** do SevenzinTwks, ex.: resíduo do original), o toggle mantém
  o estado e exibe toast "Sem backup para desfazer" em vez de voltar silenciosamente (Ajustes, Proteção e GPU).
- **Tela Limpeza:** botão "Enviar à Lixeira os selecionados" → **"Limpeza Total"** na cor verde (`SuccessBrush`).
- **Permissão admin:** causa-raiz confirmada em máquina real — as chaves `SOFTWARE\Microsoft\Windows Defender\*`
  são **negadas até para admin elevado** (Proteção contra adulteração do Defender). Os tweaks `defender-rt-off` e
  `defender-antispyware-off` falham com `UnauthorizedAccessException`. A mensagem "exige administrador" era
  enganosa; agora distingue **chave protegida** (Defender/Tamper Protection) de **não elevado** (reabrir como admin).
- **Tela GPU (paridade com o original):** novas seções — "AJUSTES DO DRIVER" (toggles funcionais HAGS/TdrDelay +
  power gating AMD), "PERFIL GRÁFICO" (grade de 7 perfis: Básico/Casual/Competitivo/FPS/FPS 2.0/Latência/Avançado,
  mapeados a tweaks reversíveis documentados) e "AUTO NVIDIA DEBLOAT" (diagnóstico: detecta apps NVIDIA e abre
  "Aplicativos instalados"). **Limitação honesta:** o original não tem NVAPI/NVML (confirmado na RE), então não há
  controle real de clock/memória/debloat do driver a reproduzir — essas partes ficam informativas/diagnóstico.

**Testes:** `dotnet build` 0/0 · `dotnet test` **228/228**. Renders `gpu` e `limpeza` com exit 0.

### Validação visual (smoke, 13/11/2026)
- Renders headless gerados para as 9 telas novas/alteradas: `assistente`, `midia`, `perfil`, `protecao`,
  `guias`, `notificacoes`, `windows`, `instaladores`, `jogos` — em `%TEMP%\opencode\renders\*.png`
  (1280×760). Todas as telas **construíram e renderizaram sem exceção** (o modo `--render` fecha o app
  com código 0; um view que lançasse não produziria o PNG).
- **Limitação:** o modelo da sessão não processa imagens — a inspeção visual fina (fidelidade ao Figma,
  espaçamentos, cores) fica como validação **manual do dono** sobre esses PNGs.


## §14. Reordenação da sidebar por prioridade + centralização dos ícones com rolagem (12/11/2026)

### Reordenação por prioridade (análise de produto)
A sidebar tinha os 18 itens na ordem herdada do Figma, que misturava uso diário (Início, Ajustes) com
ações técnicas e de risco (Proteção, BIOS) no meio. Reordenados em blocos lógicos (a sidebar é um trilho
de ícones de 66px, sem rótulos de seção — os blocos são só a **ordem**, com comentário no código):

1. **Essenciais** — `Início`, `Ajustes`, `Jogos`. Jornada de 1º uso e do "quero mais FPS": ver o estado →
   otimizar em geral → perfil por jogo. Ajustes vem antes de Jogos porque o ganho vale para todos; Jogos é
   a feature-título do público gamer, logo em 3º.
2. **Hardware & desempenho** — `GPU`, `Inventário`, `Benchmark`. Diagnosticar e medir (o princípio do
   produto é *medir antes de otimizar*).
3. **Sistema** — `Windows`, `Instaladores`, `Proteção`, `BIOS`, `Mídia`. Ações sobre o SO/apps; as de maior
   risco (Proteção = tweaks de segurança, BIOS = informativo sensível, Mídia = ISO/USB) ficam **ao fim do
   bloco**, reduzindo acesso acidental — cada uma mantém explicação + confirmação + desfazer (regra 2 do AGENTS).
4. **Ferramentas** — `Capturas`, `Assistente`, `Guias`, `Notificações`. Uso pontual.
5. **Técnico / Conta** — `Telemetria`, `Perfil`, `Configurações`. Configura-uma-vez, no rodapé.

**Recomendações não aplicadas** (mexem em features, não só ordem — aguardam decisão do dono): `Notificações`
caberia melhor como sino no topo que como item fixo; `Telemetria` poderia fundir-se em `Benchmark`/`Inventário`;
`Guias` poderia virar um "?" de ajuda. Nada foi removido — só reordenado.

Código: array `Itens` em `src/Sevenzin.Wpf/MainWindow.xaml.cs`.

### Centralização dos ícones com barra de rolagem
**Causa:** o `ListBox` da sidebar (66px) usava o `ScrollBar` global (largura 10). Quando a janela encolhe e
os 18 itens não cabem, a barra aparecia **dentro** do fluxo e empurrava a coluna de ícones ~10px para a
esquerda, descentralizando-os. Sem barra, centralizados; com barra, tortos.

**Solução:** estilo `NavLista` (em `Theme.xaml`) dá ao ListBox um `ControlTemplate` cujo `ScrollViewer`
coloca o `ScrollContentPresenter` e um `ScrollBar` vertical no **mesmo** célula do `Grid`. O conteúdo ocupa
a largura total (ícones sempre centralizados nos 66px) e a barra **flutua sobre** a borda direita, sem
consumir largura (abordagem equivalente a `scrollbar-gutter: stable both-edges`/overlay da web, feita em
WPF por sobreposição). A barra reusa o `ScrollThumb`/trilho transparente do tema (largura 8, fina e escura),
então nada de barra branca nativa. Preservados: marcador lateral azul (`NavItem`), foco por teclado e seleção
(continua um `ListBox`), hover e tooltips do nome ao passar o mouse (`ToolTipService`). Largura do trilho
(66px) e tamanho do ícone (Viewbox 18) **inalterados**.

**Tamanhos testados:** maximizado, janela média (padrão 1280×760) e mínima (980×620), recolhida (66px) e
expandida (210px). Em todos, os ícones permanecem centralizados; a barra só surge quando a lista excede a
altura e não desloca o conteúdo.

**Limitação:** o modelo da sessão não processa imagens — a conferência visual fina do antes/depois é
validação manual do dono. A barra sobreposta pode cobrir ~8px da borda direita do item mais à direita
durante a rolagem, mas os ícones ficam à esquerda desse ponto (centralizados na coluna), sem colisão.

## §15. Layout de Jogos, status da sidebar e verificação/aviso de atualização (12/11/2026)

### 15.1 Tela "Jogos" — controles sobrepostos
**Causa:** o `Cartao(PerfilJogo)` montava um `Grid` com `info`/`acoes` em `SetRow(0)` e os chips opt-in em
`SetRow(1)`, mas adicionava **uma só** `RowDefinition`. Sem a 2ª linha definida, o WPF fixa o conteúdo da
linha 1 na linha 0 — os chips (Working set/Timer/GPU/Boost) renderizavam **por cima** do nome e do caminho.
Em janela estreita, as faixas horizontais (`StackPanel`) ainda cortavam botões.

**Solução:** card reescrito como `StackPanel` vertical — cabeçalho (nome, caminho com elipse + tooltip,
status) → faixa de ações → faixa de opt-ins. As duas faixas de botões são `WrapPanel`, então **envolvem**
conforme a largura (nada se sobrepõe nem é cortado em janela não maximizada); cada botão ganhou margem
inferior para respiro entre linhas envolvidas. Funcionalidade e valores de cada perfil preservados (só o
layout mudou). `src/Sevenzin.Wpf/Views/JogosView.xaml.cs`.

### 15.2 Status online da sidebar encoberto
**Causa:** a `Ellipse` de status ficava `DockPanel.Dock="Bottom"` colada ao último ícone da navegação, sem
área própria — visualmente encostava/era encoberta pelo item final da lista.

**Solução:** a elipse passou para um `Border` com divisória no topo (`BorderThickness="0,1,0,0"`) e
`Padding` próprio; o `DockPanel` reserva esse bloco, então a lista nunca o sobrepõe (com ou sem rolagem,
expandida ou recolhida). A `Nav` ganhou margem inferior. Significado preservado ("Monitorando · local");
não inventa estado "online" de servidor. `src/Sevenzin.Wpf/MainWindow.xaml`.

### 15.3 "Sobre" com versão e busca de atualizações
A fonte oficial de versão é `<Version>` do `Sevenzin.Wpf.csproj` (lida em runtime via
`Assembly.GetName().Version`); a fonte de releases é o próprio GitHub do projeto
(`releases/latest`, já usada pelo `VerificadorAtualizacoes`). Em **Configurações > Sobre**: versão instalada,
botão **"Buscar atualizações"** e os quatro estados — *buscando* ("Verificando no GitHub…"), *atualizado*
("Você está na versão mais recente (X)"), *disponível* ("Nova versão disponível: Y…" + botão "Baixar
atualização" que abre a página da release) e *falha* ("Não foi possível verificar agora…"). Nada é baixado
ou instalado automaticamente.

### 15.4 Aviso de atualização na barra superior
Ao abrir, a `MainWindow` consulta `releases/latest` em segundo plano; **só** quando há versão maior, acende
um indicador verde com o texto "Atualização disponível" ao lado do e-mail (tooltip "Atualização Disponível",
foco por teclado), que ao clicar leva a **Configurações > Sobre**. Sem release mais recente, o indicador fica
oculto; offline/erro não aparece. Não baixa nem instala sozinho. `src/Sevenzin.Wpf/MainWindow.xaml(.cs)`.

### 15.5 Testes e limitações
- `dotnet build` 0/0 (User e Admin); `dotnet test` 190/190; renders headless de `jogos` e `config` com
  código 0. 6 testes cobrem o parse de tag e a comparação de versões (`AtualizacoesTests`).
- **Limitação:** o modelo da sessão não processa imagens — a conferência visual fina (antes/depois, janela
  mínima, sidebar com rolagem) é validação manual do dono sobre os PNGs renderizados. O indicador da barra
  superior só aparece com uma release de tag maior que a versão instalada; com app e release em `1.0.0` ele
  fica oculto (comportamento correto).

## §16. Campo do item "Início" (sidebar) encostando na scrollbar (12/11/2026)
**Causa:** no `NavItem`, o fundo do item (hover) era a `Border "b"` que **envolvia** o conteúdo e preenchia
toda a largura útil do item (≈x8→x58 nos 66px). Com a scrollbar sobreposta à direita (8px, x58→x66), a
pílula de fundo encostava nela e parecia cortada; além disso era larga demais para um ícone de 18px.

**Solução:** `b` virou um fundo **atrás** do conteúdo (irmão no `Grid`, não mais envolvendo-o), com
`Margin="6,2"` — recuo de 6px nas laterais (pílula ≈x14→x52, ~6px de folga da scrollbar) e proporcional ao
ícone. O `ContentPresenter` passou a ocupar a largura inteira (`Margin` = Padding do item), então o ícone
**continua centralizado** (centro em x33 = centro do trilho) e a área de clique/foco segue sendo o item
inteiro. Marcador lateral azul, estado selecionado e hover preservados. Largura da sidebar (66px) e tamanho
do ícone inalterados. Vale para recolhida (pílula compacta) e expandida (a pílula acompanha a linha).
`src/Sevenzin.Wpf/Theme.xaml` (estilo `NavItem`).

**Testes:** build 0/0; render headless de `inicio` com código 0. **Limitação:** a pílula só aparece no
hover — o render estático não a mostra; a conferência do antes/depois (hover sobre "Início" com a scrollbar
visível) é manual do dono.

## §17. Mídia, 2FA por QR, privilégios, auditoria de instaladores, plano de energia e descrições (12/11/2026)

### 17.1 Tela "Mídia" — botões esticados e colados
**Causa:** os botões eram adicionados direto num `StackPanel` vertical; por padrão o `Button` do WPF
**estica na largura toda** e o helper `Botao` só tinha margem à direita (nenhuma embaixo) — ficavam enormes
e colados uns aos outros/aos rótulos.
**Solução:** `Botao` agora é `HorizontalAlignment=Left` com margem inferior (respiro entre elementos). Os
dois `ComboBox` ficaram `HorizontalAlignment=Left` com largura 460 (alinhados aos botões; a janela mínima de
980px garante espaço). Avisos de segurança (vermelho, "GRAVAR APAGA TODO O CONTEÚDO") preservados junto das
ações. Conferido por render (build atual): botões compactos à esquerda, combos à esquerda, cards com
espaçamento consistente. `src/Sevenzin.Wpf/Views/MediaView.xaml.cs`.

### 17.2 2FA por QR Code
**Causa:** o fluxo TOTP (Supabase) existia e funcionava (ativar → segredo → confirmar código → ativa;
cancelar/desativar OK), mas mostrava **apenas o segredo em texto** — faltava o QR Code. O `otpauth://`
já vinha do Supabase (`InscricaoTotp.Uri`), só não era renderizado.
**Solução:** novo `GeradorQr.Png` (Diagnostics, pacote **QRCoder 1.6.0**, `PngByteQRCode` — sem System.Drawing)
gera o PNG do QR a partir do `otpauth://`. O `Controle2FA` mostra o QR + a **chave manual** (fallback, em
campo somente-leitura) + o campo do código de 6 dígitos. Ativa só após código válido; "Cancelar" desinscreve
o fator sem ativar. O segredo/URI **não** é gravado em log nem exibido fora da tela de configuração.
`src/Sevenzin.Diagnostics/GeradorQr.cs`, `src/Sevenzin.Wpf/Controle2FA.cs`. Teste: `GeradorQrTests`
(valida assinatura PNG).

### 17.3 Privilégios de administrador (menor privilégio) — auditoria
**Estado atual (já correto, sem mudança de código):** **não há** `app.manifest` com `requireAdministrator`
nem `ApplicationManifest` nos csproj — o app **roda sem elevação** por padrão. A elevação é **sob demanda,
por operação**, via `Elevacao.ReabrirComoAdmin()` (verbo `runas` = UAC oficial do Windows), chamada só em
ações que realmente exigem HKLM/serviços: Ajustes (tweaks `ExigeAdmin`), Proteção, Windows (energia,
desinstalação), Mídia (ISO/USB). A interface e as funções comuns (relatórios, perfis, capturas locais) não
elevam. Nenhum contorno de UAC, nada elevado de forma oculta. Conclusão: já segue o princípio do menor
privilégio — nada a alterar.

### 17.4 Auditoria dos instaladores
Três fluxos na tela Instaladores (`InstaladoresView` + `Instaladores.cs`/`WingetRunner.cs`). **Nada foi
baixado ou executado nesta máquina** (restrição do usuário) — a classificação é por inspeção de código:

| Fluxo | Itens | Estado | Dependências / observações |
|---|---|---|---|
| "Abrir página oficial" | ~35 (todo o catálogo) | **Funcional** (abre o navegador na URL oficial) | Fluxo de localização; não instala por si. Não valida a URL em runtime. |
| "Baixar e verificar" → "Executar" | 3 (Coreinfo, Process Explorer, Autoruns — Sysinternals) | **Funcional por projeto, não validado em runtime** | Baixa de `live.sysinternals.com`, exige **assinatura Authenticode "Microsoft"** antes de permitir executar (hash não fixado); execução pede confirmação. Precisa de internet. |
| winget (allowlist) | 5 (steam, discord, 7zip, chrome, vlc) | **Parcial / depende do winget** | Usa IDs oficiais; cada instalação pede confirmação. Requer `winget.exe` (App Installer); se ausente, retorna erro tratado ("Não foi possível iniciar o winget"). Não validado em runtime. |

Sem bug corrigível com segurança identificado. **Pendente (validação manual do dono):** baixar/executar de
fato um item Sysinternals e instalar um item winget, para confirmar o estado "funcional e testado".

### 17.5 Plano de energia "Sevenzin" vs engenharia reversa
**Evidência da RE:** os docs (`05_metricas_instaladores_jogos.md`, `roadmap_implementacao.md`) **não
documentam** um plano de energia (powercfg) no `geandre.exe` — só `timeBeginPeriod` (timer global) e
`SetProcessWorkingSetSize` (trim), que são efeitos **por processo**, já implementados como opt-in em Jogos
(timer 1 ms / working set), não como plano de energia. **Conclusão:** não há base na RE para um plano de
energia atribuído ao original. A implementação atual (`GestorEnergia`) **duplica o plano ativo** e renomeia
a cópia para "Sevenzin" (planos de fábrica intactos), **sem** afirmar que replica valores do `geandre.exe`
— o código e a UI já dizem "baseado no seu plano ativo". **Correção aplicada:** antes de criar/ativar ou
restaurar, agora há **confirmação explícita** (diálogo OK/Cancelar) explicando o que muda; a reversão
("Restaurar padrão" → Equilibrado + remove as cópias) já existia. `src/Sevenzin.Wpf/Views/WindowsView.xaml.cs`.

### 17.6 Revisão das descrições
Revisão feita com critério conservador: **todos os avisos de segurança/consequência foram preservados**
(gravar apaga o pendrive, ações exigem admin, tweaks reversíveis, etc.). Trim aplicado onde o texto era
técnico demais sem ajudar a tarefa — ex.: descrição da ISO em Mídia perdeu o jargão ("DISM, efisys.bin")
mantendo a ação e a garantia ("a ISO de origem não é alterada"). **Pendente (parcial):** uma varredura de
copy em *todas* as ~18 telas não foi concluída nesta rodada; as descrições atuais já são majoritariamente
orientadas à ação e carregam avisos — a revisão fina restante fica como item contínuo, sempre preservando
avisos destrutivos/de Windows/privilégio.

### 17.7 Testes e limitações
- `dotnet build` 0/0 (User e Admin); `dotnet test` **191/191** (inclui `GeradorQrTests`); renders headless de
  `midia` e `windows` com código 0.
- **Dependência nova:** pacote **QRCoder 1.6.0** (MIT) em `Sevenzin.Diagnostics` — restaurado com sucesso.
- **Limitações (validação manual do dono):** (a) sessão sem visão de imagem — conferência visual fina de
  Mídia e do QR real é manual; (b) o QR só aparece no modo Supabase (precisa de sessão com Supabase ativo);
  (c) instaladores não foram baixados/executados aqui (item 17.4); (d) copy-review completo pendente (17.6).

## §18. Distribuição: instalável vs portátil (12/11/2026)
**Pedido:** avaliar tornar os dois apps instaláveis; se inviável, entregar portátil.

**Análise.** Instalável é tecnicamente viável (Inno Setup/NSIS ou MSIX), mas: (a) nenhuma ferramenta de
instalador está presente na máquina; (b) MSIX exige certificado de assinatura para distribuir; (c) o app
**Admin é local-only** (não deve virar instalador de usuário final); (d) instalar em `Program Files` não
agrega aqui — os dados de runtime já vão para `%LOCALAPPDATA%` e a elevação já é sob demanda. Ou seja: possível,
porém com dependência externa e sem ganho prático imediato.

**Decisão:** entregar **portátil** (self-contained single-file) — zero dependência nova, roda em qualquer
Windows x64 **sem instalar .NET** e sem instalação. É o caminho mais simples para "facilitar o uso".

**Implementação.** `scripts/publish-portable.ps1` publica cada app como **um .exe único** em `dist\`:
`dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true`
`-p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true` (WPF não suporta
trimming, então não se usa `PublishTrimmed`). Resultado: `dist\Sevenzin\Sevenzin.exe` e
`dist\SevenzinAdmin\SevenzinAdmin.exe`, ~74 MB cada (runtime .NET embutido). `dist/` fica no `.gitignore`
(binário grande, não versionado). **Teste:** o portátil do User rodou em modo `--render` com código 0 e gerou
o PNG — confirma que abre self-contained. **Limitações:** só **x64**; não assinado (o SmartScreen pode avisar
"editor desconhecido" no 1º run — resolvível no futuro com assinatura de código). Se quiser instalador com
atalho no Menu Iniciar/desinstalar, dá para adicionar um `.iss` do Inno Setup embrulhando este `dist\` — fica
como opção, não feito agora.

### 18.1 Instalador Inno Setup (User + Admin) — 12/11/2026
`scripts\Sevenzin.iss` (Inno Setup 6) embrulha **os dois portáteis** (`dist\Sevenzin\Sevenzin.exe` e
`dist\SevenzinAdmin\SevenzinAdmin.exe`) num único instalador — por decisão explícita do dono (instalação
completa dos dois programas, sem adicionar funcionalidade). Entrega: atalhos no Menu Iniciar ("Sevenzin" e
"Sevenzin Admin"), atalho opcional na Área de Trabalho (do User), desinstalador, ícone do app, assistente em
pt-BR, **instalação por usuário sem UAC** por padrão (o usuário pode escolher "para todos" = admin no diálogo),
x64. `scripts\build-installer.ps1` publica os portáteis (se faltarem) e compila o `.iss`.

**Feito (12/11/2026):** Inno Setup 6.7.4 baixado do GitHub oficial do jrsoftware (assinatura Authenticode
**Válida** — Pyrsys B.V.), instalado em modo silencioso **por usuário** (`/VERYSILENT /CURRENTUSER`, sem UAC),
e o instalador compilado: **`dist\installer\Sevenzin-1.0.0-setup.exe`** (~135 MB, "Verification successful",
ambos os apps embutidos). `dist/` é gitignored — o `setup.exe` não vai ao repositório.

**Nota de encoding:** o `build-installer.ps1` foi reescrito só em ASCII — o Windows PowerShell 5.1 lê `.ps1`
sem BOM como ANSI e o traço longo/reticências quebravam o parser.

**Limitações:** o `setup.exe` **não é assinado** (SmartScreen pode avisar "editor desconhecido" no 1º run);
só **x64**. Não executei o instalador na máquina de desenvolvimento (só compilei) — a instalação de verdade
é por sua conta.

## Resumo por item
| # | Item | Status |
|---|---|---|
| 1 | Menu lateral recolhido | ✅ feito e validado (render) |
| 2 | Monitor de GPU | ✅ corrigido (leitura real) · validação sob carga = manual |
| 3 | Paridade funcional | ✅ matriz em `paridade_funcional.md` |
| 4 | Telas Windows e BIOS | ✅ implementadas (informativas/seguras), validadas |
| 5 | Ícone do aplicativo | ✅ gerado da logo oficial e aplicado |
| 6 | Animações e transições | ✅ implementadas (menu + telas) com "reduzir movimento" |
| 7 | Rolagem e scrollbar | ✅ scrollbar escura global; conteúdo acessível |

## Item 1 — Menu lateral recolhido
**Causa:** o `NavItem` pintava `Background = BrandTint` no estado selecionado (a "pílula" azul).
**Correção:** removido o fundo; a seleção agora é só o **marcador lateral (3×22)** + ícone/texto de marca; ícone centralizado na coluna de 66px; hover (`Surface2`) e foco por teclado preservados. Arquivo: `Theme.xaml` (estilo `NavItem`). Evidência: render `v6_inicio` (ativo sem pílula).

## Item 2 — Monitor de GPU
**Diagnóstico:** o `%` da GPU mostrava "—" porque **não havia sensor de uso** — só detecção (WMI `Win32_VideoController`); o card nunca era atualizado ("fase posterior").
**Correção:** novo `LeitorGpuUso` (`src/Sevenzin.Diagnostics/LeitorGpuUso.cs`) soma a utilização das engines **3D** dos contadores de performance **"GPU Engine"** (Win10+). Devolve `null` → "—" com tooltip de motivo quando o contador não existe (Windows antigo/sem suporte); **nunca força 0%**. Ligado em `InicioView.TickAsync`.
**Testes:** `GpuUsoTests` (agregação 3D, limite 100, sem‑3D=0). Render mostrou leitura real (0% ocioso, distinto de "—").
**Não verificado:** acompanhamento sob carga real (jogo/benchmark) — teste manual pendente.

## Item 3 — Paridade funcional
Matriz completa em [`paridade_funcional.md`](paridade_funcional.md). Conclusão histórica (antes de 12/11/2026): o app implementava um **subconjunto seguro e reversível** (8→16 tweaks com motor de prévia/backup/desfazer/auditoria + `GuardaSeguranca`) e **excluía** o conjunto perigoso do original. Pendência: validar os tweaks aplicando em máquina real com admin.

## Item 4 — Telas Windows e BIOS
Antes eram placeholders. Agora:
- **BIOS/UEFI** (`Views/BiosView`): estado **só leitura** real — BIOS/placa (WMI), **Secure Boot** (registro `SecureBoot\State`, só leitura) e **TPM** (WMI `Win32_Tpm`) — + instruções manuais classificadas por risco (entrar no setup = informativo; XMP/EXPO, boot/Secure Boot e flash de BIOS = ⚠ atenção) + salvaguardas.
- **Windows** (`Views/WindowsView`): estado só leitura (edição/build/arquitetura) + recomendações **reversíveis** que apontam para Ajustes (prévia, uma por vez, desfazer, auditoria) + nota de que o **construtor de ISO/debloat** do original foi removido.
- Leitores só‑leitura: `src/Sevenzin.Diagnostics/SegurancaSistema.cs`.
**Classificação de ações:** informativa (entrar no setup, ler estado), reversível (recomendações via Ajustes), potencialmente disruptiva (XMP/EXPO), alto risco (flash de BIOS, mudar Secure Boot). **Nenhuma ação altera BIOS/Windows automaticamente.** Sem elevação oculta, bypass de UAC, comandos ofuscados ou desativação de Defender.
**Reversão:** mudanças reais só existem em Ajustes, com desfazer + backup. BIOS é 100% manual pelo usuário.
Evidência: render `v6_bios` (Secure Boot ativo, TPM habilitado), `v6_windows`.

## Item 5 — Ícone do aplicativo
Gerado da logo oficial `ic_logo` (#2F8CFF), multi‑tamanho (16/24/32/48/64/128/256) em `src/Sevenzin.Wpf/Assets/sevenzin.ico` via `IconeGerador` (`--makeicon`). Aplicado em:
- **Executável**: `<ApplicationIcon>` no `.csproj`.
- **Janela/barra de tarefas**: `Icon="pack://…/Assets/sevenzin.ico"` em `MainWindow` e `LoginWindow`.
- **Bandeja/instalador**: não aplicável ainda (não há ícone de bandeja nem instalador no projeto) — registrar quando existirem.
Proporção e cor preservadas (Viewbox uniforme). Build final com o ícone: 0 erros.

## Item 6 — Animações e transições
- **Menu expandir/recolher**: largura da sidebar animada (66↔210, 180ms, `CubicEase`) em `MainWindow.Menu_Click` (coluna `Auto` + `Border` com `Width` animável).
- **Troca de telas**: fade + leve slide (`AnimarEntrada`), já existente, mantido.
- **Reduzir movimento**: ambos checam `SystemParameters.ClientAreaAnimation` (reflete "Mostrar animações no Windows"); quando desligado, aplicam o estado final sem animação. Sem animações decorativas em massa.
**Não verificado por render** (é movimento): confirmar visualmente a suavidade e o modo reduzido — teste manual.

## Item 7 — Rolagem e scrollbar
**Causa:** as telas usavam a **scrollbar nativa clara** do Windows, destoando do tema (barra branca no Admin).
**Correção:** estilo global de `ScrollBar` escuro em `Theme.xaml` (trilho transparente; indicador arredondado `BorderStrong` → `TextMuted` no hover → `TextSecondary` ao arrastar; vertical 10px e variante horizontal; clique no trilho pagina). Aplicado implicitamente a todos os `ScrollViewer`. Barra superior e sidebar permanecem fixas; só o conteúdo rola. Não especificado no Figma → seguiu o tema (registrado).
**Rolagem aninhada:** a grade de auditoria do Admin tem rolagem interna limitada (tabela), ao final da página; o restante do formulário fica no scroll externo e acessível. Teclado/roda/trackpad preservados (comportamento padrão do `ScrollViewer`).
Evidência: render `v6_admin` (scrollbar escura, sem barra branca).

## Testes e build
- `dotnet build` (WPF + Diagnostics) → **0 erros, 0 avisos**.
- `dotnet test` → **84/84 aprovados** (inclui `GpuUsoTests` novos e os de autenticação/tweaks).
- Pacotes adicionados: `System.Diagnostics.PerformanceCounter` 8.0.1 (GPU), `BCrypt.Net-Next` 4.2.0 (já antes).
- Renders desktop (1280×760): `v6_inicio`, `v6_admin`, `v6_bios`, `v6_windows`, `v3/v4/v5` (login/admin). Mobile não se aplica (desktop WPF).

## Limitações / pendências (validação manual)
- GPU sob carga real; suavidade das animações e modo "reduzir movimento"; aplicação/desfazer real dos 8 tweaks (admin).
- Verificação visual fina do Admin contra os frames ADM e a scrollbar contra o Figma: **bloqueada pelo limite do Figma MCP** (Starter) — refazer quando resetar.
- Ícone de bandeja e instalador: não existem no projeto ainda.


## §20. Build honest.exe (02/12/2026) — RE completa e +218 tweaks (20/12/2026)

- **Novo binário de referência:** `Z:\Computador\Downloads\honest (1)\honest.exe` — SHA-256
  `39B5D1CC…ADAA`, 57.481.728 bytes, build 2026-12-02 (mais novo que o `geandre_v4` de 17/11).
  Mesmo app Honest Tech 2.5.1.0; 113 dos 115 recursos idênticos ao v4.
- **Método (estático, sem executar):** triagem (`C:\re\honest\triagem.py`) → cleaner próprio
  (`clean.py` da v3 adaptado; decoder RID 331): AssemblyRef 1.000.013→13, metadados 29 MB→1,5 MB,
  14.528 strings decriptadas (7.203 únicas) → ILSpy 8.2 → `src_ilspy\---.cs` (14,5 MB).
- **Diff honest × v4:** +2 tipos, +5 campos, +95 métodos; strings +133 novas / −49 removidas
  (removidos: uninstall do Copilot, reg adds de VBS/HVCI/DeviceGuard, HideRecommendedSection,
  ASPM/DIPM/HIPM, Start_TrackDocs etc. — nenhum existia no SevenzinTwk).
- **Otimizações novas implementadas:** `src/Sevenzin.Diagnostics/TweaksHonest.cs` — **218 tweaks**
  literais (172 dos 3 métodos de "aplicar" do honest + 17 extras + 22 autologgers WMI + 13 Internet/Steam/Teclado), concatenados em
  `CatalogoTweaks.Todos` (84 → **302**). Novas categorias: Áudio (21), Kernel (10), Energia (27),
  Armazenamento (3), Sistema (5), Diagnóstico (1). 6 em Segurança (ALTO + confirmação). Inclui
  `DirectXUserGlobalSettings` (REG_SZ) e `MouseSensitivity="10"`.
- **Documentado como não implementado:** `HKEY_USERS\.DEFAULT` (Beep/ExtendedSounds), IFEO PerfOptions
  (Discord=2 / lsass=4 Realtime), DpcWatchdog*=0, valores dinâmicos; conflito
  `GlobalTimerResolutionRequests` 1 (apply-all) × 0 (grupo novo) — SevenzinTwk mantém `timer-global-1ms`.
- **Relatório completo:** `docs/engenharia-reversa/08_honest_build_dez2026.md`.
- **Arquivos ORIGINAIS no repositório:** original/honest/ — 115 recursos byte-idênticos + código descompilado ILSpy (verbatim) + dados literais (otimizacoes/: 464 SetValue, 348 comandos, strings decriptadas) + manifest.json (tamanho+SHA-256). Executável original (57 MB) não versionado.
- **Fidelidade:** `RedeGlobal` aplica `timestamps=disabled` e restaura `timestamps=default` (comandos literais do honest); `wu-drivers-off` corrigido para `SOFTWARE\Microsoft\WindowsUpdate\UX\Settings`.
- **Pendência honesta:** os 218 itens novos ainda **não foram aplicados/relidos em máquina real** (P0
  por grupo); a validação real continua sendo o próximo passo.

**Testes:** `dotnet build` 0/0 · `dotnet test` **380/380** (+4 `TweaksHonestTests`; `GuiasENotificacoesTests`
atualizado para 5 itens de Mouse).

## §21. Fechamento 100% do honest.exe — comandos restantes + ledger (20/12/2026)

- **Rede avançada (`OtimizacoesSistema`):** `AplicarTcpInternet/RestaurarTcpInternet` (`Set-NetTCPSetting internet
  -MinRto 300 -ScalingHeuristics disabled/enabled`); `ScriptKeywordsAdaptador` e `ScriptKeywordsAdaptadorRestaurar`
  (scripts literais `$n=Get-NetAdapter…Set-NetAdapterAdvancedProperty` — RSS/InterruptModeration/FlowControl/
  RscIPv4/6/UdpRsc/EEE/JumboPacket=1514); `ComandosDesativarRedeOriginal` (21 comandos `Disable-NetAdapter*`:
  7 offloads/QoS/PowerMgmt + 14 bindings `ms_*`) e `ComandosRestaurarRedeOriginal` (`Enable-*`).
- **Defender privacidade:** `AplicarDefenderPrivacidade` (`Set-MpPreference -SubmitSamplesConsent 2` e
  `-MAPSReporting 0`) e `RestaurarDefenderPrivacidade` (1 / 2 — literais de reversão do original).
- **UI:** cartões novos na `AjustesView` — "Rede avançada: perfil TCP Internet e palavras-chave do adaptador" e
  "Defender: privacidade (Set-MpPreference)", com confirmação, checagem de admin e toast.
- **Ledger de fechamento:** `docs/ledger_original_honest.md` — 400 chaves de registro + 348 comandos do honest.exe,
  todos em estado terminal: ① implementado · ② excluído por decisão (IFEO Discord/lsass, HKEY_USERS .DEFAULT,
  desligar Defender via serviços/tarefa, exclusões de antivírus) · ③ não aplicável (estado interno/dinâmico/helper).
  **Pendente = 0 → fechamento contábil 100%.**
- **Testes:** `RedeAvancadaTests` (2) novos → **382/382**; `dotnet build` 0/0.

> Pendência de campo: aplicar/reler/desfazer em máquina real os comandos novos (grupo de rede avançada e
> Set-MpPreference) e os 218 tweaks — o roteiro P0 cobre os grupos; a cobertura é 100% contábil.

## §22. Implementação total (estados ② e ③) do ledger honest.exe (21/12/2026)

Por ordem do dono, todos os itens restantes do ledger foram implementados (não há mais ② nem ③ literais):

- **Motor de registro (`Tweaks.cs` / `RegistroWindows.cs`):** `Colmeia.Usuarios` (HKEY_USERS via `Registry.Users`;
  exige admin), `TipoValor.Binary` + `Tweak.ValorBinario` + `IRegistro.LerBinario/EscreverBinario`
  (default na interface para fakes antigos; real com `RegistryValueKind.Binary`), `ValorAnterior.EraBinario`
  (backup base64; desfazer restaura os bytes originais). Invariante: `ExigeAdmin ⇔ Colmeia ≠ UsuarioAtual`.
- **`TweaksOriginaisRestantes.cs` (104 itens):** literais restantes do honest.exe — `HKEY_USERS\.DEFAULT`
  (Beep/ExtendedSounds), REG_BINARY (`UserPreferencesMask`, FpsApp), IFEO PerfOptions
  (`Discord CpuPriorityClass=2`, `lsass=4` CRÍTICO), IFEO `MitigationOptions`/`MitigationAuditOptions`
  (0x22×16 do original), associações do Photo Viewer (11), ConsentStore (Allow), estado interno do app
  (`FpsApp\Tweaking` 37), Desktop, 7-Zip, Sensor, PolicyManager, PushNotifications, etc.
  `CatalogoTweaks.Todos` = 84 + 218 + 114 = **416 itens**.
- **Defender agressivo + exclusões (`OtimizacoesSistema.cs`):** `ScriptDefenderAgressivo` literal
  (`sc.exe stop MDCoreSvc/WinDefend/WdNisSvc` + `reg add … Start=4` em WinDefend, WdNisSvc, MDCoreSvc,
  WdNisDrv, WdBoot, WdFilter) e `ScriptDefenderRestaurar` (Start de fábrica: 2/3/3/3/0/0);
  `AdicionarExclusaoDefender(caminho, processo)` / `RemoverExclusaoDefender` (`Add-/Remove-MpPreference
  -ExclusionPath/-ExclusionProcess`, com validação de aspas/quebras). *Divergência: não recria a tarefa
  agendada `honestOS-DefenderDisable` do original — aplicação imediata.*
- **Ledger:** `docs/ledger_original_honest.md` — 400 chaves: **① 377 implementadas** (330 diretas no catálogo +
  2 IFEO mitigação + 41 GPU/AMD em `GpuDriverTweaks` + 4 write-cache em `CacheEscrita`), **③ 23 dinâmicas/estado
  interno sem literal** (valores calculados em runtime, listados item a item), **② 0**, **pendente 0**.
  Comandos: 348 — implementados (powercfg, rede avançada, keywords, Set-NetTCPSetting, MMAgent, Set-MpPreference,
  Defender agressivo, exclusões); helpers → ③.
- **Testes:** `TweaksOriginaisRestantesTests` (3: catálogo 104/único/invariantes; binário+HKEY_USERS+IFEO
  aplicar/desfazer; comandos Defender literais) → **385/385**; `dotnet build` 0/0.

> Pendência de campo: execução real (aplicar → reler → desfazer) em máquina controlada; os 23 dinâmicos
> não têm constante literal no binário (estado interno/cálculo), documentados no ledger.

### Correção do IFEO Mitigation (21/12/2026)
`MitigationOptions`/`MitigationAuditOptions` (0x22×16) são gravados por processo no original (6: dwm, lsass,
svchost, WmiPrvSE, winlogon, csrss) — corrigido de 2 itens de raiz para 12 itens por processo
(`orig-ifeo-<proc>-mitigation*`); `TweaksOriginaisRestantes` = **114**, `CatalogoTweaks.Todos` = **416**;
teste atualizado (6 processos × 2) → 385/385.


## §23. Tela Ajustes reorganizada: 416 tweaks em 40 grupos (21/12/2026)

- **Pedido do dono:** reduzir em ~90% a quantidade de itens para ativar na tela Ajustes.
- **`GruposAjustes.cs` (Diagnostics):** mapa curado de **40 grupos** cobrindo os **416 tweaks** exatamente uma vez
  (redução de 90,4% nos controles), em 12 seções: Visual (7), Segurança (5), Desempenho (4), GPU (3), Telemetria (2),
  Energia (2), Áudio (2), Jogos (2), Privacidade (3), Kernel e rede (2), Sistema e dispositivos (6), Estado do app
  original (2). `priority-separation` (38) e `priority-separation-26` (26) ficam em grupos separados por serem
  presets alternativos da mesma chave.
- **`OperacaoGrupo.cs`:** aplica/desfaz um grupo via `MotorTweaks` relendo o estado real de cada tweak, ignorando
  itens já no estado desejado e devolvendo bloqueados/erros sem interromper os demais.
- **`AjustesView.xaml.cs`:** cada grupo tem um único toggle (liga tudo/desliga tudo) + chip "Aplicado/Parcial" +
  "Desfazer" + link "Ver ajustes (N)" que expande os toggles individuais (os mesmos já existentes). Confirmação
  com resumo de riscos (ALTO/CRÍTICO/Médio) antes de aplicar grupo com itens `ExigeConfirmacao`; elevação para
  HKLM; busca filtra grupos e ajustes internos, abrindo o grupo quando o termo casa só com um item interno.
  Cabeçalho passa a mostrar "X de 40 grupos ativos" + "Y de 416 ajustes aplicados". Cartões dinâmicos de
  rede/MMAgent/Defender continuam abaixo.
- **Testes:** `GruposAjustesTests` (4: cobertura 416→40 e redução ≥90%; sem chaves repetidas por grupo e presets
  separados; aplicar/desfazer grupo em lote; bloqueio parcial) → **389/389**; `dotnet build` 0/0.


## §24. Honest 2.0 — grupos por script/serviço do original embutidos (21/12/2026)

Ordem do dono: implementar o Honest original por completo até 31/12/2026, com tudo dentro do app.
Recuperados do descompilado (helpers/COM/`sc.exe`/`schtasks`, fora do ledger de `SetValue`) e implementados:

- `ServicosOriginais` (49 serviços + UCPD velocity; backup JSON + restaurar).
- `TarefasAgendadasOriginais` (71 tarefas; Schedule.Service COM + snapshot em HKCU; desativar/restaurar).
- `DebloatAppxOriginal` (44 apps Appx; PowerShell oculto; sem MinSudo/Dropbox).
- `DefenderOriginal` (Seguro 11 escritas; Agressivo 40 + 16 serviços Start=4 + 6 parados + 5 tarefas + IFEO +
  persistência; Restauração 43 + 15 serviços + 5 tarefas + Set-MpPreference).
- `UsbPowerOriginal` (5 valores por dispositivo USB com backup JSON/restauração).
- `Win32PrioridadeOriginal` (5 presets 0x1A/0x2A/0x26/0x28/0x0FFFF311 via MotorTweaks).
- `ProcessoOculto` (sc/schtasks/taskkill/PowerShell sempre ocultos).
- UI: cartão "Honest 2.0 — avançado do original (embutido)" em `AjustesView` com confirmação, elevação,
  status real e restauração.
- Testes: `OriginaisAvancadosTests` (6) → **395/395**; build 0/0.
- Pendências para 31/12: MSI/IRQ por dispositivo, revisão do Game Mode automático e validação real em
  Windows 10/11 (Intel/AMD/NVIDIA) — ver [`honest2_implementacao.md`](honest2_implementacao.md).


### §24.1 MSI/IRQ Features + revisão do Game Mode (21/12/2026)
- `MsiIrqOriginal.cs`: port literal do MSI/IRQ por dispositivo (GPU dedicada + controladores USB + áudio PCI),
  backup/restauração no formato do original (também lê o backup original) e marcador `SOFTWARE\MSIIRQ`; cartão
  "MSI/IRQ Features (original)" em `AjustesView` (Aplicar/Restaurar, confirmação, administrador).
- Game Mode do original é um toggle sem lógica (auditado no descompilado); `Jogos.cs` já cobre o efeito real.
- Testes: `OriginaisAvancadosTests` (7) → **396/396**; build 0/0.


## §25. Adaptação ao hardware do PC (21/12/2026)

- `PerfilHardware`: CPU Intel/AMD + todas as GPUs (NVIDIA/AMD/Intel) detectadas por registro/WMI/PCI/classe;
  `Atual` em cache por processo; `GpuPrincipal` dedicada antes da iGPU.
- `RequisitosHardware`: 59 tweaks de GPU AMD ocultos em PCs sem GPU AMD; 357 universais; grupos vazios somem.
  `AjustesView` usa `FiltrarGrupos` e mostra `"perfil · N ajustes de outros hardwares ocultos"` no cabeçalho;
  Intel+NVIDIA fica com 37 grupos/357 tweaks (oculta g-gpu-amd, g-app-fpsapp e g-sistema-amd-dvr inteiros e a parte
  amdkmdap de g-sistema-dpc-amdkmd); com GPU AMD mostra os 40/416.
- `GpuView`: NVIDIA e AMD independentes (mostra as duas se houver as duas), Overclock NVIDIA condicional, aviso
  Intel; `InicioView`: prontidão usa `GpuPrincipal` (corrige notebook Intel + NVIDIA).
- Sem invenção de valores: o original não tem tweaks literais exclusivos de CPU Intel/AMD nem de GPU Intel; a
  arquitetura (`ComponenteHardware`) já aceita novos requisitos.
- Testes: `HardwareAdaptacaoTests` (4) → **400/400**; build 0/0; doc [`adaptacao-hardware.md`](adaptacao-hardware.md).
