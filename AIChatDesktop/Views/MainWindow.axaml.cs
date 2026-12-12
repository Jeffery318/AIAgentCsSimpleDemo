using AIChatDesktop.ViewModels;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace AIChatDesktop.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        MessageTextBox.AddHandler(
            KeyDownEvent,
            MessageTextBox_KeyDown,
            RoutingStrategies.Tunnel,
            handledEventsToo: true
        );
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        if (DataContext is MainViewModel vm)
        {
            vm.ScrollToBottom = () =>
            {
                Dispatcher.UIThread.Post(() =>
                {
                    Scroller.ScrollToEnd();
                });
            };
        }
        base.OnLoaded(e);
    }

    private void MessageTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (sender is not TextBox)
            return;

        if (e.Key != Key.Enter)
            return;

        if (e.KeyModifiers.HasFlag(KeyModifiers.Shift))
        {
            // Shift + Enter：交給 TextBox 預設換行
            return;
        }

        // Enter：阻止預設換行
        e.Handled = true;

        if (DataContext is MainViewModel vm)
        {
            if (vm.IsChatTurnComplete)
                vm.SendMessageCommand.Execute(null);
        }
    }
}