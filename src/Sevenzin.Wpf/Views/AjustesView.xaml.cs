using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Sevenzin.Diagnostics;

namespace Sevenzin.Wpf.Views;

/// <summary>Tela "Ajustes" (Figma) — tweaks reversíveis por seção, backed pelo MotorTweaks real.
/// Toggle liga = Aplicar (prévia no efeito descrito), desliga = Desfazer. Todo item tem prévia,
/// backup, desfazer e auditoria.</summary>
public partial class AjustesView : UserControl
{
    readonly MotorTweaks _motor = new(new RegistroWindows());
    static Brush Muted => (Brush)Application.Current.Resources["TextMutedBrush"];
    static Brush Secondary => (Brush)Application.Current.Resources["TextSecondaryBrush"];
    static Brush Success => (Brush)Application.Current.Resources["SuccessBrush"];
    static Style Switch => (Style)Application.Current.Resources["ToggleSwitch"];
    static Style CardStyle => (Style)Application.Current.Resources["Card"];
    static Style SectionStyle => (Style)Application.Current.Resources["SectionLabel"];

    sealed record LinhaRef(Tweak T, Border Chip, Action? Depois = null); // liga o toggle ao chip "Aplicado" e avisa o grupo pai

    sealed class GrupoVisual
    {
        public GrupoAjustes Grupo { get; init; } = null!;
        public IReadOnlyList<Tweak> Tweaks { get; init; } = Array.Empty<Tweak>();
        public ToggleButton Switch { get; set; } = null!;
        public TextBlock Status { get; set; } = null!;
        public Border Chip { get; set; } = null!;
        public TextBlock ChipTexto { get; set; } = null!;
        public StackPanel Detalhes { get; set; } = null!;
        public Button VerAjustes { get; set; } = null!;
        public Border Envoltorio { get; set; } = null!;
        public bool Expandido { get; set; }
    }

    readonly List<GrupoVisual> _grupos = new();
    readonly PerfilHardware _perfil = PerfilHardware.Atual;

    public AjustesView()
    {
        InitializeComponent();
        // 416 tweaks organizados em 40 grupos (~90% menos itens): cada linha é um grupo com um único
        // toggle que liga/desliga o conjunto; os itens individuais ficam em "Ver ajustes (N)".
        // Adaptado ao hardware: só mostra tweaks universais + os do fabricante de CPU/GPU presente.
        foreach (var secao in RequisitosHardware.FiltrarGrupos(_perfil).GroupBy(x => x.Grupo.Secao))
        {
            var linhas = new StackPanel();
            foreach (var gf in secao)
            {
                var gv = MontarGrupo(gf.Grupo, gf.Tweaks);
                gv.Envoltorio.BorderThickness = new Thickness(0, linhas.Children.Count == 0 ? 0 : 1, 0, 0);
                _grupos.Add(gv);
                linhas.Children.Add(gv.Envoltorio);
            }
            Lista.Children.Add(new TextBlock { Text = secao.Key, Style = SectionStyle });
            Lista.Children.Add(new Border { Style = CardStyle, Padding = new Thickness(18, 4, 18, 4), Margin = new Thickness(0, 0, 0, 24), Child = linhas });
        }
        // Rede por adaptador (dinâmica): 5 tweaks por interface, valores do original, reversíveis.
        Lista.Children.Add(new TextBlock { Text = "Rede por adaptador", Style = SectionStyle });
        Lista.Children.Add(CartaoRede());
        // Rede global (TCP): autotuning normal + CTCP, valores do original (netsh), reversível.
        Lista.Children.Add(new TextBlock { Text = "Rede global (TCP)", Style = SectionStyle });
        Lista.Children.Add(CartaoRedeGlobal());
        // Memória do sistema (MMAgent: Compressão de memória + Application PreLaunch) — reversível.
        Lista.Children.Add(new TextBlock { Text = "Memória do sistema (MMAgent)", Style = SectionStyle });
        Lista.Children.Add(CartaoMmAgent());
        // Offloads e economia de energia da placa de rede (NetAdapter cmdlets) — reversível.
        Lista.Children.Add(new TextBlock { Text = "Rede avançada: offloads e economia do adaptador", Style = SectionStyle });
        Lista.Children.Add(CartaoOffloadsRede());
        Lista.Children.Add(new TextBlock { Text = "Rede avançada: perfil TCP Internet e palavras-chave do adaptador", Style = SectionStyle });
        Lista.Children.Add(CartaoRedeAvancada());
        Lista.Children.Add(new TextBlock { Text = "Defender: privacidade (Set-MpPreference)", Style = SectionStyle });
        Lista.Children.Add(CartaoDefenderPrivacidade());
        // Sevenzin 2.0: grupos do original que rodam por scripts/serviços (embutidos no app; processos auxiliares ocultos).
        Lista.Children.Add(new TextBlock { Text = "Sevenzin 2.0 — avançado do original (embutido)", Style = SectionStyle });
        Lista.Children.Add(CartaoAvancadoOriginal());
        AtualizarContador();
    }

    Border CartaoAvancadoOriginal()
    {
        var sp = new StackPanel();
        sp.Children.Add(new TextBlock
        {
            Text = "Operações que o modo original do Sevenzin aplicava por scripts/serviços e que agora ficam embutidas no app (processos auxiliares ocultos, sem baixar programas externos). Exigem administrador; aplicar pede confirmação.",
            Foreground = Muted, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 6),
        });

        sp.Children.Add(LinhaAvancadaOriginal(
            "Serviços do original (49)",
            "Desativa 49 serviços não essenciais (sc config start= disabled) e a tarefa UCPD velocity; salva o Start atual em JSON local para restaurar.",
            () => "Estado: " + (ServicosOriginais.Aplicado() ? "aplicado (serviços da amostra com Start=4)" : "não aplicado"),
            new (string, Func<ResultadoOtimizacaoSistema>, string?, MessageBoxImage)[]
            {
                ("Aplicar", () => ServicosOriginais.Aplicar(),
                 "Aplicar o grupo Serviços do original?\n\n• 49 serviços existentes serão configurados como desativados (sc config start= disabled)\n• A tarefa agendada 'UCPD velocity' será desativada\n• O Start atual de cada serviço fica salvo para restauração\n\nExige administrador. Reversível por 'Restaurar'.", MessageBoxImage.Warning),
                ("Restaurar", () => ServicosOriginais.Restaurar(), null, MessageBoxImage.Information),
            }));

        sp.Children.Add(LinhaAvancadaOriginal(
            "Tarefas agendadas do original (71)",
            "Desativa 71 tarefas do Task Scheduler via Schedule.Service (PowerShell oculto) e guarda as que estavam ativas para restaurar.",
            () => "Estado: " + (TarefasAgendadasOriginais.Aplicado() ? "aplicado (71 tarefas desativadas com snapshot)" : "não aplicado"),
            new (string, Func<ResultadoOtimizacaoSistema>, string?, MessageBoxImage)[]
            {
                ("Desativar 71 tarefas", () => TarefasAgendadasOriginais.Aplicar(),
                 "Desativar as 71 tarefas agendadas do original?\n\n• Tarefas de telemetria, manutenção e diagnóstico do Task Scheduler serão desativadas\n• As que estavam ativas antes ficam salvas no snapshot para restauração\n\nExige administrador. Reversível por 'Restaurar'.", MessageBoxImage.Warning),
                ("Restaurar", () => TarefasAgendadasOriginais.Restaurar(), null, MessageBoxImage.Information),
            }));

        sp.Children.Add(LinhaAvancadaOriginal(
            "Debloat de apps do original (44)",
            "Remove 44 apps pré-instalados (pacotes provisionados e de todos os usuários) via PowerShell oculto. Não usa MinSudo nem baixa programas externos.",
            () => "Ação irreversível: apps removidos podem ser reinstalados pela Microsoft Store.",
            new (string, Func<ResultadoOtimizacaoSistema>, string?, MessageBoxImage)[]
            {
                ("Desinstalar 44 apps", () => DebloatAppxOriginal.Executar(),
                 "Remover os 44 apps pré-instalados do original?\n\n• Remove pacotes provisionados e instalados de todos os usuários (Bing, Copilot, Cortana, Office UWP, Teams, Spotify, Disney+ etc.)\n• Não é possível restaurar automaticamente (dá para reinstalar pela Microsoft Store)\n\nExige administrador.", MessageBoxImage.Warning),
            }));

