using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AvaloniaApp.Models;

[Table("societes")]
public class Societe
{
    [Key]
    [Column("id")]
    public long Id { get; set; }
}
