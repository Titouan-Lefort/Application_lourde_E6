using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AvaloniaApp.Data;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using AvaloniaApp.Views;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using System;

using AvaloniaApp.Services;

namespace AvaloniaApp.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private bool _isRememberMeChecked;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [RelayCommand]
    public async Task Login()
    {
        ErrorMessage = "";

        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Veuillez remplir tous les champs.";
            return;
        }

        try
        {
            await Task.Run(() =>
            {
                using var context = new AppDbContext();
                var user = context.Users.FirstOrDefault(u => u.Email == Email);

                if (user == null)
                {
                    ErrorMessage = "Utilisateur introuvable.";
                    return;
                }

                // Vérification du mot de passe haché (Laravel utilise Bcrypt)
                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(Password, user.Password);

                if (isPasswordValid)
                {
                    // Vérification du rôle "Gérant" (ID 1) directement sur l'utilisateur
                    if (user.RoleId != 1)
                    {
                        ErrorMessage = "Accès refusé : Vous n'avez pas le rôle de Gérant.";
                        return;
                    }

                    // Save session if requested
                    if (IsRememberMeChecked)
                    {
                        SessionService.SaveSession(Email);
                    }

                    // Connexion réussie -> Redirection vers MainWindow
                    Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                    {
                        try
                        {
                            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                            {
                                var mainViewModel = new MainWindowViewModel
                                {
                                    CurrentUserEmail = Email
                                };
                                var mainWindow = new MainWindow
                                {
                                    DataContext = mainViewModel,
                                    WindowState = WindowState.Maximized
                                };
                                mainWindow.Show();
                                var oldWindow = desktop.MainWindow;
                                desktop.MainWindow = mainWindow;
                                oldWindow?.Close();
                            }
                        }
                        catch (Exception ex)
                        {
                            ErrorMessage = $"Erreur critique : {ex.Message}";
                            System.Diagnostics.Debug.WriteLine($"Critical error switching views: {ex}");
                        }
                    });
                }
                else
                {
                    ErrorMessage = "Mot de passe incorrect.";
                }
            });
        }
        catch (System.Exception ex)
        {
            ErrorMessage = $"Erreur de connexion : {ex.Message}";
        }
    }
}