        sp.Children.Add(LinhaAvancadaOriginal(
            "Windows Defender completo (original)",
            "Modo Seguro (11 valores de política), Modo Agressivo (políticas, 16 serviços Start=4, tarefas, SmartScreen e persistência) e Restauração completa ao padrão do Windows.",
            () => { var (ap, modo) = DefenderOriginal.Estado(); return "Estado: " + (ap ? $"aplicado ({modo})" : "não aplicado"); },
            new (string, Func<ResultadoOtimizacaoSistema>, string?, MessageBoxImage)[]
            {
                ("Modo seguro", () => DefenderOriginal.AplicarSeguro(),
                 "Aplicar o Win Defender (Seguro) do original?\n\n• 11 valores de política/reputação (relatórios, amostras, SmartScreen de instalação, systray, autologgers)\n• Não desliga serviços do Defender\n\nExige administrador. Reversível por 'Restaurar'.", MessageBoxImage.Warning),
                ("Modo agressivo", () => DefenderOriginal.AplicarAgressivo(),
                 "Aplicar o Win Defender (Agressivo) do original?\n\n• DESLIGA o Defender: 16 serviços Start=4, políticas anti-spyware, proteção em tempo real, SmartScreen, IFEO, tarefas e tarefa de persistência no boot\n• CRÍTICO — reduz muito a proteção; reinicie para efeito completo\n\nExige administrador. Reversível por 'Restaurar'.", MessageBoxImage.Warning),
                ("Restaurar", () => DefenderOriginal.Restaurar(), null, MessageBoxImage.Information),
            }));

        sp.Children.Add(LinhaAvancadaOriginal(
            "USB Power Management (original)",
            "Zera EnhancedPowerManagementEnabled e AllowIdleIrpInD3/EnableSelectiveSuspend/SelectiveSuspendEnabled/SelectiveSuspendOn em cada dispositivo USB, com backup dos valores originais.",
            () => "Estado: " + (UsbPowerOriginal.Aplicado() ? "aplicado" : "não aplicado"),
            new (string, Func<ResultadoOtimizacaoSistema>, string?, MessageBoxImage)[]
            {
                ("Aplicar", () => UsbPowerOriginal.Aplicar(),
                 "Aplicar o USB Power do original?\n\n• Zera os valores de gerenciamento de energia dos dispositivos USB em Enum\\USB\n• Impede que periféricos entrem em baixa energia (mais responsivos; consome mais energia)\n• O valor original de cada dispositivo fica salvo para restauração\n\nExige administrador.", MessageBoxImage.Warning),
                ("Restaurar", () => UsbPowerOriginal.Restaurar(), null, MessageBoxImage.Information),
            }));

        sp.Children.Add(LinhaAvancadaOriginal(
            "MSI/IRQ Features (original)",
            "Ativa MSI (MSISupported=1) e zera DevicePolicy/DevicePriority/MessageNumberLimit em GPU dedicada (NVIDIA/AMD), controladores USB e áudio PCI. Backup JSON dos valores originais; reversível.",
            () => "Estado: " + (MsiIrqOriginal.Aplicado() ? "aplicado" : "não aplicado"),
            new (string, Func<ResultadoOtimizacaoSistema>, string?, MessageBoxImage)[]
            {
                ("Aplicar", () => MsiIrqOriginal.Aplicar(),
                 "Aplicar o MSI/IRQ Features do original?\n\n• Ativa o modo MSI (MSISupported=1) na GPU dedicada, controladores USB e áudio PCI\n• Remove MessageNumberLimit e DevicePriority e define DevicePolicy=0\n• O valor original de cada dispositivo fica salvo em backup JSON para restauração\n\nExige administrador; reinicie para efeito completo. Reversível por 'Restaurar'.", MessageBoxImage.Warning),
                ("Restaurar", () => MsiIrqOriginal.Restaurar(), null, MessageBoxImage.Information),
            }));

