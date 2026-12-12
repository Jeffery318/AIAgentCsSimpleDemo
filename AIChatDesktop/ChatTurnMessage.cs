using CommunityToolkit.Mvvm.ComponentModel;
using LiveMarkdown.Avalonia;

namespace AIChatDesktop
{
    public partial class ChatTurnMessage : ObservableObject
    {
        public string UserMessage { get; set; } = string.Empty;

        public ObservableStringBuilder AIStringBuilder { get; set; } = new ObservableStringBuilder();
    }
}
