using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AvaloniaApp.Models;

[Table("ddps")]
public class Ddp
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

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }
}
