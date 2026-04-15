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

public class PermissionItem : ObservableObject
{
    public long Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;

    private bool _isEnabled;
    public bool IsEnabled
    {
        get => _isEnabled;
        set => SetProperty(ref _isEnabled, value);
    }
}

public partial class RolesViewModel : ViewModelBase
{
    [RelayCommand]
    public void CheckAll()
    {
        foreach (var perm in Permissions)
            perm.IsEnabled = true;
    }

    public ObservableCollection<Role> Roles { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsRoleSelected))]
    private Role? _selectedRole;

    public bool IsRoleSelected => SelectedRole != null;

    [ObservableProperty]
    private ObservableCollection<PermissionItem> _permissions = new();

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private string _successMessage = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    // Tab Management
    [ObservableProperty]
    private bool _isPermissionsTabActive = true;

    [ObservableProperty]
    private bool _isRolesTabActive = false;

    [RelayCommand]
    public void SwitchToPermissions()
    {
        IsPermissionsTabActive = true;
        IsRolesTabActive = false;
    }

    [RelayCommand]
    public void SwitchToRoles()
    {
        IsPermissionsTabActive = false;
        IsRolesTabActive = true;
    }

    // Role Management
    [ObservableProperty]
    private string _newRoleName = string.Empty;

    [ObservableProperty]
    private bool _isAddingRole = false;

    [RelayCommand]
    public void OpenAddRole()
    {
        NewRoleName = string.Empty;
        IsAddingRole = true;
    }

    [RelayCommand]
    public void CancelAddRole()
    {
        IsAddingRole = false;
        NewRoleName = string.Empty;
    }

    [RelayCommand]
    public async Task ConfirmAddRole()
    {
        if (string.IsNullOrWhiteSpace(NewRoleName))
        {
            ErrorMessage = "Le nom du rôle ne peut pas être vide.";
            return;
        }

        try
        {
            using var context = new AppDbContext();
            var role = new Role { Name = NewRoleName };
            context.Roles.Add(role);
            await context.SaveChangesAsync();

            SuccessMessage = "Rôle ajouté avec succès.";
            IsAddingRole = false;
            LoadData(); // Refresh list
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors de l'ajout : {ex.Message}";
        }
    }

    [RelayCommand]
    public async Task DeleteRole(Role role)
    {
        if (role == null) return;
        if (role.Id == 1 || role.Name == "Gérant")
        {
            ErrorMessage = "Impossible de supprimer le rôle Gérant.";
            return;
        }

        try
        {
            using var context = new AppDbContext();
            // Check if users are assigned to this role
            var hasUsers = await context.Users.AnyAsync(u => u.RoleId == role.Id && u.DeletedAt == null);
            if (hasUsers)
            {
                ErrorMessage = "Impossible de supprimer ce rôle car des utilisateurs y sont assignés.";
                return;
            }

            var dbRole = await context.Roles.FindAsync(role.Id);
            if (dbRole != null)
            {
                // Soft delete or hard delete? Let's do soft delete if supported, otherwise hard.
                // The model has DeletedAt? Let's check. 
                // Assuming soft delete based on UsersViewModel logic.
                dbRole.DeletedAt = DateTime.UtcNow;
                await context.SaveChangesAsync();

                SuccessMessage = "Rôle supprimé.";
                LoadData();
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors de la suppression : {ex.Message}";
        }
    }

    // Edit Role Management
    [ObservableProperty]
    private bool _isEditingRole = false;

    [ObservableProperty]
    private string _editRoleName = string.Empty;

    private Role? _roleToEdit;

    [RelayCommand]
    public void OpenEditRole(Role role)
    {
        if (role == null) return;
        _roleToEdit = role;
        EditRoleName = role.Name;
        IsEditingRole = true;
    }

    [RelayCommand]
    public void CancelEditRole()
    {
        IsEditingRole = false;
        EditRoleName = string.Empty;
        _roleToEdit = null;
    }

    [RelayCommand]
    public async Task ConfirmEditRole()
    {
        if (_roleToEdit == null) return;
        if (string.IsNullOrWhiteSpace(EditRoleName))
        {
            ErrorMessage = "Le nom du rôle ne peut pas être vide.";
            return;
        }

        try
        {
            using var context = new AppDbContext();
            var dbRole = await context.Roles.FindAsync(_roleToEdit.Id);
            if (dbRole != null)
            {
                dbRole.Name = EditRoleName;
                await context.SaveChangesAsync();

                SuccessMessage = "Rôle modifié avec succès.";
                IsEditingRole = false;
                LoadData(); // Refresh list
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lors de la modification : {ex.Message}";
        }
    }

    public RolesViewModel()
    {
        _ = InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        IsLoading = true;
        LoadData();
        IsLoading = false;
    }

    private void LoadData()
    {
        try
        {
            ErrorMessage = string.Empty;
            using var context = new AppDbContext();

            var roles = context.Roles.Where(r => r.DeletedAt == null).OrderBy(r => r.Name).ToList();
            Roles.Clear();
            foreach (var role in roles) Roles.Add(role);

            if (Roles.Any())
            {
                SelectedRole = Roles.First();
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur de chargement : {ex.Message}";
        }
    }

    partial void OnSelectedRoleChanged(Role? value)
    {
        LoadPermissionsForRole(value);
    }

    private void LoadPermissionsForRole(Role? role)
    {
        Permissions.Clear();
        if (role == null) return;

        try
        {
            using var context = new AppDbContext();

            // 1. Récupérer toutes les permissions de la base de données
            var allPermissions = context.Permissions
                .OrderBy(p => p.Name)
                .ToList();

            // 2. Récupérer les IDs des permissions liées à ce rôle
            var linkedPermissionIds = context.PermissionRoles
                .Where(pr => pr.RoleId == role.Id)
                .Select(pr => pr.PermissionId)
                .ToHashSet();

            // Auto-cocher toutes les permissions pour Admin/Gérant si aucune permission n'existe
            bool isNewAdmin = !linkedPermissionIds.Any() &&
                              (role.Name.Contains("Admin", StringComparison.OrdinalIgnoreCase) ||
                               role.Name.Contains("Gérant", StringComparison.OrdinalIgnoreCase));

            // 3. Créer les items de permission à partir de la base de données
            foreach (var permission in allPermissions)
            {
                bool isChecked = linkedPermissionIds.Contains(permission.Id) || isNewAdmin;

                Permissions.Add(new PermissionItem
                {
                    Id = permission.Id,
                    Key = permission.Name,
                    Name = permission.Name,
                    Description = permission.Description,
                    Group = ExtractGroupFromName(permission.Name),
                    IsEnabled = isChecked
                });
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur lecture permissions: {ex.Message}";
        }
    }

    /// <summary>
    /// Extrait un nom de groupe à partir du nom de la permission
    /// </summary>
    private string ExtractGroupFromName(string permissionName)
    {
        // Tentative de regroupement logique basée sur les mots clés
        if (permissionName.Contains("utilisateur")) return "Utilisateurs";
        if (permissionName.Contains("contact")) return "Contacts";
        if (permissionName.Contains("societe")) return "Sociétés";
        if (permissionName.Contains("matiere")) return "Matières";
        if (permissionName.Contains("ddp") || permissionName.Contains("cde") || permissionName.Contains("commande")) return "Commandes";
        if (permissionName.Contains("affaire")) return "Affaires";
        if (permissionName.Contains("production")) return "Production";
        if (permissionName.Contains("reparation")) return "Réparations";
        if (permissionName.Contains("materiel")) return "Matériel";
        if (permissionName.Contains("media")) return "Médias";
        if (permissionName.Contains("permission") || permissionName.Contains("poste") || permissionName.Contains("entreprise") || permissionName.Contains("donnees") || permissionName.Contains("mail")) return "Administration";
        if (permissionName.Contains("historique")) return "Système";
        return "Général";
    }

    [RelayCommand]
    public void UncheckAll()
    {
        foreach (var p in Permissions)
        {
            p.IsEnabled = false;
        }
    }

    [RelayCommand]
    public async Task SavePermissions()
    {
        if (SelectedRole == null) return;

        try
        {
            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;

            var roleId = SelectedRole.Id;
            var activePermissions = Permissions.Where(p => p.IsEnabled).ToList();

            using var context = new AppDbContext();

            // 1. Fetch existing permission links for this role
            var existingLinks = await context.PermissionRoles
                .Where(pr => pr.RoleId == roleId)
                .ToListAsync();

            // 2. Remove them
            if (existingLinks.Any())
            {
                context.PermissionRoles.RemoveRange(existingLinks);
            }

            // 3. Ajouter les nouvelles permissions sélectionnées
            if (activePermissions.Any())
            {
                var newLinks = activePermissions.Select(p => new PermissionRole
                {
                    RoleId = roleId,
                    PermissionId = p.Id
                }).ToList();

                await context.PermissionRoles.AddRangeAsync(newLinks);
            }

            // 4. Save changes
            await context.SaveChangesAsync();

            SuccessMessage = $"Permissions mises à jour ({activePermissions.Count} actives).";

            // Reload UI to reflect changes
            LoadPermissionsForRole(SelectedRole);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur : {ex.Message}";
            if (ex.InnerException != null)
            {
                ErrorMessage += $" | {ex.InnerException.Message}";
            }
        }
    }
}
