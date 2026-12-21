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
                "honest-showcopilotbutton", "honest-searchboxtaskbarmode", "honest-enableautotray", "honest-showfirstsigninexperience",
                "honest-hidescameetnow", "honest-hidescamicrophone", "honest-hidescatouch", "honest-hidescawindowsinkworkspace",
                "honest-hidescavirtualkeyboard", "honest-hidescacenteraction", "honest-hidescalocation", "honest-hidescainputindicator",
            }),

        new("g-visual-animacoes", "Visual", "Animações e resposta da interface",
            "Desliga animações da barra de tarefas, minimizar/maximizar, Aero Peek, atraso de menus e efeitos de janela; inclui ajustes de DWM em HKCU e HKLM. Reversível.",
            new[] {
                "aero-peek-off", "arrastar-janela-off", "menu-delay-0", "min-animate-off",
                "honest-enableaeropeek", "honest-animationsshiftkey", "honest-mousewheelanimationdurationms", "honest-blur",
                "honest-hkcu-dwm-blur", "honest-animations", "honest-alwayshibernatethumbnails", "honest-visualfxsetting",
                "orig-fontsmoothing", "orig-userpreferencesmask", "orig-useoledtaskbartransparency",
            }),

        new("g-visual-dwm", "Visual", "Efeitos e composição do DWM",
            "Ajustes de composição do Windows (transparência, DPI, cache de desenho, sombras e sincronização) do build de 02/12. Médio — meça A/B e reverta se notar artefatos.",
            new[] {
                "transparencia-off", "taskbar-transparencia-off", "honest-usedpiscaling", "honest-parallelmodepolicy",
                "honest-resamplemodeoverride", "honest-enableresizeoptimization", "honest-disableprojectedshadowsrendering", "honest-disabledrawlistcaching",
                "honest-enablecommonsupersets", "honest-enablecpuclipping", "honest-enableeffectcaching", "honest-enableimageprocessing",
                "honest-enablemegarects", "honest-enableprimitivereordering", "honest-enableshadow", "honest-forcedesktoptreefulldirty",
                "honest-enablefrontbufferrenderchecks", "honest-gammablendpencil", "honest-gammablendwithfp16", "honest-listviewalphaselect",
                "honest-listviewshadow",
            }),

        new("g-visual-explorer", "Visual", "Explorer: arquivos, pastas e busca",
            "Extensões de arquivo, recomendações de pastas, atalhos de rede e backups de busca do Explorer. Reversível.",
            new[] {
                "honest-hidefileext", "honest-desktopbackgroundaccesspolicy", "honest-troubleshooterprefs", "honest-nolowdiskspacechecks",
                "honest-linkresolveignorelinkinfo", "honest-noresolvesearch", "honest-noresolvetrack", "honest-nointernetopenwith",
                "honest-automaticfoldertypediscovery", "orig-showsyncprovidernotifications", "orig-hidden",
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
                "tema-escuro", "honest-systemuseslighttheme", "honest-showcolorinstart", "honest-showcolorintaskbar",
                "honest-accentcolorintitlebars", "honest-background", "orig-wallpaperstyle", "orig-tilewallpaper",
                "orig-backgroundtype", "honest-showhibernateoption", "honest-showlockoption", "honest-showsleepoption",
            }),

        new("g-visual-logon-sons", "Visual", "Tela de logon e sons do sistema",
            "Desliga o som de inicialização e ajusta o papel de parede de logon e os sons do Windows. Inclui chaves do perfil padrão (HKEY_USERS). Reversível.",
            new[] {
                "som-inicializacao-off", "honest-disablestartupsound", "honest-oembackground", "orig-sistema-sound-beep",
                "orig-sistema-sound-extendedsounds", "orig-beep", "orig-extendedsounds",
            }),

        new("g-seg-uac", "Segurança", "UAC e instaladores",
            "Desliga ou enfraquece o UAC e o instalador detectado. Risco ALTO — exige confirmação e reinício; aplique somente com ciência do risco.",
            new[] {
                "uac-off", "uac-consent-admin", "uac-consent-user", "uac-default-consent",
                "uac-filter-token", "uac-secure-desktop", "uac-validate-signatures", "uac-uiadesktop",
                "uac-secureuia", "honest-enablevirtualization", "honest-enableinstallerdetection", "honest-dontdisplayfirsttimeuserexperience",
            }),

        new("g-seg-defender", "Segurança", "Defender e SmartScreen",
            "Desliga a proteção em tempo real e o SmartScreen. Risco ALTO — o Windows pode ignorar com Proteção contra adulteração ativa; exige confirmação.",
            new[] {
                "defender-rt-off", "defender-antispyware-off", "smartscreen-off",
            }),

        new("g-seg-mitigacoes", "Segurança", "Mitigações de CPU e kernel (HVCI/Spectre)",
            "Desliga o isolamento de núcleo (HVCI) e mitigações Spectre/Meltdown e do kernel. Risco ALTO/CRÍTICO — reduz a segurança; exige confirmação e reinício.",
            new[] {
                "hvci-off", "mitigacoes-off", "mitigacoes-mask", "honest-driveremappingmitigation",
                "honest-disableexceptionchainvalidation", "honest-disablecontrolflowguardexportsuppression",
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
                "mmcss-games-sfio", "mmcss-games-sched", "honest-threadpriority", "honest-svchostsplitthresholdinkb",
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
                "honest-ritdemontimerpowersaveelapse", "honest-ritdemontimerpowersavecoalescing", "honest-processdcesinusethreshold", "honest-desktopheaplogging",
                "honest-autochecktimeout", "honest-nolazymode",
            }),

        new("g-perf-wer-mapas", "Desempenho", "Relatórios de erros (WER) e mapas offline",
            "Desliga relatórios de erros do Windows, envio de dados e download automático de mapas offline. Reversível.",
            new[] {
                "honest-disabled", "honest-defaultconsent", "honest-defaultoverridebehavior", "honest-dontsendadditionaldata",
                "honest-loggingdisabled", "honest-allowuntriggerednetworktrafficonsettingspage", "honest-autodownloadandupdatemapdata",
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
                "tdr-delay", "hags", "honest-directxuserglobalsettings", "honest-hwschtreatexperimentalasstable",
                "honest-disableversionmismatchcheck", "honest-enableignorewin32processstatus", "honest-disablebaddrivercheckforhwprotection", "honest-disableboostedvsyncvirtualization",
                "honest-disableindependentvidpnvsync", "honest-disablemultisourcempocheck", "honest-enablefbrvalidation", "honest-knownprocessboostmode",
                "honest-disablelddmspriteteardown", "honest-miracastforcedisable",
            }),

        new("g-gpu-agendador", "GPU", "Agendador de GPU (prioridades e vsync)",
            "Prioridades do agendador de GPU e limites de apresentação/vsync. Médio — meça A/B.",
            new[] {
                "honest-adjustworkerthreadpriority", "honest-audiodgautoboostpriority", "honest-autosynctocpupriority", "honest-debuglargesmoothenedduration",
                "honest-foregroundpriorityboost", "honest-frameserverautoboostpriority", "honest-queuedpresentlimit", "honest-vsyncidletimeout",
            }),

        new("g-telem-dados", "Telemetria", "Coleta de dados, histórico e Copilot",
            "Telemetria mínima, desliga linha do tempo, WER, Copilot e dados de diagnóstico. Reversível.",
            new[] {
                "telemetria-minima", "historico-atividades-off", "wer-off", "copilot-off",
                "dados-adicionais-off", "honest-disablediagnostictracing", "honest-disabletaggedenergylogging", "honest-telemetrymaxapplication",
                "honest-telemetrymaxtagperapplication",
            }),

        new("g-telem-wmi", "Telemetria", "Logs de telemetria (WMI Autologger)",
            "Desliga os autologgers de WMI/diagnóstico (DiagTrack, ReadyBoot, NtfsLog, WMI_Traces etc. — 23 chaves). Reversível.",
            new[] {
                "honest-start", "honest-lm-circular-kernel-context-logger-start", "honest-lm-cloudexperiencehostoobe-start", "honest-lm-diaglog-start",
                "honest-lm-diagtrack-listener-start", "honest-lm-eventlog-security-start", "honest-lm-facetel-start", "honest-lm-holographicdevice-start",
                "honest-lm-microsoft-windows-assignedaccess-trace-start", "honest-lm-microsoft-windows-setup-start", "honest-lm-nbsmlogger-start", "honest-lm-ntfslog-start",
                "honest-lm-peauthlog-start", "honest-lm-readyboot-start", "honest-lm-refslog-start", "honest-lm-setupplatform-start",
                "honest-lm-setupplatformtel-start", "honest-lm-spoolerlogger-start", "honest-lm-sqmlogger-start", "honest-lm-tilestore-start",
                "honest-lm-ubpm-start", "honest-lm-wdicontextlog-start", "honest-lm-wmi-traces-start",
            }),

        new("g-energia-hibernacao", "Energia", "Hibernação e inicialização rápida",
            "Desliga hibernação e inicialização rápida do Windows. Reversível; requer reinício para alguns efeitos.",
            new[] {
                "honest-allowhibernate", "honest-hibernateenabled", "honest-hibernateenableddefault", "honest-hibernatechecksummingenabled",
                "honest-skiphibernatememorymapvalidation", "honest-hiberfilesizepercent", "honest-enableminimalhiberfile", "honest-sleepstudydisabled",
                "honest-lm-power-hibernateenabled", "honest-hiberbootenabled", "honest-platformaoacoverride", "honest-lm-control-hibernateenabled",
            }),

        new("g-energia-timers", "Energia", "Timers e gerenciamento de energia",
            "Ajustes de timers, coalescência e gerenciamento de energia do kernel. Reversível; requer reinício.",
            new[] {
                "honest-watchdogresumetimeout", "honest-watchdogsleeptimeout", "honest-win32calloutwatchdogbugcheckenabled", "honest-idlescaninterval",
                "honest-ipilastclockownerdisable", "honest-coalescingtimerinterval", "honest-deepiocoalescingenabled", "honest-disableinboxpepgeneratedconstraints",
                "honest-energyestimationenabled", "honest-enforceausteritymode", "honest-eventprocessorenabled", "honest-fxaccountingtelemetrydisabled",
                "honest-heteromulticlassparkingenabled", "honest-idleprocessorsrequireqosmanagement", "honest-ignorecscompliancecheck", "honest-thermaltelemetryverbosity",
            }),

        new("g-audio-64", "Áudio", "Aprimoramentos de áudio (Windows 64 bits)",
            "Ajustes de áudio do Windows (aprimoramentos, áudio espacial, latência de inicialização e telemetria de áudio). Reversível.",
            new[] {
                "honest-enablecapturemonitor", "honest-enablelogonhidcontrols", "honest-disableaudioenhancements", "honest-enableprotectedaudiodg",
                "honest-disablespatialaudioglobal", "honest-disablespatialaudioperendpoint", "honest-disablespatialaudiovssfeature", "honest-spatialaudiohrtfonbydefault",
                "honest-disableexemptionforbcmstartuplatency", "honest-disabletoastpolicy", "honest-disableaecstatehistory", "honest-disablepumpbackuptimer",
            }),

        new("g-audio-wow-ducking", "Áudio", "Áudio (WOW6432Node) e ducking de microfone",
            "Mais ajustes de áudio na visão 32 bits (WOW6432Node) e preferências de ducking/acessibilidade do microfone. Reversível.",
            new[] {
                "honest-wow-audio-enablecapturemonitor", "honest-wow-audio-enablelogonhidcontrols", "honest-wow-audio-disableaudioenhancements", "honest-wow-audio-enableprotectedaudiodg",
                "honest-wow-audio-disablespatialaudioglobal", "honest-userduckingpreference", "honest-screenreaderduckingpreference", "honest-accessibilitymonomixstate",
                "honest-microphoneprivacytoastfired",
            }),

        new("g-jogos-gamedvr", "Jogos", "Game DVR, Modo de Jogo e tela cheia",
            "Desliga Game DVR/captura e otimizações de tela cheia; liga o Modo de Jogo. Reversível.",
            new[] {
                "gamedvr-off", "gamedvr-captura-off", "gamedvr-fse-off", "gamedvr-policy-off",
                "game-mode-on", "honest-gamedvr-honoruserfsebehaviormode", "honest-gamedvr-dxgihonorfsewindowscompatible", "honest-gamedvr-efsefeatureflags",
                "orig-jogos-allowgamedvr-value",
            }),

        new("g-jogos-mmc-steam", "Jogos", "MMCSS, Steam e prioridade do Discord (IFEO)",
            "Perfil MMCSS de jogos, aceleração de interface do Steam e prioridade de CPU do Discord via IFEO (estes dois pedem confirmação). Reversível.",
            new[] {
                "honest-affinity", "honest-background-only", "honest-clock-rate", "honest-smoothscrollwebviews",
                "honest-dwriteenable", "honest-startupmode", "honest-h264hwaccel", "honest-dpiscaling",
                "honest-gpuaccelwebviews", "honest-gpuaccelwebviewsv3", "orig-cpupriorityclass", "orig-devicepolicy",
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
                "notificacoes-off", "onedrive-sync-off", "honest-autoon", "honest-nocloudapplicationnotification",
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
                "honest-timercheckflags", "honest-serializetimerexpiration", "honest-enablepercpuclocktickscheduling", "honest-enableweruserreporting",
                "honest-tickcountrolloverdelay", "honest-kernelworkertestflags", "honest-forceenablemutantautoboost", "honest-kernelthreadpriorityfloor",
                "honest-maximumsharedreadyqueuesize", "honest-splitlargecaches", "honest-wdfgloballogsdisabled",
            }),

        new("g-rede", "Kernel e rede", "Rede: TCP, NetBIOS e MMCSS",
            "Ajustes de TCP/NetBIOS por interface e throttle de rede/MMCSS; complementa os cartões de rede. Exige administrador; reversível.",
            new[] {
                "rm-throttle-off", "rede-throttle-off", "lmhosts-off", "honest-tcptimedwaitdelay",
                "honest-maxuserport", "honest-enablemulticast", "orig-tcpnodelay", "orig-tcpackfrequency",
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
                "honest-disablesr", "honest-disableconfig", "honest-blockcleanupofunusedpreinstalledlangpacks",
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
                "honest-mousesensitivity", "honest-initialkeyboardindicators", "honest-keyboarddelay", "honest-keyboardspeed",
                "honest-keyboarddataqueuesize", "honest-storaged3inmodernstandby", "honest-disablehcs0idle", "honest-allow64kloworfullspeedcontroltransfers",
                "honest-wakeoninputdevicetypes", "honest-searchorderconfig", "honest-enhancedpowermanagementenabled",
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
