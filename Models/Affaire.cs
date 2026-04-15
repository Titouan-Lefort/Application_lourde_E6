using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AvaloniaApp.Models;

[Table("affaires")]
public class Affaire
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("code")]
    public string Code { get; set; } = string.Empty;

    [Column("nom")]
    public string Nom { get; set; } = string.Empty;

    [Column("total_ht")]
    public decimal? TotalHt { get; set; }

    [Column("budget")]
    public decimal? Budget { get; set; }

    [Column("budget_notified")]
    public bool BudgetNotified { get; set; }

    [Column("statut")]
    public string Statut { get; set; } = "en_attente";

    [Column("date_debut")]
    public DateTime? DateDebut { get; set; }

    [Column("date_fin_prevue")]
    public DateTime? DateFinPrevue { get; set; }

    [Column("date_fin_reelle")]
    public DateTime? DateFinReelle { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }
}
