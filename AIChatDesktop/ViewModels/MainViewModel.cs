using AIChatDesktop.Factory;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveMarkdown.Avalonia;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AIChatDesktop.ViewModels;
public partial class MainViewModel : ViewModelBase
{
    private const int ChatMsgFontSize = 18;
    private static readonly IBrush _msgBackground = new SolidColorBrush(Color.FromRgb(255, 255, 255), 0.1);

    private readonly AIAgent? _aiAgent;
    private AgentSession? _session;

    internal Panel? MsgPanel { get; set; }
    internal ScrollViewer? Scroller { get; set; }

    [ObservableProperty]
    public partial string UserMessage { get; set; } = string.Empty;

    public MainViewModel() { }

    public MainViewModel(IOptions<Config> configOptions) : base()
    {
        Config config = configOptions.Value;

        var factory = new OllameAIAgentFactory(
            config.OllamaUrl,
            config.ModelName);

        _aiAgent = factory.Create(
            "",
            new List<AITool>
            {
                AIFunctionFactory.Create(GetTime)
            });
    }

    public void OnLoad()
    {
        if (MsgPanel is not null)
        {
            var strBuilder = new ObservableStringBuilder();
            var bolder = new Border
            {

                Background = _msgBackground,
                CornerRadius = new CornerRadius(5),
                HorizontalAlignment = HorizontalAlignment.Left,
                Child = new MarkdownRenderer()
                {
                    Margin = new Thickness(25, 15, 25, 15),
                    FontSize = ChatMsgFontSize,
                    MarkdownBuilder = strBuilder
                }
            };

            MsgPanel.Children.Add(bolder);
            strBuilder.AppendLine("你有什麼想詢問的嗎?");
        }
    }

    public static DateTime GetTime() => DateTime.Now;

    [RelayCommand]
    private async Task OnSendMsgAsync()
    {
        if (string.IsNullOrEmpty(UserMessage))
            return;

        string msg = UserMessage;
        UserMessage = string.Empty;
        ScrollBottom();
        await AddUserMessageAsync(msg);
        await AIReplyAsync(msg);
    }

    private void ScrollBottom() => Scroller?.ScrollToEnd();

    private async Task AddUserMessageAsync(string msg)
    {
        if (MsgPanel is null)
            return;

        Border border = new Border()
        {
            Background = _msgBackground,
            CornerRadius = new CornerRadius(5),
            HorizontalAlignment = HorizontalAlignment.Right,
            RenderTransform = new TranslateTransform(0, 20),
            Opacity = 0,
            MaxWidth = 800,
            Child = new SelectableTextBlock
            {
                FontSize = ChatMsgFontSize,
                Margin = new Thickness(25, 15, 25, 15),
                Text = msg
            }
        };

        MsgPanel.Children.Add(border);

        var animation = new Animation
        {
            Duration = TimeSpan.FromMilliseconds(350),
            FillMode = FillMode.Forward,
            Children =
                {
                    new KeyFrame
                    {
                        Cue = new Cue(0d),
                        Setters =
                        {
                            new Setter(Visual.OpacityProperty, 0d),
                            new Setter(
                                TranslateTransform.YProperty, 20d)
                        }
                    },

                    new KeyFrame
                    {
                        Cue = new Cue(1d),
                        Setters =
                        {
                            new Setter(Visual.OpacityProperty, 1d),
                            new Setter(
                                TranslateTransform.YProperty, 0d)
                        }
                    }
                }
        };
        await animation.RunAsync(border);
    }

    private async Task AIReplyAsync(string msg)
    {
        if (MsgPanel is null || _aiAgent is null)
            return;

        ObservableStringBuilder mdStringBuilder = new ObservableStringBuilder();
        Border bolder = new Border
        {
            Background = _msgBackground,
            CornerRadius = new CornerRadius(5),
            MaxWidth = 800,
            HorizontalAlignment = HorizontalAlignment.Left,
            Child = new MarkdownRenderer()
            {
                Margin = new Thickness(25, 15, 25, 15),
                FontSize = ChatMsgFontSize,
                MarkdownBuilder = mdStringBuilder
            }
        };

        MsgPanel.Children.Add(bolder);

        _session ??= await _aiAgent.CreateSessionAsync();

        await foreach (var upadate in _aiAgent.RunStreamingAsync(msg, _session))
        {
            if (upadate.Text is not null)
            {
                ScrollBottom();
                mdStringBuilder.Append(upadate.Text);
            }        
        }
    }

}
