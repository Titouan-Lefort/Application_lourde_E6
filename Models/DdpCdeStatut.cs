using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;

namespace AvaloniaApp.Models;

[Table("ddp_cde_statuts")]
public class DdpCdeStatut
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("nom")]
    public string Nom { get; set; } = string.Empty;

    [Column("couleur")]
    public string Couleur { get; set; } = string.Empty;
}
