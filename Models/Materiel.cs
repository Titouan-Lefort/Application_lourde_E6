using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AvaloniaApp.Models;

[Table("materiels")]
public class Materiel
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("reference")]
    public string Reference { get; set; } = string.Empty;

    [Column("designation")]
    public string Designation { get; set; } = string.Empty;

    [Column("description")]
    public string? Description { get; set; }

    [Column("numero_serie")]
    public string NumeroSerie { get; set; } = string.Empty;

    [Column("status")]
    public string Status { get; set; } = string.Empty;

    [Column("acquisition_date")]
    public DateTime? AcquisitionDate { get; set; }

    [Column("desactive")]
    public bool Desactive { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }
}
