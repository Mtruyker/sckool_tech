using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Scool_Tech.Views.Dialogs;

public partial class MessageDialogWindow : Window
{
    public MessageDialogWindow()
    {
        InitializeComponent();
    }

    public MessageDialogWindow(string title, string message)
    {
        InitializeComponent();
        Title = title;
        TitleText.Text = title;
        MessageText.Text = message;
    }

    private void CloseClicked(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