        sp.Children.Add(LinhaWin32Original());
        return new Border { Style = CardStyle, Padding = new Thickness(18, 4, 18, 4), Margin = new Thickness(0, 0, 0, 24), Child = sp };
    }

    Border LinhaWin32Original()
    {
        var status = new TextBlock { Foreground = Secondary, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) };
        void AtualizarStatus()
        {
            try
            {
                var v = Win32PrioridadeOriginal.LerAtual();
                status.Text = v is null ? "Estado: valor não definido no registro" : $"Estado: 0x{v.Value:X} ({v.Value})";
            }
            catch (Exception ex) { status.Text = ex.Message; }
        }
        AtualizarStatus();

        var left = new StackPanel { Margin = new Thickness(0, 0, 16, 0) };
        left.Children.Add(new TextBlock { Text = "Win32 priority — 5 presets do original", FontSize = 14, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap });
        left.Children.Add(new TextBlock
        {
            Text = "Win32PrioritySeparation: 0x1A (26), 0x2A (42), 0x26 (38), 0x28 (40) e 0xFFFF311. Exige administrador; cada preset salva o valor anterior (reversível).",
            Foreground = Muted, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0),
        });
        left.Children.Add(status);

        var botoes = new WrapPanel { VerticalAlignment = VerticalAlignment.Center, MaxWidth = 330 };
        foreach (var preset in Win32PrioridadeOriginal.Presets)
        {
            var p = preset;
            var b = new Button
            {
                Style = (Style)Application.Current.Resources["SecondaryButton"], Content = p.Rotulo,
                Padding = new Thickness(10, 6, 10, 6), Margin = new Thickness(0, 0, 8, 6),
            };
            System.Windows.Automation.AutomationProperties.SetName(b, $"Win32 priority preset {p.Rotulo}");
            b.Click += async (_, _) =>
            {
                if (!Elevacao.EhAdmin())
                {
                    if (MessageBox.Show("Alterar Win32PrioritySeparation exige administrador.\n\nReabrir o SevenzinTwks como administrador?",
                            "Elevação", MessageBoxButton.OKCancel, MessageBoxImage.Information) == MessageBoxResult.OK)
                        Elevacao.ReabrirComoAdmin();
                    return;
                }
                var tw = Win32PrioridadeOriginal.ObterTweak(p);
                if (MessageBox.Show($"Definir Win32PrioritySeparation = 0x{p.Valor:X} (preset {p.Rotulo})?\n\nReversível: o valor anterior fica salvo. Requer reinício para efeito completo.",
                        $"Confirmação — Win32 priority {p.Rotulo}", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
                b.IsEnabled = false;
                RecuperacaoFalhaStore.Padrao.DefinirOperacaoEmCurso($"Win32 priority {p.Rotulo}");
                try
                {
                    await Task.Run(() => _motor.Aplicar(tw));
                    foreach (var gv in _grupos)
                        if (gv.Tweaks.Any(t => t.Id == tw.Id)) AtualizarGrupo(gv);
                    AtualizarContador();
                    AtualizarStatus();
                    var ok = _motor.Aplicado(tw);
                    NotificacoesStore.Padrao.Adicionar("Ajustes", $"Win32 priority {p.Rotulo}", ok ? "Preset aplicado." : "Não confirmado no registro.");
                    Toasts.Mostrar(this, ok ? TipoToast.Sucesso : TipoToast.Aviso, $"Win32 priority {p.Rotulo}",
                        ok ? $"Win32PrioritySeparation = 0x{p.Valor:X}." : "Não foi possível confirmar o valor no registro.");
                }
                catch (Exception ex)
                {
                    AtualizarStatus();
                    Toasts.Mostrar(this, TipoToast.Erro, $"Win32 priority {p.Rotulo}", ex.Message);
                }
                finally
                {
                    RecuperacaoFalhaStore.Padrao.DefinirOperacaoEmCurso(null);
                    b.IsEnabled = true;
                }
            };
            botoes.Children.Add(b);
        }

        var linha = new Grid { Margin = new Thickness(0, 8, 0, 8) };
        linha.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        linha.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(left, 0);
        Grid.SetColumn(botoes, 1);
        linha.Children.Add(left);
        linha.Children.Add(botoes);
        return new Border
        {
            Child = linha, BorderBrush = (Brush)Application.Current.Resources["BorderDefaultBrush"],
            BorderThickness = new Thickness(0, 1, 0, 0), Padding = new Thickness(0, 4, 0, 4),
        };
    }

    Border LinhaAvancadaOriginal(string titulo, string descricao, Func<string> estado,
        params (string Rotulo, Func<ResultadoOtimizacaoSistema> Acao, string? Confirmacao, MessageBoxImage Icone)[] acoes)
    {
        var status = new TextBlock { Foreground = Secondary, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) };
        void AtualizarStatus() { try { status.Text = estado(); } catch (Exception ex) { status.Text = ex.Message; } }
        AtualizarStatus();

        var left = new StackPanel { Margin = new Thickness(0, 0, 16, 0) };
        left.Children.Add(new TextBlock { Text = titulo, FontSize = 14, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap });
        left.Children.Add(new TextBlock { Text = descricao, Foreground = Muted, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) });
        left.Children.Add(status);

        var botoes = new WrapPanel { VerticalAlignment = VerticalAlignment.Center, MaxWidth = 330 };
        foreach (var (rotulo, acao, confirmacao, icone) in acoes)
        {
            var b = new Button
            {
                Style = (Style)Application.Current.Resources[confirmacao is not null ? "PrimaryButton" : "SecondaryButton"],
                Content = rotulo, Padding = new Thickness(12, 7, 12, 7), Margin = new Thickness(0, 0, 8, 6),
            };
            System.Windows.Automation.AutomationProperties.SetName(b, $"{rotulo}: {titulo}");
            b.Click += async (_, _) =>
            {
                if (!Elevacao.EhAdmin())
                {
                    if (MessageBox.Show($"'{titulo}' exige administrador.\n\nReabrir o SevenzinTwks como administrador?",
                            "Elevação", MessageBoxButton.OKCancel, MessageBoxImage.Information) == MessageBoxResult.OK)
                        Elevacao.ReabrirComoAdmin();
                    return;
                }
                if (confirmacao is not null &&
                    MessageBox.Show(confirmacao, $"Confirmação — {titulo}", MessageBoxButton.YesNo, icone) != MessageBoxResult.Yes)
                    return;
                b.IsEnabled = false;
                RecuperacaoFalhaStore.Padrao.DefinirOperacaoEmCurso($"{titulo}: {rotulo}");
                try
                {
                    var r = await Task.Run(acao);
                    AtualizarStatus();
                    NotificacoesStore.Padrao.Adicionar("Ajustes", $"{titulo} — {rotulo}", r.Mensagem);
                    Toasts.Mostrar(this, r.Ok ? TipoToast.Sucesso : TipoToast.Erro, $"{titulo}: {rotulo}", r.Mensagem);
                }
                catch (Exception ex)
                {
                    AtualizarStatus();
                    NotificacoesStore.Padrao.Adicionar("Ajustes", $"{titulo} — {rotulo} (erro)", ex.Message);
                    Toasts.Mostrar(this, TipoToast.Erro, $"{titulo}: {rotulo}", ex.Message);
                }
                finally
                {
                    RecuperacaoFalhaStore.Padrao.DefinirOperacaoEmCurso(null);
                    b.IsEnabled = true;
                }
            };
            botoes.Children.Add(b);
        }

        var linha = new Grid { Margin = new Thickness(0, 8, 0, 8) };
        linha.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        linha.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(left, 0);
        Grid.SetColumn(botoes, 1);
        linha.Children.Add(left);
        linha.Children.Add(botoes);
        return new Border
        {
            Child = linha, BorderBrush = (Brush)Application.Current.Resources["BorderDefaultBrush"],
            BorderThickness = new Thickness(0, 1, 0, 0), Padding = new Thickness(0, 4, 0, 4),
        };
    }

    GrupoVisual MontarGrupo(GrupoAjustes grupo, IReadOnlyList<Tweak> tweaks)
    {
        var gv = new GrupoVisual { Grupo = grupo, Tweaks = tweaks };

        var left = new StackPanel { Margin = new Thickness(0, 0, 16, 0) };
        left.Children.Add(new TextBlock { Text = grupo.Titulo, FontSize = 14, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap });
        left.Children.Add(new TextBlock { Text = grupo.Descricao, Foreground = Muted, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) });

        var status = new TextBlock { Foreground = Secondary, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) };
        left.Children.Add(status);
        gv.Status = status;

        var chipTexto = new TextBlock { Text = "Aplicado", Foreground = Success, FontSize = 12, VerticalAlignment = VerticalAlignment.Center };
        var desfazer = new Button
        {
            Content = "Desfazer", Style = (Style)Application.Current.Resources["LinkButton"], Foreground = Secondary,
            Margin = new Thickness(6, 0, 0, 0), Padding = new Thickness(4, 2, 4, 2), VerticalAlignment = VerticalAlignment.Center,
        };
        System.Windows.Automation.AutomationProperties.SetName(desfazer, $"Desfazer grupo {grupo.Titulo}");
        desfazer.Click += (_, _) => DesfazerGrupo(gv);
        var chipSp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        chipSp.Children.Add(chipTexto);
        chipSp.Children.Add(desfazer);
        var chip = new Border { Margin = new Thickness(0, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center, Child = chipSp };
        gv.Chip = chip;
        gv.ChipTexto = chipTexto;

        var sw = new ToggleButton { Style = Switch, VerticalAlignment = VerticalAlignment.Center };
        System.Windows.Automation.AutomationProperties.SetName(sw, $"Ativar grupo {grupo.Titulo}");
        sw.Tag = gv;
        sw.Click += GrupoToggle_Click;
        gv.Switch = sw;

        var direita = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        direita.Children.Add(chip);
        direita.Children.Add(sw);

        var linha = new Grid { Margin = new Thickness(0, 8, 0, 2) };
        linha.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        linha.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(left, 0);
        Grid.SetColumn(direita, 1);
        linha.Children.Add(left);
        linha.Children.Add(direita);

        var detalhes = new StackPanel { Visibility = Visibility.Collapsed, Margin = new Thickness(0, 0, 0, 6) };
        gv.Detalhes = detalhes;
        bool primeiro = true;
        foreach (var t in tweaks)
        {
            detalhes.Children.Add(new Border
            {
                Child = LinhaTweak(t, gv),
                Tag = TextoBuscaTweak(t),
                BorderBrush = (Brush)Application.Current.Resources["BorderDefaultBrush"],
                BorderThickness = new Thickness(0, primeiro ? 0 : 1, 0, 0),
                Padding = new Thickness(0, 0, 0, 0),
            });
            primeiro = false;
        }

        var ver = new Button
        {
            Style = (Style)Application.Current.Resources["LinkButton"], Content = $"Ver ajustes ({tweaks.Count})",
            Foreground = Secondary, HorizontalAlignment = HorizontalAlignment.Left, Padding = new Thickness(0, 4, 0, 2), Margin = new Thickness(0, 4, 0, 0),
        };
        System.Windows.Automation.AutomationProperties.SetName(ver, $"Ver ajustes do grupo {grupo.Titulo}");
        ver.Click += (_, _) =>
        {
            gv.Expandido = !gv.Expandido;
            detalhes.Visibility = gv.Expandido ? Visibility.Visible : Visibility.Collapsed;
            ver.Content = gv.Expandido ? $"Ocultar ajustes ({tweaks.Count})" : $"Ver ajustes ({tweaks.Count})";
        };
        gv.VerAjustes = ver;
        left.Children.Add(ver);

        var corpo = new StackPanel();
        corpo.Children.Add(linha);
        corpo.Children.Add(detalhes);
        gv.Envoltorio = new Border
        {
            Child = corpo, Tag = TextoBuscaGrupo(grupo, tweaks),
            BorderBrush = (Brush)Application.Current.Resources["BorderDefaultBrush"],
            BorderThickness = new Thickness(0, 1, 0, 0), Padding = new Thickness(0, 4, 0, 4),
        };

        AtualizarGrupo(gv);
        return gv;
    }

    static string TextoBuscaTweak(Tweak t) => $"{t.Nome} {t.Descricao} {t.Categoria} {t.Id}";

    static string TextoBuscaGrupo(GrupoAjustes g, IReadOnlyList<Tweak> tweaks) =>
        $"{g.Titulo} {g.Descricao} {g.Secao} " + string.Join(" ", tweaks.Select(TextoBuscaTweak));

    static string NivelRisco(string risco)
    {
        var i = risco.IndexOf('—');
        if (i < 0) i = risco.IndexOf(" - ", StringComparison.Ordinal);
        return (i > 0 ? risco[..i] : risco).Trim();
    }

    static string MontarResumoRiscos(IEnumerable<Tweak> itens)
    {
        var linhas = itens.Where(t => t.ExigeConfirmacao)
            .GroupBy(t => (t.Nome, Nivel: NivelRisco(t.Risco)))
            .Select(g => $"• {g.Key.Nome}{(g.Count() > 1 ? $" (×{g.Count()})" : "")} — {g.Key.Nivel}")
            .ToList();
        if (linhas.Count == 0) return "";
        return linhas.Count <= 8 ? string.Join("\n", linhas)
            : string.Join("\n", linhas.Take(8)) + $"\n• … e mais {linhas.Count - 8} item(ns) de risco (veja \"Ver ajustes\").";
    }

    static string DetalheProblemas(ResultadoGrupo r)
    {
        var partes = new List<string>();
        if (r.Bloqueados.Count > 0)
            partes.Add($"Bloqueados pelo Windows ({r.Bloqueados.Count}): {string.Join(", ", r.Bloqueados.Take(5))}{(r.Bloqueados.Count > 5 ? "…" : "")}");
        if (r.Erros.Count > 0)
            partes.Add($"Erros ({r.Erros.Count}): {string.Join("; ", r.Erros.Take(2))}");
        return partes.Count == 0 ? "" : " " + string.Join(" · ", partes) + ".";
    }

    void AtualizarGrupo(GrupoVisual gv)
    {
        int total = gv.Tweaks.Count;
        int ativos = gv.Tweaks.Count(_motor.Aplicado);
        bool todos = ativos == total, algum = ativos > 0;
        gv.Switch.IsChecked = todos;
        gv.Status.Text = todos
            ? $"Todos os {total} ajustes do grupo estão ativos"
            : algum ? $"Parcial · {ativos} de {total} ajustes ativos"
            : $"{total} ajustes no grupo · nenhum ativo";
        gv.Status.Foreground = todos ? Success : Secondary;
        gv.Chip.Visibility = algum ? Visibility.Visible : Visibility.Collapsed;
        gv.ChipTexto.Text = todos ? "Aplicado" : "Parcial";
        gv.ChipTexto.Foreground = todos ? Success : Secondary;
    }

    void GrupoToggle_Click(object sender, RoutedEventArgs e)
    {
        var sw = (ToggleButton)sender;
        var gv = (GrupoVisual)sw.Tag;
        // ToggleButton já inverteu IsChecked; decidimos pela leitura real: se estava completo, desfaz tudo.
        bool estavaCompleto = gv.Tweaks.All(t => _motor.Aplicado(t));
        if (estavaCompleto)
        {
            DesfazerGrupo(gv);
            return;
        }
        AtualizarGrupo(gv); // garante leitura real antes de aplicar
        var faltam = gv.Tweaks.Where(t => !_motor.Aplicado(t)).ToList();
        if (faltam.Count == 0) return;

        if (faltam.Any(t => t.ExigeAdmin) && !Elevacao.EhAdmin())
        {
            if (MessageBox.Show("Este grupo inclui ajustes de máquina (HKLM) e exige administrador.\n\nReabrir o SevenzinTwks como administrador?",
                    "Elevação", MessageBoxButton.OKCancel, MessageBoxImage.Information) == MessageBoxResult.OK)
                Elevacao.ReabrirComoAdmin();
            return;
        }

        var riscos = MontarResumoRiscos(faltam);
        var msg = $"Aplicar o grupo \"{gv.Grupo.Titulo}\"?\n\n{gv.Grupo.Descricao}\n\n• {faltam.Count} de {gv.Tweaks.Count} ajustes serão aplicados agora.";
        if (riscos.Length > 0)
            msg += $"\n\nATENÇÃO — itens de risco neste grupo:\n{riscos}\n\nEles pedem confirmação explícita; você pode desfazer depois (o valor anterior fica salvo). Aplicar mesmo assim?";
        else
            msg += "\n\nCada ajuste salva o valor anterior e o grupo pode ser desfeito depois. Aplicar?";
        if (MessageBox.Show(msg, riscos.Length > 0 ? "Confirmação — grupo com itens de risco" : $"Confirmação — {gv.Grupo.Titulo}",
                MessageBoxButton.YesNo, riscos.Length > 0 ? MessageBoxImage.Warning : MessageBoxImage.Question) != MessageBoxResult.Yes)
        {
            AtualizarGrupo(gv);
            return;
        }

        ResultadoGrupo r;
        RecuperacaoFalhaStore.Padrao.DefinirOperacaoEmCurso($"Grupo: {gv.Grupo.Titulo}");
        try { r = OperacaoGrupo.Aplicar(_motor, faltam); }
        catch (Exception ex) { r = new(0, Array.Empty<string>(), new[] { ex.Message }); }
        finally { RecuperacaoFalhaStore.Padrao.DefinirOperacaoEmCurso(null); }

        AtualizarGrupo(gv);
        AtualizarContador();
        int ativos = gv.Tweaks.Count(_motor.Aplicado);
        var detalhe = $"{gv.Grupo.Titulo}: {ativos} de {gv.Tweaks.Count} ajustes ativos." + DetalheProblemas(r);
        if (r.TudoOk && ativos == gv.Tweaks.Count)
        {
            NotificacoesStore.Padrao.Adicionar("Ajustes", $"Grupo '{gv.Grupo.Titulo}' aplicado", detalhe);
            Toasts.Mostrar(this, TipoToast.Sucesso, "Grupo aplicado", detalhe);
        }
        else
        {
            NotificacoesStore.Padrao.Adicionar("Ajustes", $"Grupo '{gv.Grupo.Titulo}' aplicado parcialmente", detalhe);
            Toasts.Mostrar(this, r.Erros.Count > 0 ? TipoToast.Erro : TipoToast.Aviso, "Grupo aplicado parcialmente", detalhe);
        }
    }

    void DesfazerGrupo(GrupoVisual gv)
    {
        var alvos = gv.Tweaks.Where(t => _motor.Aplicado(t) || _motor.TemBackup(t.Id)).ToList();
        if (alvos.Count == 0)
        {
            AtualizarGrupo(gv);
            AtualizarContador();
            return;
        }
        if (alvos.Any(t => t.ExigeAdmin) && !Elevacao.EhAdmin())
        {
            AtualizarGrupo(gv); // devolve o toggle ao estado real enquanto o prompt não é aceito
            if (MessageBox.Show("Restaurar este grupo exige administrador.\n\nReabrir o SevenzinTwks como administrador?",
                    "Elevação", MessageBoxButton.OKCancel, MessageBoxImage.Information) == MessageBoxResult.OK)
                Elevacao.ReabrirComoAdmin();
            return;
        }

        ResultadoGrupo r;
        RecuperacaoFalhaStore.Padrao.DefinirOperacaoEmCurso($"Grupo: {gv.Grupo.Titulo}");
        try { r = OperacaoGrupo.Desfazer(_motor, alvos); }
        catch (Exception ex) { r = new(0, Array.Empty<string>(), new[] { ex.Message }); }
        finally { RecuperacaoFalhaStore.Padrao.DefinirOperacaoEmCurso(null); }

        AtualizarGrupo(gv);
        AtualizarContador();
        int restantes = gv.Tweaks.Count(_motor.Aplicado);
        var detalhe = $"{gv.Grupo.Titulo}: {restantes} de {gv.Tweaks.Count} ajustes ativos." + DetalheProblemas(r);
        if (r.TudoOk && restantes == 0)
        {
            NotificacoesStore.Padrao.Adicionar("Ajustes", $"Grupo '{gv.Grupo.Titulo}' desfeito", detalhe);
            Toasts.Mostrar(this, TipoToast.Sucesso, "Grupo restaurado", detalhe);
        }
        else
        {
            NotificacoesStore.Padrao.Adicionar("Ajustes", $"Grupo '{gv.Grupo.Titulo}' restaurado parcialmente", detalhe);
            Toasts.Mostrar(this, r.Erros.Count > 0 ? TipoToast.Erro : TipoToast.Aviso, "Grupo restaurado parcialmente", detalhe);
        }
    }

    Border CartaoRedeAvancada()
    {
        var sp = new StackPanel();
        sp.Children.Add(new TextBlock
        {
            Text = "Comandos literais do modo original (Sevenzin): perfil TCP 'internet' (Set-NetTCPSetting -MinRto 300 -ScalingHeuristics disabled), palavras-chave avançadas do 1º adaptador físico (RSS, InterruptModeration, FlowControl, RscIPv4/6, UdpRsc, EEE, JumboPacket=1514) e offloads/QoS/bindings (Disable-NetAdapter*). Exige administrador; reversível. Desligar bindings ms_msclient/ms_server pode interromper compartilhamento de arquivos.",
            Foreground = Muted, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8),
        });
        var botoes = new WrapPanel();
        var aplicar = new Button { Style = (Style)Application.Current.Resources["PrimaryButton"], Content = "Aplicar rede avançada (Internet + keywords + bindings)", Padding = new Thickness(12, 7, 12, 7), Margin = new Thickness(0, 0, 8, 6) };
        aplicar.Click += async (_, _) =>
        {
            if (!Elevacao.EhAdmin()) { if (MessageBox.Show("Aplicar os comandos de rede exige administrador.\n\nReabrir como administrador?", "Elevação", MessageBoxButton.OKCancel, MessageBoxImage.Information) == MessageBoxResult.OK) Elevacao.ReabrirComoAdmin(); return; }
            if (MessageBox.Show("Aplicar o grupo de rede avançada do original?\n\n• Set-NetTCPSetting internet: MinRto 300 e ScalingHeuristics disabled\n• Set-NetAdapterAdvancedProperty: RSS/InterruptModeration/FlowControl/RscIPv4/RscIPv6/UdpRsc/EEE = 0, JumboPacket = 1514\n• Disable-NetAdapter* e 14 bindings ms_*\n\nReversível pelos botões de restaurar.", "Confirmação — Rede avançada", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            var res = await Task.Run(() => (OtimizacoesSistema.AplicarTcpInternet(), OtimizacoesSistema.AplicarKeywordsAdaptador(), OtimizacoesSistema.DesativarRedeAvancadaOriginal()));
            var ok = res.Item1.Ok && res.Item2.Ok && res.Item3.Ok;
            if (ok) NotificacoesStore.Padrao.Adicionar("Rede", "Rede avançada aplicada", "Set-NetTCPSetting + keywords + bindings do original.");
            Toasts.Mostrar(this, ok ? TipoToast.Sucesso : TipoToast.Erro, ok ? "Rede avançada aplicada" : "Falha parcial na rede avançada", $"{res.Item1.Mensagem} {res.Item2.Mensagem} {res.Item3.Mensagem}");
        };
        var restaurar = new Button { Style = (Style)Application.Current.Resources["SecondaryButton"], Content = "Restaurar rede avançada", Padding = new Thickness(12, 7, 12, 7), Margin = new Thickness(0, 0, 8, 6) };
        restaurar.Click += async (_, _) =>
        {
            if (!Elevacao.EhAdmin()) { MessageBox.Show("Execute como administrador para restaurar.", "Elevação", MessageBoxButton.OK, MessageBoxImage.Information); return; }
            var res = await Task.Run(() => (OtimizacoesSistema.RestaurarTcpInternet(), OtimizacoesSistema.RestaurarKeywordsAdaptador(), OtimizacoesSistema.RestaurarRedeAvancadaOriginal()));
            var ok = res.Item1.Ok && res.Item2.Ok && res.Item3.Ok;
            Toasts.Mostrar(this, ok ? TipoToast.Sucesso : TipoToast.Erro, ok ? "Rede avançada restaurada" : "Falha ao restaurar", $"{res.Item1.Mensagem} {res.Item2.Mensagem} {res.Item3.Mensagem}");
        };
        botoes.Children.Add(aplicar); botoes.Children.Add(restaurar);
        sp.Children.Add(botoes);
        return new Border { Style = CardStyle, Margin = new Thickness(0, 0, 0, 20), Child = sp };
    }

    Border CartaoDefenderPrivacidade()
    {
        var sp = new StackPanel();
        sp.Children.Add(new TextBlock
        {
            Text = "Valores literais do original via Set-MpPreference: SubmitSamplesConsent=2 e MAPSReporting=0 (não desliga a proteção; exige administrador; reversível).",
            Foreground = Muted, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8),
        });
        var botoes = new WrapPanel();
        var aplicar = new Button { Style = (Style)Application.Current.Resources["PrimaryButton"], Content = "Aplicar privacidade Defender", Padding = new Thickness(12, 7, 12, 7), Margin = new Thickness(0, 0, 8, 6) };
        aplicar.Click += async (_, _) =>
        {
            if (!Elevacao.EhAdmin()) { if (MessageBox.Show("Alterar o Defender exige administrador.\n\nReabrir como administrador?", "Elevação", MessageBoxButton.OKCancel, MessageBoxImage.Information) == MessageBoxResult.OK) Elevacao.ReabrirComoAdmin(); return; }
            if (MessageBox.Show("Aplicar Set-MpPreference do original?\n\n• -SubmitSamplesConsent 2\n• -MAPSReporting 0\n\nReversível por 'Restaurar privacidade'.", "Confirmação — Defender", MessageBoxButton.YesNo, MessageBoxImage.Information) != MessageBoxResult.Yes) return;
            var r = await Task.Run(OtimizacoesSistema.AplicarDefenderPrivacidade);
            if (r.Ok) NotificacoesStore.Padrao.Adicionar("Proteção", "Privacidade Defender aplicada", r.Mensagem);
            Toasts.Mostrar(this, r.Ok ? TipoToast.Sucesso : TipoToast.Erro, "Defender privacidade", r.Mensagem);
        };
        var restaurar = new Button { Style = (Style)Application.Current.Resources["SecondaryButton"], Content = "Restaurar privacidade", Padding = new Thickness(12, 7, 12, 7), Margin = new Thickness(0, 0, 8, 6) };
        restaurar.Click += async (_, _) =>
        {
            if (!Elevacao.EhAdmin()) { MessageBox.Show("Execute como administrador para restaurar.", "Elevação", MessageBoxButton.OK, MessageBoxImage.Information); return; }
            var r = await Task.Run(OtimizacoesSistema.RestaurarDefenderPrivacidade);
            Toasts.Mostrar(this, r.Ok ? TipoToast.Sucesso : TipoToast.Erro, "Defender restaurado", r.Mensagem);
        };
        botoes.Children.Add(aplicar); botoes.Children.Add(restaurar);
        sp.Children.Add(botoes);
        return new Border { Style = CardStyle, Margin = new Thickness(0, 0, 0, 20), Child = sp };
    }

    Border CartaoMmAgent()
    {
        var sp = new StackPanel();
        sp.Children.Add(new TextBlock
        {
            Text = "Controle de Compressão de Memória e Application PreLaunch do Windows (MMAgent, comando literal em 03_comandos_sistema.txt). Em PCs com ≥16 GB de RAM pode reduzir micro-uso de CPU; em pouca RAM pode aumentar paginação em disco. Exige administrador e é reversível.",
            Foreground = Muted, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8),
        });
        var status = new TextBlock { Text = "Lendo estado do MMAgent…", Foreground = Secondary, FontSize = 12, TextWrapping = TextWrapping.Wrap };
        sp.Children.Add(status);

        async Task AtualizarAsync()
        {
            var est = await Task.Run(OtimizacoesSistema.LerMmAgent);
            string S(bool? b) => b switch { true => "Ligado", false => "Desligado", _ => "—" };
            status.Text = $"Estado atual: Compressão de memória {S(est.CompressaoMemoria)} · Application PreLaunch {S(est.PreLaunch)}.";
        }
        _ = AtualizarAsync();

        var botoes = new WrapPanel { Margin = new Thickness(0, 12, 0, 0) };
        var desativar = new Button { Style = (Style)Application.Current.Resources["PrimaryButton"], Content = "Desativar compressão e PreLaunch", Padding = new Thickness(12, 7, 12, 7), Margin = new Thickness(0, 0, 8, 6) };
        desativar.Click += async (_, _) =>
        {
            if (!Elevacao.EhAdmin())
            {
                if (MessageBox.Show("Alterar o MMAgent exige administrador.\n\nReabrir o Sevenzin como administrador?", "Elevação", MessageBoxButton.OKCancel, MessageBoxImage.Information) == MessageBoxResult.OK)
                    Elevacao.ReabrirComoAdmin();
                return;
            }
            if (MessageBox.Show("Desativar Compressão de Memória e Application PreLaunch do Windows?\n\nEfeito: libera ciclos de CPU usados na compactação de RAM, mas aumenta o uso direto de memória física.\nReversão: clique em 'Restaurar padrão do Windows'.",
                    "Confirmação — MMAgent", MessageBoxButton.YesNo, MessageBoxImage.Information) != MessageBoxResult.Yes) return;
            var r = await Task.Run(OtimizacoesSistema.DesativarMmAgent);
            await AtualizarAsync();
            if (r.Ok) NotificacoesStore.Padrao.Adicionar("Ajustes", "MMAgent desativado", r.Mensagem);
            Toasts.Mostrar(this, r.Ok ? TipoToast.Sucesso : TipoToast.Erro, r.Ok ? "MMAgent atualizado" : "Falha", r.Mensagem);
        };
        var restaurar = new Button { Style = (Style)Application.Current.Resources["SecondaryButton"], Content = "Restaurar padrão do Windows", Padding = new Thickness(12, 7, 12, 7), Margin = new Thickness(0, 0, 8, 6) };
        restaurar.Click += async (_, _) =>
        {
            if (!Elevacao.EhAdmin()) { MessageBox.Show("Execute como administrador para restaurar o MMAgent.", "Elevação", MessageBoxButton.OK, MessageBoxImage.Information); return; }
            var r = await Task.Run(OtimizacoesSistema.RestaurarMmAgent);
            await AtualizarAsync();
            if (r.Ok) NotificacoesStore.Padrao.Adicionar("Ajustes", "MMAgent restaurado", r.Mensagem);
            Toasts.Mostrar(this, r.Ok ? TipoToast.Sucesso : TipoToast.Erro, r.Ok ? "MMAgent restaurado" : "Falha", r.Mensagem);
        };
        botoes.Children.Add(desativar);
        botoes.Children.Add(restaurar);
        sp.Children.Add(botoes);
        return new Border { Style = CardStyle, Margin = new Thickness(0, 0, 0, 20), Child = sp };
    }

    Border CartaoOffloadsRede()
    {
        var sp = new StackPanel();
        sp.Children.Add(new TextBlock
        {
            Text = "Desativa offloads de pacote (LSO, RSC, Checksum, IPsec) e economia de energia no adaptador ativo (cmdlets literais do original). Pode reduzir variação de latência em jogos competitivos, mas eleva levemente o uso de CPU em downloads pesados. Reversível.",
            Foreground = Muted, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 10),
        });

        var combo = new ComboBox { Style = (Style)Application.Current.Resources["DarkCombo"], MinWidth = 240, Margin = new Thickness(0, 0, 8, 6) };
        async Task CarregarAdaptadoresAsync()
        {
            var nomes = await Task.Run(OtimizacoesSistema.ListarNomesAdaptadoresAtivos);
            combo.Items.Clear();
            foreach (var n in nomes) combo.Items.Add(n);
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        }
        _ = CarregarAdaptadoresAsync();

        var linha = new WrapPanel();
        linha.Children.Add(combo);
        var aplicar = new Button { Style = (Style)Application.Current.Resources["PrimaryButton"], Content = "Desativar offloads e economia", Padding = new Thickness(12, 7, 12, 7), Margin = new Thickness(0, 0, 8, 6) };
        aplicar.Click += async (_, _) =>
        {
            if (combo.SelectedItem is not string nome || !OtimizacoesSistema.NomeAdaptadorValido(nome))
            {
                Toasts.Mostrar(this, TipoToast.Aviso, "Adaptador ausente", "Selecione um adaptador de rede ativo.");
                return;
            }
            if (!Elevacao.EhAdmin())
            {
                if (MessageBox.Show("Alterar propriedades avançadas do adaptador exige administrador.\n\nReabrir como administrador?", "Elevação", MessageBoxButton.OKCancel, MessageBoxImage.Information) == MessageBoxResult.OK)
                    Elevacao.ReabrirComoAdmin();
                return;
            }
            if (MessageBox.Show($"Desativar LSO, RSC, Checksum/IPsec Offload e Economia de Energia no adaptador '{nome}'?\n\nA conexão pode reconectar por 1–2 segundos. Reversível clicando em 'Restaurar offloads'.",
                    "Confirmação — Offloads de Rede", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            var r = await Task.Run(() => OtimizacoesSistema.DesativarOffloadsRede(nome));
            if (r.Ok) NotificacoesStore.Padrao.Adicionar("Rede", $"Offloads desativados ({nome})", r.Mensagem);
            Toasts.Mostrar(this, r.Ok ? TipoToast.Sucesso : TipoToast.Erro, r.Ok ? "Offloads desativados" : "Falha", r.Mensagem);
        };
        var restaurar = new Button { Style = (Style)Application.Current.Resources["SecondaryButton"], Content = "Restaurar offloads", Padding = new Thickness(12, 7, 12, 7), Margin = new Thickness(0, 0, 8, 6) };
        restaurar.Click += async (_, _) =>
        {
            if (combo.SelectedItem is not string nome || !OtimizacoesSistema.NomeAdaptadorValido(nome)) return;
            if (!Elevacao.EhAdmin()) { MessageBox.Show("Execute como administrador para restaurar os offloads.", "Elevação", MessageBoxButton.OK, MessageBoxImage.Information); return; }
            var r = await Task.Run(() => OtimizacoesSistema.RestaurarOffloadsRede(nome));
            if (r.Ok) NotificacoesStore.Padrao.Adicionar("Rede", $"Offloads restaurados ({nome})", r.Mensagem);
            Toasts.Mostrar(this, r.Ok ? TipoToast.Sucesso : TipoToast.Erro, r.Ok ? "Offloads restaurados" : "Falha", r.Mensagem);
        };
        linha.Children.Add(aplicar);
        linha.Children.Add(restaurar);
        sp.Children.Add(linha);
        return new Border { Style = CardStyle, Margin = new Thickness(0, 0, 0, 20), Child = sp };
    }

    Border CartaoRedeGlobal()
    {
        var sp = new StackPanel();
        sp.Children.Add(new TextBlock
        {
            Text = "Ajustes GLOBAIS de TCP do original (netsh): autotuninglevel=normal e congestionprovider=ctcp. Exige administrador; reversível. Observação: CTCP é legado — o CUBIC (padrão atual do Windows) pode ser melhor em redes modernas.",
            Foreground = Muted, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8),
        });
        var status = new TextBlock { Foreground = Secondary, FontSize = 12, TextWrapping = TextWrapping.Wrap };
        void Atualizar()
        {
            var (at, cong) = RedeGlobal.EstadoAtual();
            status.Text = $"Estado atual: autotuning {(at ?? "?")} · congestionamento {(cong ?? "?")} · timestamps {(RedeGlobal.TimestampsAtual() ?? "?")}.";
        }
        Atualizar();
        sp.Children.Add(status);

        var botoes = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 12, 0, 0) };
        var aplicar = new Button { Style = (Style)Application.Current.Resources["PrimaryButton"], Content = "Aplicar (normal + CTCP)", Padding = new Thickness(12, 7, 12, 7), Margin = new Thickness(0, 0, 8, 0) };
        aplicar.Click += (_, _) =>
        {
            if (MessageBox.Show("Aplicar os ajustes globais de TCP do original (autotuning normal + congestion provider ctcp)?\n\nExige administrador e é reversível.",
                    "Confirmação — TCP global", MessageBoxButton.OKCancel, MessageBoxImage.Information) != MessageBoxResult.OK) return;
            var r = RedeGlobal.Aplicar();
            Atualizar();
            Toasts.Mostrar(this, r.Ok ? TipoToast.Sucesso : TipoToast.Erro, r.Ok ? "TCP global aplicado" : "Falha no TCP global", r.Mensagem);
        };
        var restaurar = new Button { Style = (Style)Application.Current.Resources["SecondaryButton"], Content = "Restaurar padrão", Padding = new Thickness(12, 7, 12, 7) };
        restaurar.Click += (_, _) =>
        {
            var r = RedeGlobal.Restaurar();
            Atualizar();
            Toasts.Mostrar(this, r.Ok ? TipoToast.Sucesso : TipoToast.Erro, r.Ok ? "TCP restaurado" : "Falha ao restaurar", r.Mensagem);
        };
        botoes.Children.Add(aplicar);
        botoes.Children.Add(restaurar);
        sp.Children.Add(botoes);
        return new Border { Style = CardStyle, Margin = new Thickness(0, 0, 0, 20), Child = sp };
    }

    Border CartaoRede()
    {
        var sp = new StackPanel();
        sp.Children.Add(new TextBlock
        {
            Text = "Ajustes de rede por adaptador (valores do original: ACK imediato, NoDelay, DelAck, NetBIOS off, DNS multicast off). Exige administrador; cada aplicação pede confirmação e tudo é desfazível.",
            Foreground = Muted, FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8),
        });
        var lista = new StackPanel();
        sp.Children.Add(lista);
        var atualizar = new Button { Style = (Style)Application.Current.Resources["SecondaryButton"], Content = "Atualizar adaptadores", HorizontalAlignment = HorizontalAlignment.Left, Padding = new Thickness(12, 7, 12, 7) };
        atualizar.Click += (_, _) => MontarRede(lista);
        sp.Children.Add(atualizar);
        MontarRede(lista);
        return new Border { Style = CardStyle, Margin = new Thickness(0, 0, 0, 20), Child = sp };
    }

    void MontarRede(StackPanel host)
    {
        host.Children.Clear();
        var interfaces = RedePorInterface.Listar();
        if (interfaces.Count == 0)
        {
            host.Children.Add(new TextBlock { Text = "Nenhum adaptador IP ativo.", Foreground = Muted, FontSize = 12, Margin = new Thickness(0, 6, 0, 0) });
            return;
        }
        foreach (var i in interfaces)
        {
            var tweaks = RedePorInterface.TweaksPara(i.Guid);
            int aplicados = tweaks.Count(_motor.Aplicado);

            var info = new StackPanel { Margin = new Thickness(0, 0, 16, 0), VerticalAlignment = VerticalAlignment.Center };
            info.Children.Add(new TextBlock { Text = i.Descricao, FontSize = 14, FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis });
            info.Children.Add(new TextBlock { Text = $"{aplicados} de {tweaks.Count} ajustes aplicados · reversível e auditado", Foreground = Muted, FontSize = 12, Margin = new Thickness(0, 2, 0, 0) });

            var botoes = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            var aplicar = new Button { Style = (Style)Application.Current.Resources["PrimaryButton"], Content = "Aplicar os 5", Margin = new Thickness(0, 0, 8, 0), Padding = new Thickness(12, 7, 12, 7) };
            aplicar.Click += (_, _) =>
            {
                if (MessageBox.Show($"Aplicar os 5 ajustes de rede no adaptador:\n\n{i.Descricao}\n\nRisco médio — meça A/B. O estado anterior fica salvo para desfazer.",
                        "Confirmação — rede por adaptador", MessageBoxButton.OKCancel, MessageBoxImage.Information) != MessageBoxResult.OK) return;
                try
                {
                    foreach (var t in tweaks) _motor.Aplicar(t);
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButton.OK, MessageBoxImage.Warning); }
                MontarRede(host);
            };
            var desfazer = new Button { Style = (Style)Application.Current.Resources["SecondaryButton"], Content = "Desfazer", Padding = new Thickness(12, 7, 12, 7) };
            desfazer.Click += (_, _) =>
            {
                try
                {
                    foreach (var t in tweaks) _motor.Desativar(t);
                    Toasts.Mostrar(this, TipoToast.Sucesso, "Rede restaurada", $"Ajustes desativados em {i.Descricao}.");
                }
                catch (Exception ex) { Toasts.Mostrar(this, TipoToast.Erro, "Falha ao restaurar rede", ex.Message); }
                MontarRede(host);
            };
            botoes.Children.Add(aplicar);
            botoes.Children.Add(desfazer);

            var linha = new Grid { Margin = new Thickness(0, 6, 0, 6) };
            linha.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            linha.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetColumn(info, 0);
            Grid.SetColumn(botoes, 1);
            linha.Children.Add(info);
            linha.Children.Add(botoes);
            host.Children.Add(linha);
        }
    }

    // Filtra as linhas pelo texto; seção sem resultado some com o título. Os cartões de rede/memória buscam pelo título.
    void Busca_Changed(object sender, TextChangedEventArgs e)
    {
        var termo = BuscaBox.Text.Trim();
        bool Bate(string s) => termo.Length == 0 || System.Globalization.CultureInfo.InvariantCulture.CompareInfo.IndexOf(s, termo,
            System.Globalization.CompareOptions.IgnoreCase | System.Globalization.CompareOptions.IgnoreNonSpace) >= 0;
        bool algum = false;
        for (int i = 0; i + 1 < Lista.Children.Count; i += 2)
        {
            var titulo = (TextBlock)Lista.Children[i];
            var cartao = (Border)Lista.Children[i + 1];
            bool visivel = false;
            if (cartao.Child is StackPanel sp && sp.Children.OfType<Border>().Where(b => b.Tag is string).ToList() is { Count: > 0 } linhas)
                foreach (var b in linhas)
                {
                    bool v = Bate((string)b.Tag);
                    b.Visibility = v ? Visibility.Visible : Visibility.Collapsed;
                    b.BorderThickness = new Thickness(0, v && visivel ? 1 : 0, 0, 0);
                    visivel |= v;
                }
            else visivel = Bate(titulo.Text);
            titulo.Visibility = cartao.Visibility = visivel ? Visibility.Visible : Visibility.Collapsed;
            algum |= visivel;
        }
        // Dentro dos grupos: filtra os ajustes individuais e abre o grupo quando o termo só casa com um item interno.
        foreach (var gv in _grupos)
        {
            bool casaTitulo = Bate($"{gv.Grupo.Titulo} {gv.Grupo.Descricao} {gv.Grupo.Secao}");
            bool casaInterno = gv.Tweaks.Any(t => Bate(TextoBuscaTweak(t)));
            if (termo.Length > 0 && !casaTitulo && casaInterno && !gv.Expandido)
            {
                gv.Expandido = true;
                gv.Detalhes.Visibility = Visibility.Visible;
                gv.VerAjustes.Content = $"Ocultar ajustes ({gv.Tweaks.Count})";
            }
            bool primeiroVisivel = true;
            foreach (var rb in gv.Detalhes.Children.OfType<Border>())
            {
                bool v = casaTitulo || Bate((string?)rb.Tag ?? "");
                rb.Visibility = v ? Visibility.Visible : Visibility.Collapsed;
                rb.BorderThickness = new Thickness(0, v && !primeiroVisivel ? 1 : 0, 0, 0);
                if (v) primeiroVisivel = false;
            }
        }
        SemResultado.Text = $"Nenhum ajuste corresponde a \"{termo}\".";
        SemResultado.Visibility = algum ? Visibility.Collapsed : Visibility.Visible;
    }

    UIElement LinhaTweak(Tweak t, GrupoVisual grupo)
    {
        var desc = t.ExigeAdmin ? t.Descricao + "  ·  requer administrador" : t.Descricao;
        if (t.ExigeConfirmacao) desc += $"  ·  risco: {t.Risco}";
        var g = LinhaBase(t.Nome, desc, out _);

        var sw = new ToggleButton { Style = Switch, VerticalAlignment = VerticalAlignment.Center, IsChecked = _motor.Aplicado(t) };
        System.Windows.Automation.AutomationProperties.SetName(sw, t.Nome);
        var chip = ChipAplicado(sw, t);
        sw.Tag = new LinhaRef(t, chip, () => AtualizarGrupo(grupo));
        sw.Click += Toggle_Click;

        var direita = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        direita.Children.Add(chip);
        direita.Children.Add(sw);
        Grid.SetColumn(direita, 1);
        g.Children.Add(direita);
        return g;
    }

    // Chip "● Aplicado · Desfazer" (adaptado do original): visível só quando o item está aplicado; "Desfazer"
    // chama o mesmo fluxo de reversão do toggle. O toggle continua sendo o controle principal.
    Border ChipAplicado(ToggleButton sw, Tweak t)
    {
        var sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        sp.Children.Add(new TextBlock { Text = "Aplicado", Foreground = Success, FontSize = 12, VerticalAlignment = VerticalAlignment.Center });
        var des = new Button { Content = "Desfazer", Style = (Style)Application.Current.Resources["LinkButton"], Foreground = Secondary, Margin = new Thickness(6, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
        System.Windows.Automation.AutomationProperties.SetName(des, $"Desfazer {t.Nome}");
        des.Click += (_, _) => { sw.IsChecked = false; Toggle_Click(sw, new RoutedEventArgs()); };
        sp.Children.Add(des);
        return new Border { Margin = new Thickness(0, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center, Child = sp, Visibility = _motor.Aplicado(t) ? Visibility.Visible : Visibility.Collapsed };
    }

    static Grid LinhaBase(string titulo, string descricao, out StackPanel left)
    {
        var g = new Grid { Margin = new Thickness(0, 8, 0, 8) };
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        left = new StackPanel { Margin = new Thickness(0, 0, 16, 0) };
        left.Children.Add(new TextBlock { Text = titulo, FontSize = 14 });
        left.Children.Add(new TextBlock { Text = descricao, Foreground = Muted, FontSize = 12, Margin = new Thickness(0, 3, 0, 0), TextWrapping = TextWrapping.Wrap });
        Grid.SetColumn(left, 0);
        g.Children.Add(left);
        return g;
    }

    void Toggle_Click(object sender, RoutedEventArgs e)
    {
        var sw = (ToggleButton)sender;
        var r = (LinhaRef)sw.Tag;
        var t = r.T;

        // Elevação sob demanda: ajustes de máquina (HKLM) exigem administrador.
        if (t.ExigeAdmin && !Elevacao.EhAdmin())
        {
            sw.IsChecked = _motor.Aplicado(t); // mantém o estado real
            if (MessageBox.Show("Esta otimização mexe no sistema (HKLM) e exige administrador.\n\nReabrir o SevenzinTwks como administrador?",
                    "Elevação", MessageBoxButton.OKCancel, MessageBoxImage.Information) == MessageBoxResult.OK)
                Elevacao.ReabrirComoAdmin();
            return;
        }
        // Itens de risco ALTO/CRÍTICO pedem confirmação explícita antes de aplicar (regra de segurança nº 2).
        if (t.ExigeConfirmacao && sw.IsChecked == true)
        {
            sw.IsChecked = _motor.Aplicado(t);
            if (MessageBox.Show($"{t.Nome}\n\nRisco: {t.Risco}.\n\nVocê pode desfazer depois (o valor anterior fica salvo).\nAplicar mesmo assim?",
                    "Confirmação — ajuste de segurança", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;
            sw.IsChecked = true;
        }
        try
        {
            RecuperacaoFalhaStore.Padrao.DefinirOperacaoEmCurso($"Ajuste: {t.Nome}");
            if (sw.IsChecked == true)
            {
                _motor.Aplicar(t);
                bool confirmado = _motor.Aplicado(t); // lê o estado real antes de declarar sucesso
                NotificacoesStore.Padrao.Adicionar("Ajustes", $"'{t.Nome}' aplicado", $"Novo valor: {(t.Tipo == TipoValor.String ? t.ValorTexto : t.ValorOtimizado.ToString())}. Desfazer restaura o anterior.");
                Toasts.Mostrar(this, confirmado ? TipoToast.Sucesso : TipoToast.Aviso, confirmado ? "Ajuste aplicado" : "Ajuste não confirmado",
                    confirmado ? t.Nome : $"Não foi possível confirmar '{t.Nome}' no registro — verifique permissões.",
                    confirmado ? (Action?)(() => { if (_motor.Desativar(t)) { sw.IsChecked = false; AtualizarLinha(r); AtualizarContador(); r.Depois?.Invoke(); } }) : null);
            }
            else if (!_motor.Desativar(t))
            {
                sw.IsChecked = _motor.Aplicado(t);
                Toasts.Mostrar(this, TipoToast.Aviso, "Alteração bloqueada", $"O Windows manteve '{t.Nome}' protegido nesta chave.");
            }
            else
            {
                NotificacoesStore.Padrao.Adicionar("Ajustes", $"'{t.Nome}' desativado", "Valor anterior ou padrão do Windows restaurado.");
                Toasts.Mostrar(this, TipoToast.Sucesso, "Ajuste desativado", t.Nome);
            }
        }
        catch (UnauthorizedAccessException)
        {
            sw.IsChecked = _motor.Aplicado(t);
            var msg = t.Caminho.Contains("Windows Defender", StringComparison.OrdinalIgnoreCase)
                ? "O Windows bloqueia a gravação nesta chave do Defender (Proteção contra adulteração ativa). Desative-a em Segurança do Windows → Proteção contra vírus e ameaças → Configurações de proteção contra adulteração e tente de novo."
                : "O Windows protegeu esta chave contra gravação direta (TrustedInstaller / política de sistema).";
            NotificacoesStore.Padrao.Adicionar("Ajustes", $"Acesso bloqueado em '{t.Nome}'", msg);
            Toasts.Mostrar(this, TipoToast.Erro, "Chave protegida", msg);
            MessageBox.Show(msg, "Permissão", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (Exception ex)
        {
            sw.IsChecked = _motor.Aplicado(t);
            NotificacoesStore.Padrao.Adicionar("Ajustes", $"Erro em '{t.Nome}'", ex.Message);
            Toasts.Mostrar(this, TipoToast.Erro, "Falha no ajuste", ex.Message);
            MessageBox.Show(ex.Message, "Erro", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            RecuperacaoFalhaStore.Padrao.DefinirOperacaoEmCurso(null);
        }
        AtualizarLinha(r);
        AtualizarContador();
        r.Depois?.Invoke();
    }

    void AtualizarLinha(LinhaRef r) =>
        r.Chip.Visibility = _motor.Aplicado(r.T) ? Visibility.Visible : Visibility.Collapsed;

    void AtualizarContador()
    {
        // Conta só o que se aplica a ESTE PC (perfil de hardware detectado).
        int total = _grupos.Sum(g => g.Tweaks.Count);
        int ativos = _grupos.Sum(g => g.Tweaks.Count(_motor.Aplicado));
        int totalGrupos = _grupos.Count;
        int gruposAtivos = _grupos.Count(g => g.Tweaks.All(t => _motor.Aplicado(t)));
        bool tudo = gruposAtivos == totalGrupos && totalGrupos > 0;
        int ocultos = RequisitosHardware.Ocultos(_perfil);
        ResumoTxt.Text = (tudo ? "Otimizado · " : "") + $"{gruposAtivos} de {totalGrupos} grupos ativos";
        ResumoTxt.Foreground = tudo ? Success : Secondary;
        Contador.Text = $"{ativos} de {total} ajustes aplicados · {_perfil.Resumo}" +
            (ocultos > 0 ? $" · {ocultos} ajustes de outros hardwares ocultos" : "") +
            " · reversível e auditado · máquina (HKLM) pede admin";
    }
}
