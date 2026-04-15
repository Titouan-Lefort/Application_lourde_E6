using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AvaloniaApp.Models;

[Table("personnel_conges")]
public class PersonnelConge
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("personnel_id")]
    public long PersonnelId { get; set; }

    [ForeignKey("PersonnelId")]
    public Personnel? Personnel { get; set; }

    [Column("date_debut")]
    public DateTime DateDebut { get; set; }

    [Column("date_fin")]
    public DateTime DateFin { get; set; }

    [Column("type")]
    public string Type { get; set; } = "conge_paye";

    [Column("motif")]
    public string? Motif { get; set; }

    [Column("statut")]
    public string Statut { get; set; } = "valide";

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }
}