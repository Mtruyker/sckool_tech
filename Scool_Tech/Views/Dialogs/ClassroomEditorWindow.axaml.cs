using Avalonia.Controls;
using Scool_Tech.ViewModels.Dialogs;

namespace Scool_Tech.Views.Dialogs;

public partial class ClassroomEditorWindow : Window
{
    public ClassroomEditorWindow()
    {
        InitializeComponent();
        Opened += (_, _) =>
        {
            if (DataContext is ClassroomEditorViewModel vm)
            {
                vm.CloseRequested += OnCloseRequested;
            }
        };
        Closed += (_, _) =>
        {
            if (DataContext is ClassroomEditorViewModel vm)
            {
                vm.CloseRequested -= OnCloseRequested;
            }
        };
    }

    private void OnCloseRequested(bool result)
    {
        Close(result);
    }
}
