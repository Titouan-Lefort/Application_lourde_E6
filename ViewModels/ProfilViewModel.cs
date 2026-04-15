using System;
using System.Linq;
using System.Threading.Tasks;
using AvaloniaApp.Data;
using AvaloniaApp.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;

namespace AvaloniaApp.ViewModels;

public partial class ProfilViewModel : ViewModelBase
{
    [ObservableProperty]
    private User? _currentUser;

    [ObservableProperty]
    private string _nom = string.Empty;

    [ObservableProperty]
    private string _prenom = string.Empty;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _roleName = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private string _successMessage = string.Empty;

    [ObservableProperty]
    private string _currentPassword = string.Empty;

    [ObservableProperty]
    private string _newPassword = string.Empty;

    [ObservableProperty]
    private string _confirmPassword = string.Empty;

    [ObservableProperty]
    private bool _isEditingPassword = false;

    public ProfilViewModel(string userEmail)
    {
        LoadUserData(userEmail);
    }

    private void LoadUserData(string userEmail)
    {
        try
        {
            using var context = new AppDbContext();
            var user = context.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Email == userEmail);

            if (user != null)
            {
                CurrentUser = user;
                Nom = user.LastName ?? string.Empty;
                Prenom = user.FirstName ?? string.Empty;
                Email = user.Email;
                RoleName = user.Role?.Name ?? "Aucun rôle";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors du chargement du profil : {ex.Message}";
        }
    }

    [RelayCommand]
    public async Task SaveChanges()
    {
        if (CurrentUser == null) return;

        try
        {
            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;

            using var context = new AppDbContext();
            var user = await context.Users.FindAsync(CurrentUser.Id);

            if (user != null)
            {
                user.LastName = Nom;
                user.FirstName = Prenom;
                user.UpdatedAt = DateTime.UtcNow;

                await context.SaveChangesAsync();
                SuccessMessage = "Profil mis à jour avec succès.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors de la sauvegarde : {ex.Message}";
        }
    }

    [RelayCommand]
    public void TogglePasswordEdit()
    {
        IsEditingPassword = !IsEditingPassword;
        if (!IsEditingPassword)
        {
            CurrentPassword = string.Empty;
            NewPassword = string.Empty;
            ConfirmPassword = string.Empty;
        }
    }

    [RelayCommand]
    public async Task ChangePassword()
    {
        if (CurrentUser == null) return;

        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(CurrentPassword) ||
            string.IsNullOrWhiteSpace(NewPassword) ||
            string.IsNullOrWhiteSpace(ConfirmPassword))
        {
            ErrorMessage = "Veuillez remplir tous les champs.";
            return;
        }

        if (NewPassword != ConfirmPassword)
        {
            ErrorMessage = "Les nouveaux mots de passe ne correspondent pas.";
            return;
        }

        if (NewPassword.Length < 6)
        {
            ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères.";
            return;
        }

        try
        {
            using var context = new AppDbContext();
            var user = await context.Users.FindAsync(CurrentUser.Id);

            if (user != null)
            {
                // Vérifier le mot de passe actuel avec BCrypt (Laravel Hash::check)
                if (!BCrypt.Net.BCrypt.Verify(CurrentPassword, user.Password))
                {
                    ErrorMessage = "Le mot de passe actuel est incorrect.";
                    return;
                }

                // Hasher le nouveau mot de passe avec BCrypt (Laravel Hash::make)
                // Laravel utilise un coût de 10 par défaut et le format $2y$
                var hash = BCrypt.Net.BCrypt.HashPassword(NewPassword, workFactor: 10);
                // Remplacer $2a$ par $2y$ pour la compatibilité Laravel
                user.Password = hash.Replace("$2a$", "$2y$");
                user.UpdatedAt = DateTime.UtcNow;

                await context.SaveChangesAsync();
                SuccessMessage = "Mot de passe modifié avec succès.";

                // Réinitialiser les champs
                CurrentPassword = string.Empty;
                NewPassword = string.Empty;
                ConfirmPassword = string.Empty;
                IsEditingPassword = false;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors du changement de mot de passe : {ex.Message}";
        }
    }
}
