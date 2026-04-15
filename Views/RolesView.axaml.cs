using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AvaloniaApp.ViewModels;

namespace AvaloniaApp.Views;

public partial class RolesView : UserControl
{
    public RolesView()
    {
        InitializeComponent();
    }

    private void OnOverlayPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        // Fermer le formulaire lorsqu'on clique sur l'overlay
        if (DataContext is RolesViewModel viewModel)
        {
            if (viewModel.IsAddingRole)
            {
                viewModel.CancelAddRoleCommand.Execute(null);
            }
            else if (viewModel.IsEditingRole)
            {
                viewModel.CancelEditRoleCommand.Execute(null);
            }
        }
    }

    private void OnFormPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        // Empêcher la propagation du clic vers l'overlay
        e.Handled = true;
    }
}
