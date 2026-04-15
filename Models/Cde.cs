using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;

namespace AvaloniaApp.Models;

[Table("cdes")]
public class Cde
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("code")]
    public string Code { get; set; } = string.Empty;

    [Column("nom")]
    public string Nom { get; set; } = string.Empty;

    [Column("ddp_cde_statut_id")]
    public long DdpCdeStatutId { get; set; }

    [ForeignKey("DdpCdeStatutId")]
    public DdpCdeStatut? Statut { get; set; }

    [Column("total_ht")]
    public decimal? TotalHt { get; set; }

    [Column("total_ttc")]
    public decimal? TotalTtc { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }
}
