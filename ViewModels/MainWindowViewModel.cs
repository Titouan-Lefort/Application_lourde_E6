using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.IO;
using System.Linq;

namespace AvaloniaApp.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase _currentPage = new DashboardViewModel();

    [ObservableProperty]
    private string _currentUserEmail = string.Empty;

    [RelayCommand]
    public void ShowDashboard()
    {
        CurrentPage = new DashboardViewModel();
    }

    [RelayCommand]
    public void ShowUsers()
    {
        CurrentPage = new UsersViewModel();
    }

    [RelayCommand]
    public void ShowRoles()
    {
        CurrentPage = new RolesViewModel();
    }

    [RelayCommand]
    public void ShowCompanyInfo()
    {
        CurrentPage = new CompanyInfoViewModel();
    }

    [RelayCommand]
    public void ShowStatistiques()
    {
        CurrentPage = new StatistiquesViewModel();
    }

    [RelayCommand]
    public void ShowPersonnel()
    {
        CurrentPage = new PersonnelViewModel();
    }

    [RelayCommand]
    public void ShowProfil()
    {
        CurrentPage = new ProfilViewModel(CurrentUserEmail);
    }

    [RelayCommand]
    public void Logout()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            var loginWindow = new AvaloniaApp.Views.LoginWindow
            {
                DataContext = new AvaloniaApp.ViewModels.LoginViewModel()
            };
            loginWindow.Show();
            var oldWindow = desktop.MainWindow;
            desktop.MainWindow = loginWindow;
            oldWindow?.Close();
        }
    }

    [RelayCommand]
    public void ReloadApplication()
    {
        try
        {
            // Sauvegarder la session de l'utilisateur actuel pour rester connecté
            if (!string.IsNullOrEmpty(CurrentUserEmail))
            {
                AvaloniaApp.Services.SessionService.SaveSession(CurrentUserEmail);
            }

            // Find the project root (where .csproj is located)
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var directory = new DirectoryInfo(baseDir);

            // Navigate up until we find the .csproj file
            while (directory != null && !directory.GetFiles("*.csproj").Any())
            {
                directory = directory.Parent;
            }

            if (directory != null)
            {
                // Start a new dotnet run process
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = "run",
                    WorkingDirectory = directory.FullName,
                    UseShellExecute = true
                });

                // Close the current application
                if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
                {
                    desktop.Shutdown();
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error reloading: {ex.Message}");
        }
    }
}

