using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Scool_Tech.Views.Dialogs;

public partial class ConfirmationDialogWindow : Window
{
    public ConfirmationDialogWindow()
    {
        InitializeComponent();
    }

    public ConfirmationDialogWindow(string title, string message)
    {
        InitializeComponent();
        Title = title;
        TitleText.Text = title;
        MessageText.Text = message;
    }

    private void ConfirmClicked(object? sender, RoutedEventArgs e)
    {
        Close(true);
    }

    private void CancelClicked(object? sender, RoutedEventArgs e)
    {
        Close(false);
    }
}
