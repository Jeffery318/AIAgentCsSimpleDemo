using AIChatDesktop.Factory;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace AIChatDesktop.ViewModels;
public partial class MainViewModel : ViewModelBase
{
    private readonly AIAgent? _aiAgent;
    private AgentSession? _session;

    internal Action? ScrollToBottom { get; set; }
    internal bool IsChatTurnComplete { get; private set; } = true;

    [ObservableProperty]
    public partial string UserMessage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial ObservableCollection<ChatTurnMessage> ChatTurnMessages { get; set; } 
        = new ObservableCollection<ChatTurnMessage>();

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
  
    public static DateTime GetTime() => DateTime.Now;

    [RelayCommand]
    private async Task OnSendMessageAsync()
    {
        if (string.IsNullOrEmpty(UserMessage) || _aiAgent is null)
            return;

        IsChatTurnComplete = false;
        string msg = UserMessage;
        UserMessage = string.Empty;
        ChatTurnMessage chat = new ChatTurnMessage() 
        {
            UserMessage = msg
        };

        ChatTurnMessages.Add(chat);
        ScrollToBottom?.Invoke();

        _session ??= await _aiAgent!.CreateSessionAsync();

        int idx = 0;
        await foreach (var update in _aiAgent.RunStreamingAsync(msg, _session))
        {
            if (update.Text is not null)
            {
                chat.AIStringBuilder.Append(update.Text);
                idx++;
            }

            if (idx % 100 == 0)
            {
                ScrollToBottom?.Invoke();
            }
        }
        chat.AIStringBuilder.AppendLine();
        IsChatTurnComplete = true;
    }
}
