using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace AvaloniaApp.Models;

[Table("affaire_personnel")]
public class AffairePersonnel
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("affaire_id")]
    public long AffaireId { get; set; }

    [ForeignKey("AffaireId")]
    public Affaire? Affaire { get; set; }

    [Column("personnel_id")]
    public long PersonnelId { get; set; }

    [ForeignKey("PersonnelId")]
    public Personnel? Personnel { get; set; }

    [Column("role")]
    public string? Role { get; set; }

    [Column("date_debut")]
    public DateTime? DateDebut { get; set; }

    [Column("date_fin")]
    public DateTime? DateFin { get; set; }

    [Column("notes")]
    public string? Notes { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    // Propriétés de navigation
    public ICollection<AffairePersonnelTache>? Taches { get; set; }
}