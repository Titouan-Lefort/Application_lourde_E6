using System.Collections.ObjectModel;
using System.Linq;
using AvaloniaApp.Data;
using AvaloniaApp.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace AvaloniaApp.ViewModels;

public partial class UsersViewModel : ViewModelBase
{
    private List<User> _allUsers = new();
    public ObservableCollection<User> Users { get; } = new();
    public ObservableCollection<Role> Roles { get; } = new();

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private string _successMessage = string.Empty;

    [ObservableProperty]
    private string _searchText = string.Empty;

    public UsersViewModel()
    {
        LoadData();
    }

    partial void OnSearchTextChanged(string value)
    {
        FilterUsers();
    }

    private void FilterUsers()
    {
        if (_allUsers == null) return;

        Users.Clear();
        IEnumerable<User> filtered;

        if (string.IsNullOrWhiteSpace(SearchText))
        {
            filtered = _allUsers;
        }
        else
        {
            filtered = _allUsers.Where(u =>
                (u.LastName != null && u.LastName.StartsWith(SearchText, StringComparison.OrdinalIgnoreCase)) ||
                (u.FirstName != null && u.FirstName.StartsWith(SearchText, StringComparison.OrdinalIgnoreCase))
            );
        }

        foreach (var user in filtered)
        {
            Users.Add(user);
        }
    }

    private void LoadData()
    {
        try
        {
            ErrorMessage = string.Empty;
            using var context = new AppDbContext();

            var roles = context.Roles.Where(r => r.DeletedAt == null).ToList();
            Roles.Clear();
            foreach (var role in roles) Roles.Add(role);

            var users = context.Users
                .Include(u => u.Role)
                .Where(u => u.DeletedAt == null)
                .OrderBy(u => u.LastName)
                .ToList();

            _allUsers = users;
            FilterUsers();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur de chargement : {ex.Message}";
            System.Diagnostics.Debug.WriteLine($"Error loading data: {ex}");
        }
    }

    [ObservableProperty]
    private User? _selectedUser;

    [ObservableProperty]
    private bool _isAddingUser;

    [ObservableProperty]
    private User _newUser = new();

    [ObservableProperty]
    private string _confirmPassword = string.Empty;

    [ObservableProperty]
    private string _phoneInput = string.Empty;

    [ObservableProperty]
    private string _phoneError = string.Empty;

    partial void OnPhoneInputChanged(string value)
    {
        // Remove all non-digit characters
        var digitsOnly = new string(value.Where(char.IsDigit).ToArray());

        // Limit to 10 digits
        if (digitsOnly.Length > 10)
        {
            digitsOnly = digitsOnly.Substring(0, 10);
        }

        // Update the input without triggering the event again
        if (digitsOnly != value)
        {
            PhoneInput = digitsOnly;
            return;
        }

        // Validate
        if (string.IsNullOrEmpty(digitsOnly))
        {
            PhoneError = string.Empty;
            NewUser.Phone = string.Empty;
        }
        else if (digitsOnly.Length < 10)
        {
            PhoneError = $"Le numéro doit contenir exactement 10 chiffres ({digitsOnly.Length}/10)";
            NewUser.Phone = digitsOnly;
        }
        else // exactly 10 digits
        {
            PhoneError = string.Empty;
            // Format with spaces every 2 characters: XX XX XX XX XX
            NewUser.Phone = FormatPhoneNumber(digitsOnly);
        }
    }

    private string FormatPhoneNumber(string digits)
    {
        if (digits.Length != 10) return digits;

        return $"{digits.Substring(0, 2)} {digits.Substring(2, 2)} {digits.Substring(4, 2)} {digits.Substring(6, 2)} {digits.Substring(8, 2)}";
    }

