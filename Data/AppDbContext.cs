using Microsoft.EntityFrameworkCore;
using AvaloniaApp.Models;

namespace AvaloniaApp.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Societe> Societes { get; set; }
    public DbSet<Affaire> Affaires { get; set; }
    public DbSet<Materiel> Materiels { get; set; }
    public DbSet<Cde> Cdes { get; set; }
    public DbSet<Ddp> Ddps { get; set; }
    public DbSet<DdpCdeStatut> DdpCdeStatuts { get; set; }
    // public DbSet<RolePermission> RolePermissions { get; set; } // Old wrong table
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<PermissionRole> PermissionRoles { get; set; }
    public DbSet<CompanyInfo> CompanyInfos { get; set; }
    public DbSet<Personnel> Personnels { get; set; }
    public DbSet<AffairePersonnel> AffairePersonnels { get; set; }
    public DbSet<AffairePersonnelTache> AffairePersonnelTaches { get; set; }
    public DbSet<PersonnelConge> PersonnelConges { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Configuration de la connexion PostgreSQL
        // Base de données : e6
        optionsBuilder.UseNpgsql("Host=10.193.231.10;Port=5432;Username=admin;Password=Not24get;Database=e6;SslMode=Require;Trust Server Certificate=true",
            options => options.EnableRetryOnFailure());
    }
}
