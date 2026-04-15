using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AvaloniaApp.Models;

[Table("entites")]
public class CompanyInfo
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("adresse")]
    public string Address { get; set; } = string.Empty;

    [Column("ville")]
    public string City { get; set; } = string.Empty;

    [Column("code_postal")]
    public string ZipCode { get; set; } = string.Empty;

    [Column("horaires")]
    public string Hours { get; set; } = string.Empty;

    [Column("tel")]
    public string Phone { get; set; } = string.Empty;

    [Column("siret")]
    public string Siret { get; set; } = string.Empty;

    [Column("rcs")]
    public string Rcs { get; set; } = string.Empty;

    [Column("numero_tva")]
    public string VatNumber { get; set; } = string.Empty;

    [Column("code_ape")]
    public string ApeCode { get; set; } = string.Empty;

    [Column("logo")]
    public string? LogoPath { get; set; }
}
