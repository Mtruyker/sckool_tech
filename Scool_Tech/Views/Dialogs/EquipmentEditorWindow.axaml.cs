using Avalonia.Controls;
using Scool_Tech.ViewModels.Dialogs;

namespace Scool_Tech.Views.Dialogs;

public partial class EquipmentEditorWindow : Window
{
    public EquipmentEditorWindow()
    {
        InitializeComponent();
        Opened += (_, _) =>
        {
            if (DataContext is EquipmentEditorViewModel vm)
            {
                vm.CloseRequested += OnCloseRequested;
            }
        };
        Closed += (_, _) =>
        {
            if (DataContext is EquipmentEditorViewModel vm)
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
