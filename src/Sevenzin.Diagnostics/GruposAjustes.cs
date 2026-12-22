namespace Sevenzin.Diagnostics;

/// <summary>Um grupo de ajustes exibido na tela Ajustes: um único controle liga/desliga todos os
/// tweaks do grupo. Os itens individuais continuam acessíveis em "Ver ajustes".</summary>
public sealed record GrupoAjustes(string Id, string Secao, string Titulo, string Descricao, IReadOnlyList<string> IdsTweaks);

/// <summary>Organização da tela Ajustes: 416 tweaks do catálogo agrupados em 40 controles (~90% menos
/// itens para ativar). Cada grupo é reversível pelo próprio toggle; grupos com itens de risco exibem
/// aviso e pedem confirmação. Integridade (cobertura total, sem repetição, sem chaves conflitantes)
/// verificada por GruposAjustesTests. Mapa curado — NAO EDITAR a mao.</summary>
public static class GruposAjustes
{
    public static readonly IReadOnlyList<GrupoAjustes> Todos = new GrupoAjustes[]
    {
        new("g-visual-barra", "Visual", "Barra de tarefas e menu Iniciar",
            "Botões e painéis da barra de tarefas (Widgets, Visão de Tarefas, Cortana, Copilot, busca) e menu Iniciar. Itens HKCU e HKLM; reversível.",
            new[] {
                "taskbar-animations-off", "widgets-barra-off", "botao-taskview-off", "botao-cortana-off",
                "sevenzin-showcopilotbutton", "sevenzin-searchboxtaskbarmode", "sevenzin-enableautotray", "sevenzin-showfirstsigninexperience",
                "sevenzin-hidescameetnow", "sevenzin-hidescamicrophone", "sevenzin-hidescatouch", "sevenzin-hidescawindowsinkworkspace",
                "sevenzin-hidescavirtualkeyboard", "sevenzin-hidescacenteraction", "sevenzin-hidescalocation", "sevenzin-hidescainputindicator",
            }),

        new("g-visual-animacoes", "Visual", "Animações e resposta da interface",
            "Desliga animações da barra de tarefas, minimizar/maximizar, Aero Peek, atraso de menus e efeitos de janela; inclui ajustes de DWM em HKCU e HKLM. Reversível.",
            new[] {
                "aero-peek-off", "arrastar-janela-off", "menu-delay-0", "min-animate-off",
                "sevenzin-enableaeropeek", "sevenzin-animationsshiftkey", "sevenzin-mousewheelanimationdurationms", "sevenzin-blur",
                "sevenzin-hkcu-dwm-blur", "sevenzin-animations", "sevenzin-alwayshibernatethumbnails", "sevenzin-visualfxsetting",
                "orig-fontsmoothing", "orig-userpreferencesmask", "orig-useoledtaskbartransparency",
            }),

        new("g-visual-dwm", "Visual", "Efeitos e composição do DWM",
            "Ajustes de composição do Windows (transparência, DPI, cache de desenho, sombras e sincronização) do build de 02/12. Médio — meça A/B e reverta se notar artefatos.",
            new[] {
                "transparencia-off", "taskbar-transparencia-off", "sevenzin-usedpiscaling", "sevenzin-parallelmodepolicy",
                "sevenzin-resamplemodeoverride", "sevenzin-enableresizeoptimization", "sevenzin-disableprojectedshadowsrendering", "sevenzin-disabledrawlistcaching",
                "sevenzin-enablecommonsupersets", "sevenzin-enablecpuclipping", "sevenzin-enableeffectcaching", "sevenzin-enableimageprocessing",
                "sevenzin-enablemegarects", "sevenzin-enableprimitivereordering", "sevenzin-enableshadow", "sevenzin-forcedesktoptreefulldirty",
                "sevenzin-enablefrontbufferrenderchecks", "sevenzin-gammablendpencil", "sevenzin-gammablendwithfp16", "sevenzin-listviewalphaselect",
                "sevenzin-listviewshadow",
            }),

        new("g-visual-explorer", "Visual", "Explorer: arquivos, pastas e busca",
            "Extensões de arquivo, recomendações de pastas, atalhos de rede e backups de busca do Explorer. Reversível.",
            new[] {
                "sevenzin-hidefileext", "sevenzin-desktopbackgroundaccesspolicy", "sevenzin-troubleshooterprefs", "sevenzin-nolowdiskspacechecks",
                "sevenzin-linkresolveignorelinkinfo", "sevenzin-noresolvesearch", "sevenzin-noresolvetrack", "sevenzin-nointernetopenwith",
                "sevenzin-automaticfoldertypediscovery", "orig-showsyncprovidernotifications", "orig-hidden",
            }),

        new("g-visual-fotos", "Visual", "Visualizador de Fotos do Windows",
            "Associa as extensões de imagem (.bmp, .gif, .jpg, .png, .tif etc.) ao Visualizador de Fotos do Windows. Reversível.",
            new[] {
                "orig-bmp", "orig-dib", "orig-gif", "orig-jpe",
                "orig-jpg", "orig-jxr", "orig-png", "orig-tif",
                "orig-jpeg", "orig-jfif", "orig-tiff",
            }),

        new("g-visual-tema", "Visual", "Tema, papel de parede e menu de energia",
            "Tema escuro, cores de destaque, papel de parede e opções do menu de energia (hibernar, bloquear, suspender). Reversível.",
            new[] {
                "tema-escuro", "sevenzin-systemuseslighttheme", "sevenzin-showcolorinstart", "sevenzin-showcolorintaskbar",
                "sevenzin-accentcolorintitlebars", "sevenzin-background", "orig-wallpaperstyle", "orig-tilewallpaper",
                "orig-backgroundtype", "sevenzin-showhibernateoption", "sevenzin-showlockoption", "sevenzin-showsleepoption",
            }),

        new("g-visual-logon-sons", "Visual", "Tela de logon e sons do sistema",
            "Desliga o som de inicialização e ajusta o papel de parede de logon e os sons do Windows. Inclui chaves do perfil padrão (HKEY_USERS). Reversível.",
            new[] {
                "som-inicializacao-off", "sevenzin-disablestartupsound", "sevenzin-oembackground", "orig-sistema-sound-beep",
                "orig-sistema-sound-extendedsounds", "orig-beep", "orig-extendedsounds",
            }),

        new("g-seg-uac", "Segurança", "UAC e instaladores",
            "Desliga ou enfraquece o UAC e o instalador detectado. Risco ALTO — exige confirmação e reinício; aplique somente com ciência do risco.",
            new[] {
                "uac-off", "uac-consent-admin", "uac-consent-user", "uac-default-consent",
                "uac-filter-token", "uac-secure-desktop", "uac-validate-signatures", "uac-uiadesktop",
                "uac-secureuia", "sevenzin-enablevirtualization", "sevenzin-enableinstallerdetection", "sevenzin-dontdisplayfirsttimeuserexperience",
            }),

        new("g-seg-defender", "Segurança", "Defender e SmartScreen",
            "Desliga a proteção em tempo real e o SmartScreen. Risco ALTO — o Windows pode ignorar com Proteção contra adulteração ativa; exige confirmação.",
            new[] {
                "defender-rt-off", "defender-antispyware-off", "smartscreen-off",
            }),

        new("g-seg-mitigacoes", "Segurança", "Mitigações de CPU e kernel (HVCI/Spectre)",
            "Desliga o isolamento de núcleo (HVCI) e mitigações Spectre/Meltdown e do kernel. Risco ALTO/CRÍTICO — reduz a segurança; exige confirmação e reinício.",
            new[] {
                "hvci-off", "mitigacoes-off", "mitigacoes-mask", "sevenzin-driveremappingmitigation",
                "sevenzin-disableexceptionchainvalidation", "sevenzin-disablecontrolflowguardexportsuppression",
            }),

        new("g-seg-ifeo", "Segurança", "IFEO: mitigações por processo do sistema",
            "Grava MitigationOptions/MitigationAuditOptions em dwm, lsass, svchost, WmiPrvSE, winlogon e csrss, além de prioridade Tempo Real no lsass. CRÍTICO — pode travar o sistema; exige confirmação e reinício.",
            new[] {
                "orig-mitigationoptions", "orig-seguran-a-perfoptions-cpupriorityclass", "orig-ifeo-dwm-mitigationoptions", "orig-ifeo-dwm-mitigationauditoptions",
                "orig-ifeo-lsass-mitigationoptions", "orig-ifeo-lsass-mitigationauditoptions", "orig-ifeo-svchost-mitigationoptions", "orig-ifeo-svchost-mitigationauditoptions",
                "orig-ifeo-wmiprvse-mitigationoptions", "orig-ifeo-wmiprvse-mitigationauditoptions", "orig-ifeo-winlogon-mitigationoptions", "orig-ifeo-winlogon-mitigationauditoptions",
                "orig-ifeo-csrss-mitigationoptions", "orig-ifeo-csrss-mitigationauditoptions",
            }),

        new("g-seg-wu", "Segurança", "Windows Update",
            "Pausa atualizações automáticas e bloqueia drivers pelo Windows Update. Risco ALTO — exige confirmação e manutenção manual.",
            new[] {
                "wu-pausar", "wu-drivers-off",
            }),

        new("g-perf-agendamento", "Desempenho", "Prioridade e agendamento (MMCSS/CPU)",
            "Resposta multimídia MMCSS, prioridade de primeiro plano (preset 38), prioridade de jogos e limite do svchost. Exige administrador; reversível.",
            new[] {
                "mmcss-responsiveness", "priority-separation", "mmcss-games-gpu", "mmcss-games-prio",
                "mmcss-games-sfio", "mmcss-games-sched", "sevenzin-threadpriority", "sevenzin-svchostsplitthresholdinkb",
            }),

        new("g-perf-prioridade-26", "Desempenho", "Prioridade de primeiro plano — preset alternativo (26)",
            "Variante alternativa de Win32PrioritySeparation (26). Escolha entre este preset e o 38 do grupo \"Prioridade e agendamento\"; não use os dois juntos.",
            new[] {
                "priority-separation-26",
            }),

        new("g-perf-inicializacao", "Desempenho", "Inicialização e resposta do sistema",
            "Desliga inicialização rápida, power throttling e apps em segundo plano e ajusta temporizadores do sistema; inclui timer global de 1 ms (risco ALTO, pede confirmação).",
            new[] {
                "fast-startup-off", "timer-global-1ms", "power-throttling-off", "apps-segundo-plano-off",
                "sevenzin-ritdemontimerpowersaveelapse", "sevenzin-ritdemontimerpowersavecoalescing", "sevenzin-processdcesinusethreshold", "sevenzin-desktopheaplogging",
                "sevenzin-autochecktimeout", "sevenzin-nolazymode",
            }),

        new("g-perf-wer-mapas", "Desempenho", "Relatórios de erros (WER) e mapas offline",
            "Desliga relatórios de erros do Windows, envio de dados e download automático de mapas offline. Reversível.",
            new[] {
                "sevenzin-disabled", "sevenzin-defaultconsent", "sevenzin-defaultoverridebehavior", "sevenzin-dontsendadditionaldata",
                "sevenzin-loggingdisabled", "sevenzin-allowuntriggerednetworktrafficonsettingspage", "sevenzin-autodownloadandupdatemapdata",
            }),

        new("g-gpu-amd", "GPU", "AMD: Radeon Chill e power gating",
            "Valores de economia de energia da GPU AMD (Radeon Chill, ULPS, power gating e deep sleep). Exige administrador; meça A/B e reverta se instável.",
            new[] {
                "amd-pstate-off", "amd-chill-off", "amd-gmm-powergate-off", "amd-samu-powergate-off",
                "amd-vcn-powergate-off", "amd-drmdma-powergate-off", "amd-ulps-off", "amd-asic-lowpower-off",
                "amd-gpu-powerdown-off", "amd-sclk-deepsleep-off", "amd-power-containment-off",
            }),

        new("g-gpu-driver", "GPU", "Drivers de vídeo: TDR, HAGS e DirectX",
            "Ajustes de driver de vídeo (TDR delay, agendamento de GPU por hardware, DirectX, verificações e vsync). Médio — meça A/B e reverta se a tela piscar.",
            new[] {
                "tdr-delay", "hags", "sevenzin-directxuserglobalsettings", "sevenzin-hwschtreatexperimentalasstable",
                "sevenzin-disableversionmismatchcheck", "sevenzin-enableignorewin32processstatus", "sevenzin-disablebaddrivercheckforhwprotection", "sevenzin-disableboostedvsyncvirtualization",
                "sevenzin-disableindependentvidpnvsync", "sevenzin-disablemultisourcempocheck", "sevenzin-enablefbrvalidation", "sevenzin-knownprocessboostmode",
                "sevenzin-disablelddmspriteteardown", "sevenzin-miracastforcedisable",
            }),

        new("g-gpu-agendador", "GPU", "Agendador de GPU (prioridades e vsync)",
            "Prioridades do agendador de GPU e limites de apresentação/vsync. Médio — meça A/B.",
            new[] {
                "sevenzin-adjustworkerthreadpriority", "sevenzin-audiodgautoboostpriority", "sevenzin-autosynctocpupriority", "sevenzin-debuglargesmoothenedduration",
                "sevenzin-foregroundpriorityboost", "sevenzin-frameserverautoboostpriority", "sevenzin-queuedpresentlimit", "sevenzin-vsyncidletimeout",
            }),

        new("g-telem-dados", "Telemetria", "Coleta de dados, histórico e Copilot",
            "Telemetria mínima, desliga linha do tempo, WER, Copilot e dados de diagnóstico. Reversível.",
            new[] {
                "telemetria-minima", "historico-atividades-off", "wer-off", "copilot-off",
                "dados-adicionais-off", "sevenzin-disablediagnostictracing", "sevenzin-disabletaggedenergylogging", "sevenzin-telemetrymaxapplication",
                "sevenzin-telemetrymaxtagperapplication",
            }),

        new("g-telem-wmi", "Telemetria", "Logs de telemetria (WMI Autologger)",
            "Desliga os autologgers de WMI/diagnóstico (DiagTrack, ReadyBoot, NtfsLog, WMI_Traces etc. — 23 chaves). Reversível.",
            new[] {
                "sevenzin-start", "sevenzin-lm-circular-kernel-context-logger-start", "sevenzin-lm-cloudexperiencehostoobe-start", "sevenzin-lm-diaglog-start",
                "sevenzin-lm-diagtrack-listener-start", "sevenzin-lm-eventlog-security-start", "sevenzin-lm-facetel-start", "sevenzin-lm-holographicdevice-start",
                "sevenzin-lm-microsoft-windows-assignedaccess-trace-start", "sevenzin-lm-microsoft-windows-setup-start", "sevenzin-lm-nbsmlogger-start", "sevenzin-lm-ntfslog-start",
                "sevenzin-lm-peauthlog-start", "sevenzin-lm-readyboot-start", "sevenzin-lm-refslog-start", "sevenzin-lm-setupplatform-start",
                "sevenzin-lm-setupplatformtel-start", "sevenzin-lm-spoolerlogger-start", "sevenzin-lm-sqmlogger-start", "sevenzin-lm-tilestore-start",
                "sevenzin-lm-ubpm-start", "sevenzin-lm-wdicontextlog-start", "sevenzin-lm-wmi-traces-start",
            }),

        new("g-energia-hibernacao", "Energia", "Hibernação e inicialização rápida",
            "Desliga hibernação e inicialização rápida do Windows. Reversível; requer reinício para alguns efeitos.",
            new[] {
                "sevenzin-allowhibernate", "sevenzin-hibernateenabled", "sevenzin-hibernateenableddefault", "sevenzin-hibernatechecksummingenabled",
                "sevenzin-skiphibernatememorymapvalidation", "sevenzin-hiberfilesizepercent", "sevenzin-enableminimalhiberfile", "sevenzin-sleepstudydisabled",
                "sevenzin-lm-power-hibernateenabled", "sevenzin-hiberbootenabled", "sevenzin-platformaoacoverride", "sevenzin-lm-control-hibernateenabled",
            }),

        new("g-energia-timers", "Energia", "Timers e gerenciamento de energia",
            "Ajustes de timers, coalescência e gerenciamento de energia do kernel. Reversível; requer reinício.",
            new[] {
                "sevenzin-watchdogresumetimeout", "sevenzin-watchdogsleeptimeout", "sevenzin-win32calloutwatchdogbugcheckenabled", "sevenzin-idlescaninterval",
                "sevenzin-ipilastclockownerdisable", "sevenzin-coalescingtimerinterval", "sevenzin-deepiocoalescingenabled", "sevenzin-disableinboxpepgeneratedconstraints",
                "sevenzin-energyestimationenabled", "sevenzin-enforceausteritymode", "sevenzin-eventprocessorenabled", "sevenzin-fxaccountingtelemetrydisabled",
                "sevenzin-heteromulticlassparkingenabled", "sevenzin-idleprocessorsrequireqosmanagement", "sevenzin-ignorecscompliancecheck", "sevenzin-thermaltelemetryverbosity",
            }),

        new("g-audio-64", "Áudio", "Aprimoramentos de áudio (Windows 64 bits)",
            "Ajustes de áudio do Windows (aprimoramentos, áudio espacial, latência de inicialização e telemetria de áudio). Reversível.",
            new[] {
                "sevenzin-enablecapturemonitor", "sevenzin-enablelogonhidcontrols", "sevenzin-disableaudioenhancements", "sevenzin-enableprotectedaudiodg",
                "sevenzin-disablespatialaudioglobal", "sevenzin-disablespatialaudioperendpoint", "sevenzin-disablespatialaudiovssfeature", "sevenzin-spatialaudiohrtfonbydefault",
                "sevenzin-disableexemptionforbcmstartuplatency", "sevenzin-disabletoastpolicy", "sevenzin-disableaecstatehistory", "sevenzin-disablepumpbackuptimer",
            }),

        new("g-audio-wow-ducking", "Áudio", "Áudio (WOW6432Node) e ducking de microfone",
            "Mais ajustes de áudio na visão 32 bits (WOW6432Node) e preferências de ducking/acessibilidade do microfone. Reversível.",
            new[] {
                "sevenzin-wow-audio-enablecapturemonitor", "sevenzin-wow-audio-enablelogonhidcontrols", "sevenzin-wow-audio-disableaudioenhancements", "sevenzin-wow-audio-enableprotectedaudiodg",
                "sevenzin-wow-audio-disablespatialaudioglobal", "sevenzin-userduckingpreference", "sevenzin-screenreaderduckingpreference", "sevenzin-accessibilitymonomixstate",
                "sevenzin-microphoneprivacytoastfired",
            }),

        new("g-jogos-gamedvr", "Jogos", "Game DVR, Modo de Jogo e tela cheia",
            "Desliga Game DVR/captura e otimizações de tela cheia; liga o Modo de Jogo. Reversível.",
            new[] {
                "gamedvr-off", "gamedvr-captura-off", "gamedvr-fse-off", "gamedvr-policy-off",
                "game-mode-on", "sevenzin-gamedvr-honoruserfsebehaviormode", "sevenzin-gamedvr-dxgihonorfsewindowscompatible", "sevenzin-gamedvr-efsefeatureflags",
                "orig-jogos-allowgamedvr-value",
            }),

        new("g-jogos-mmc-steam", "Jogos", "MMCSS, Steam e prioridade do Discord (IFEO)",
            "Perfil MMCSS de jogos, aceleração de interface do Steam e prioridade de CPU do Discord via IFEO (estes dois pedem confirmação). Reversível.",
            new[] {
                "sevenzin-affinity", "sevenzin-background-only", "sevenzin-clock-rate", "sevenzin-smoothscrollwebviews",
                "sevenzin-dwriteenable", "sevenzin-startupmode", "sevenzin-h264hwaccel", "sevenzin-dpiscaling",
                "sevenzin-gpuaccelwebviews", "sevenzin-gpuaccelwebviewsv3", "orig-cpupriorityclass", "orig-devicepolicy",
            }),

        new("g-priv-sugestoes", "Privacidade", "Sugestões, anúncios e ID de publicidade",
            "Desliga ID de publicidade, sugestões do Iniciar/Configurações, apps promovidos e dicas. Reversível.",
            new[] {
                "advertising-id-off", "sugestoes-off", "sugestoes-config-off", "apps-promovidos-off",
                "dicas-windows-off", "experiencias-sob-medida-off", "destaques-busca-off", "bing-busca-off",
            }),

        new("g-priv-notificacoes", "Privacidade", "Notificações, nuvem e foco",
            "Desliga notificações do Windows, sincronização do OneDrive e notificações na nuvem; ativa o Não Perturbe. Reversível.",
            new[] {
                "notificacoes-off", "onedrive-sync-off", "sevenzin-autoon", "sevenzin-nocloudapplicationnotification",
                "orig-toastenabled",
            }),

        new("g-priv-permissoes", "Privacidade", "Permissões (localização, sensor, notificações)",
            "Ajusta permissões de localização, sensor e notificações de usuário no registro. Reversível; alguns podem ser bloqueados pelo Windows.",
            new[] {
                "orig-sensorpermissionstate", "orig-value", "orig-privacidad-location-value", "orig-privacidad-usernotificationlistener-value",
                "orig-privacidad-usernotificationlistener-value-2",
            }),

        new("g-kernel", "Kernel e rede", "Kernel: timers, filas e log WDF",
            "Ajustes de timers, filas e agendamento do kernel e log de drivers WDF. Médio — exige reinício; meça A/B.",
            new[] {
                "sevenzin-timercheckflags", "sevenzin-serializetimerexpiration", "sevenzin-enablepercpuclocktickscheduling", "sevenzin-enableweruserreporting",
                "sevenzin-tickcountrolloverdelay", "sevenzin-kernelworkertestflags", "sevenzin-forceenablemutantautoboost", "sevenzin-kernelthreadpriorityfloor",
                "sevenzin-maximumsharedreadyqueuesize", "sevenzin-splitlargecaches", "sevenzin-wdfgloballogsdisabled",
            }),

        new("g-rede", "Kernel e rede", "Rede: TCP, NetBIOS e MMCSS",
            "Ajustes de TCP/NetBIOS por interface e throttle de rede/MMCSS; complementa os cartões de rede. Exige administrador; reversível.",
            new[] {
                "rm-throttle-off", "rede-throttle-off", "lmhosts-off", "sevenzin-tcptimedwaitdelay",
                "sevenzin-maxuserport", "sevenzin-enablemulticast", "orig-tcpnodelay", "orig-tcpackfrequency",
                "orig-tcpdelackticks", "orig-netbiosoptions",
            }),

        new("g-sistema-7zip-servicos", "Sistema e dispositivos", "7-Zip e serviços do Windows",
            "Ajustes do 7-Zip e de serviços (WSAIFabric, lfsvc, WpnService). Reversível.",
            new[] {
                "orig-elimdupextract", "orig-contextmenu", "orig-start", "orig-status",
                "orig-sistema-wpnservice-start",
            }),

        new("g-sistema-restauracao", "Sistema e dispositivos", "Restauração do Sistema e idiomas",
            "Desliga a Proteção do Sistema (restauração) e a limpeza de pacotes de idioma pré-instalados. Reversível.",
            new[] {
                "sevenzin-disablesr", "sevenzin-disableconfig", "sevenzin-blockcleanupofunusedpreinstalledlangpacks",
            }),

        new("g-sistema-dpc-amdkmd", "Sistema e dispositivos", "DPC, watchdog e driver AMD (amdkmdap)",
            "Ajustes de DPC/watchdog do kernel e do driver de vídeo AMD (amdkmdap). Médio — meça A/B e reverta se instável.",
            new[] {
                "orig-dpcwatchdogprofileoffset", "orig-dpctimeout", "orig-dpcwatchdogperiod", "orig-featuresettings",
                "orig-kmd-pxforcevideoplaybacktointegrated", "orig-kmd-aplusisharedminisegmentoptions", "orig-kmd-aplusisharedminisegmentsize",
            }),

        new("g-sistema-amd-dvr", "Sistema e dispositivos", "AMD DVR: estado do app original",
            "Valores de estado do painel/gravação da AMD (DVR, replay, overlay). Ajustes de estado do app de referência; reversível.",
            new[] {
                "orig-performancemonitoropacitywa", "orig-dvrenabled", "orig-activesceneid", "orig-previnstantreplayenable",
                "orig-previngamereplayenabled", "orig-previnstantgifenabled", "orig-remoteserverstatus", "orig-showrsoverlay",
            }),

        new("g-dispositivos-entrada", "Sistema e dispositivos", "Entrada, USB e armazenamento",
            "Mouse (aceleração, limiar, sensibilidade), teclado (atraso, velocidade, fila), USB (wake, gerenciamento de energia) e armazenamento em espera moderna. Reversível.",
            new[] {
                "mouse-aceleracao-off", "mouse-limiar1-off", "mouse-limiar2-off", "mouse-hover-off",
                "sevenzin-mousesensitivity", "sevenzin-initialkeyboardindicators", "sevenzin-keyboarddelay", "sevenzin-keyboardspeed",
                "sevenzin-keyboarddataqueuesize", "sevenzin-storaged3inmodernstandby", "sevenzin-disablehcs0idle", "sevenzin-allow64kloworfullspeedcontroltransfers",
                "sevenzin-wakeoninputdevicetypes", "sevenzin-searchorderconfig", "sevenzin-enhancedpowermanagementenabled",
            }),

        new("g-dispositivos-local-mem", "Sistema e dispositivos", "Localização e memória do sistema",
            "Serviço de localização e opções de paginação/cache grande do Windows. Memória exige administrador; meça A/B.",
            new[] {
                "localizacao-ocultar", "localizacao-servico-off", "paginacao-off", "large-cache-on",
            }),

        new("g-app-fpsapp", "Estado do app original", "FpsApp: perfis avançados de GPU (estado)",
            "Chaves de estado do app de referência para tweaks de GPU AMD (37 valores). Sem efeito de otimização direto; mantidas por fidelidade e reversíveis.",
            new[] {
                "orig-amdtweaksenabled", "orig-amdpciesettingsenabled", "orig-ace", "orig-antistuttering",
                "orig-main3d", "orig-shadercache", "orig-tessellation", "orig-tessellation-option",
                "orig-vsynccontrol", "orig-rmperformanceenabled", "orig-rmpowerfeaturesmask", "orig-pciesettingsenabled",
                "orig-rmpcielinkspeed", "orig-rmdopsb", "orig-rmrcwatchdog", "orig-rmoverridesupportchipsetaspm",
                "orig-rml1exitlatencyoverride", "orig-rmenableaspmpublicbits", "orig-rmdisablegpuaspmflags", "orig-rmenableaspmatload",
                "orig-rmenableaspmdt", "orig-rmpcieltrl12thresholdoverride", "orig-rmclkslowdown", "orig-rmclkpoweroffdrampllwhenunused",
                "orig-rmdisableacpi", "orig-rmmionopoweroff", "orig-disabledynamicpstate", "orig-powergatingenabled",
                "orig-rmelcg", "orig-rmblcg", "orig-rmslcg", "orig-rmelpg",
                "orig-rmfspg", "orig-rmopsb", "orig-rmprioritythrottledelay", "orig-rml2cleanfbpull",
                "orig-rmgc6feature",
            }),

        new("g-app-estado-interno", "Estado do app original", "Estado interno e bookkeeping do app",
            "Valores de \"aplicado\" dos módulos do app de referência (DpcOptimization, MSIIRQ, WinDefenderTweak etc.). Bookkeeping interno; reversível.",
            new[] {
                "orig-applied", "orig-dpcoptimization", "orig-msiirq", "orig-estado-do--windefendertweak-applied",
                "orig-estado-do--memorymanagementtweak-applied", "orig-estado-do--visualeffectstweak-applied", "orig-estado-do--powertweak-applied",
            }),
    };

    static readonly Lazy<Dictionary<string, Tweak>> Indice = new(() =>
        CatalogoTweaks.Todos.ToDictionary(t => t.Id, StringComparer.OrdinalIgnoreCase));

    /// <summary>Tweaks resolvidos do grupo, na ordem declarada.</summary>
    public static IReadOnlyList<Tweak> TweaksDe(GrupoAjustes grupo) =>
        grupo.IdsTweaks.Select(id => Indice.Value[id]).ToArray();
}