    private bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    private bool IsValidName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        // Only letters, spaces, hyphens and apostrophes are allowed
        foreach (char c in name)
        {
            if (!char.IsLetter(c) && c != ' ' && c != '-' && c != '\'')
                return false;
        }
        return true;
    }

    [RelayCommand]
    public void OpenAddUser()
    {
        NewUser = new User
        {
            RoleId = Roles.FirstOrDefault()?.Id ?? 0,
            Role = Roles.FirstOrDefault()
        };
        NewUser.Password = string.Empty;
        ConfirmPassword = string.Empty;
        PhoneInput = string.Empty;
        PhoneError = string.Empty;
        ErrorMessage = string.Empty;
        IsAddingUser = true;
    }

    [RelayCommand]
    public void CancelAddUser()
    {
        IsAddingUser = false;
        NewUser = new();
    }

    [RelayCommand]
    public async Task ConfirmAddUser()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(NewUser.LastName) || string.IsNullOrWhiteSpace(NewUser.Email))
            {
                ErrorMessage = "Le nom et l'email sont obligatoires.";
                return;
            }

            // Validate email format
            if (!IsValidEmail(NewUser.Email))
            {
                ErrorMessage = "Le format de l'adresse email est invalide.";
                return;
            }

            // Validate first name (no special characters or numbers)
            if (!string.IsNullOrWhiteSpace(NewUser.FirstName) && !IsValidName(NewUser.FirstName))
            {
                ErrorMessage = "Le prénom ne peut contenir que des lettres, espaces, tirets et apostrophes.";
                return;
            }

            // Validate last name (no special characters or numbers)
            if (!string.IsNullOrWhiteSpace(NewUser.LastName) && !IsValidName(NewUser.LastName))
            {
                ErrorMessage = "Le nom ne peut contenir que des lettres, espaces, tirets et apostrophes.";
                return;
            }

            if (string.IsNullOrWhiteSpace(NewUser.Password) || NewUser.Password != ConfirmPassword)
            {
                ErrorMessage = "Les mots de passe ne correspondent pas ou sont vides.";
                return;
            }

            // Validate phone number
            if (!string.IsNullOrEmpty(PhoneInput))
            {
                var digitsOnly = new string(PhoneInput.Where(char.IsDigit).ToArray());
                if (digitsOnly.Length != 10)
                {
                    ErrorMessage = "Le numéro de téléphone doit contenir exactement 10 chiffres.";
                    return;
                }
            }

            using var context = new AppDbContext();

            NewUser.CreatedAt = DateTime.UtcNow;
            NewUser.UpdatedAt = DateTime.UtcNow;
            // Hash the password before saving
            NewUser.Password = BCrypt.Net.BCrypt.HashPassword(NewUser.Password);

            // Sync RoleId from the selected Role object
            if (NewUser.Role != null)
            {
                NewUser.RoleId = NewUser.Role.Id;
            }

            // Ensure Role is set correctly for DB
            NewUser.Role = null; // Avoid EF trying to insert Role

            context.Users.Add(NewUser);
            await context.SaveChangesAsync();

            // Reload to get full object with ID and Role
            var createdUser = await context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == NewUser.Id);

            if (createdUser != null)
            {
                Users.Insert(0, createdUser);
                _allUsers.Add(createdUser);
            }

            IsAddingUser = false;
            SuccessMessage = "Utilisateur créé avec succès !";
            await Task.Delay(3000);
            SuccessMessage = string.Empty;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur création: {ex.Message}";
        }
    }

    [RelayCommand]
    public async Task SaveAll()
    {
        try
        {
            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;

            // Validate all users before saving
            foreach (var user in Users)
            {
                // Validate email format - restore previous value if invalid
                if (!IsValidEmail(user.Email))
                {
                    ErrorMessage = $"L'adresse email de {user.LastName} {user.FirstName} est invalide. Valeur restaurée.";
                    LoadData(); // Reload to restore original values
                    return;
                }

                // Validate first name - restore if invalid
                if (!string.IsNullOrWhiteSpace(user.FirstName) && !IsValidName(user.FirstName))
                {
                    ErrorMessage = $"Le prénom de {user.LastName} contient des caractères non autorisés (seules les lettres sont acceptées). Valeur restaurée.";
                    LoadData(); // Reload to restore original values
                    return;
                }

                // Validate last name - restore if invalid
                if (!string.IsNullOrWhiteSpace(user.LastName) && !IsValidName(user.LastName))
                {
                    ErrorMessage = $"Le nom {user.LastName} contient des caractères non autorisés (seules les lettres sont acceptées). Valeur restaurée.";
                    LoadData(); // Reload to restore original values
                    return;
                }

                // Validate phone numbers
                if (!string.IsNullOrEmpty(user.Phone))
                {
                    var digitsOnly = new string(user.Phone.Where(char.IsDigit).ToArray());
                    if (digitsOnly.Length != 10)
                    {
                        ErrorMessage = $"Le numéro de téléphone de {user.LastName} {user.FirstName} doit contenir exactement 10 chiffres.";
                        return;
                    }
                    // Format phone number with spaces
                    user.Phone = FormatPhoneNumber(digitsOnly);
                }
            }

            using var context = new AppDbContext();

            // Handle new users (Id == 0)
            var newUsers = Users.Where(u => u.Id == 0).ToList();
            foreach (var newUser in newUsers)
            {
                // Ensure required fields
                if (string.IsNullOrWhiteSpace(newUser.Password)) newUser.Password = "password";
                context.Users.Add(newUser);
            }

            // Handle existing users
            var existingUsers = Users.Where(u => u.Id != 0).ToList();
            foreach (var user in existingUsers)
            {
                var dbUser = context.Users.Find(user.Id);
                if (dbUser != null)
                {
                    bool changed = false;
                    if (dbUser.LastName != user.LastName) { dbUser.LastName = user.LastName; changed = true; }
                    if (dbUser.FirstName != user.FirstName) { dbUser.FirstName = user.FirstName; changed = true; }
                    if (dbUser.Phone != user.Phone) { dbUser.Phone = user.Phone; changed = true; }
                    if (dbUser.Email != user.Email) { dbUser.Email = user.Email; changed = true; }
                    if (dbUser.RoleId != user.RoleId) { dbUser.RoleId = user.RoleId; changed = true; }

                    if (changed)
                    {
                        dbUser.UpdatedAt = DateTime.UtcNow;
                    }
                }
            }

            await context.SaveChangesAsync();

            // Refresh data to get IDs and clean state
            LoadData();

            SuccessMessage = "Enregistrement réussi !";
            await Task.Delay(3000);
            SuccessMessage = string.Empty;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors de l'enregistrement : {ex.Message}";
            System.Diagnostics.Debug.WriteLine($"Error saving users: {ex.Message}");
        }
    }
}
