using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using AvaloniaApp.ViewModels;

namespace AvaloniaApp.Views;

public partial class UsersView : UserControl
{
    public UsersView()
    {
        InitializeComponent();
    }

    private void OnOverlayTapped(object? sender, TappedEventArgs e)
    {
        if (DataContext is UsersViewModel vm)
        {
            var card = this.FindControl<Border>("CardBorder");
            var source = e.Source as Avalonia.Visual;

            // If the click is inside the card, do nothing
            if (card != null && source != null && (Equals(source, card) || card.IsVisualAncestorOf(source)))
            {
                return;
            }

            // Otherwise, close the overlay
            vm.CancelAddUserCommand.Execute(null);
        }
    }
}
