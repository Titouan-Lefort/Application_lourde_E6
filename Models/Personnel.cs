using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace AvaloniaApp.Models;

[Table("personnels")]
public class Personnel
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("matricule")]
    public string Matricule { get; set; } = string.Empty;

    [Column("nom")]
    public string Nom { get; set; } = string.Empty;

    [Column("prenom")]
    public string Prenom { get; set; } = string.Empty;

    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Column("telephone")]
    public string? Telephone { get; set; }

    [Column("telephone_mobile")]
    public string? TelephoneMobile { get; set; }

    [Column("poste")]
    public string? Poste { get; set; }

    [Column("departement")]
    public string? Departement { get; set; }

    [Column("date_embauche")]
    public DateTime? DateEmbauche { get; set; }

    [Column("date_depart")]
    public DateTime? DateDepart { get; set; }

    [Column("salaire")]
    public decimal? Salaire { get; set; }

    [Column("adresse")]
    public string? Adresse { get; set; }

    [Column("ville")]
    public string? Ville { get; set; }

    [Column("code_postal")]
    public string? CodePostal { get; set; }

    [Column("numero_securite_sociale")]
    public string? NumeroSecuriteSociale { get; set; }

    [Column("statut")]
    public string Statut { get; set; } = "actif";

    [Column("notes")]
    public string? Notes { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [Column("deleted_at")]
    public DateTime? DeletedAt { get; set; }

    // Propriétés de navigation
    public ICollection<AffairePersonnel>? AffairePersonnels { get; set; }
    public ICollection<PersonnelConge>? Conges { get; set; }
}