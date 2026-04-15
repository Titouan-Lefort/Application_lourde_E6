using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AvaloniaApp.Models;

[Table("affaire_personnel_taches")]
public class AffairePersonnelTache
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("affaire_personnel_id")]
    public long AffairePersonnelId { get; set; }

    [ForeignKey("AffairePersonnelId")]
    public AffairePersonnel? AffairePersonnel { get; set; }

    [Column("titre")]
    public string Titre { get; set; } = string.Empty;

    [Column("description")]
    public string? Description { get; set; }

    [Column("date_debut")]
    public DateTime DateDebut { get; set; }

    [Column("date_fin")]
    public DateTime DateFin { get; set; }

    [Column("statut")]
    public string Statut { get; set; } = "a_faire";

    [Column("priorite")]
    public string Priorite { get; set; } = "normale";

    [Column("ordre")]
    public int Ordre { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }
}