using System;
using System.Linq;
using System.Threading.Tasks;
using AvaloniaApp.Data;
using AvaloniaApp.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Platform.Storage;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia;
using Microsoft.EntityFrameworkCore;

namespace AvaloniaApp.ViewModels;

public partial class CompanyInfoViewModel : ViewModelBase
{
    [ObservableProperty]
    private CompanyInfo _company = new();

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private string _successMessage = string.Empty;

    public CompanyInfoViewModel()
    {
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            using var context = new AppDbContext();
            
            // Load entity with ID 1
            var info = context.CompanyInfos.FirstOrDefault(e => e.Id == 1);
            
            if (info != null)
            {
                Company = info;
            }
            else
            {
                // If ID 1 doesn't exist, create a new one with ID 1
                Company = new CompanyInfo { Id = 1 };
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur de chargement : {ex.Message}";
        }
    }

    [RelayCommand]
    public async Task Save()
    {
        try
        {
            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;

            using var context = new AppDbContext();
            
            if (Company.Id == 0)
            {
                context.CompanyInfos.Add(Company);
            }
            else
            {
                context.CompanyInfos.Update(Company);
            }

            await context.SaveChangesAsync();
            SuccessMessage = "Informations enregistrées avec succès !";
            
            // Reload to ensure we have the latest data
            var info = context.CompanyInfos.FirstOrDefault(e => e.Id == Company.Id);
            if (info != null) Company = info;

            await Task.Delay(3000);
            SuccessMessage = string.Empty;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors de l'enregistrement : {ex.Message}";
        }
    }

    [RelayCommand]
    public async Task UploadLogo()
    {
        try
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var topLevel = Avalonia.Controls.TopLevel.GetTopLevel(desktop.MainWindow);
                if (topLevel == null) return;

                var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = "Choisir un logo",
                    AllowMultiple = false,
                    FileTypeFilter = new[] { FilePickerFileTypes.ImageAll }
                });

                if (files.Count >= 1)
                {
                    Company.LogoPath = files[0].Path.LocalPath;
                    OnPropertyChanged(nameof(Company)); // Refresh UI
                }
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors du choix du fichier : {ex.Message}";
        }
    }
}
