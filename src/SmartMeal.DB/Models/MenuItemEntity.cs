using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartMealConsoleApp.Models;

[Table("MenuItems")]
public class MenuItemEntity
{
    [Key]
    [Column("Id")]
    public string Id { get; set; } = string.Empty;

    [Column("Article")]
    public string Article { get; set; } = string.Empty;

    [Column("Name")]
    public string Name { get; set; } = string.Empty;

    [Column("Price")]
    public decimal Price { get; set; }

    [Column("IsWeighted")]
    public bool IsWeighted { get; set; }

    [Column("FullPath")]
    public string FullPath { get; set; } = string.Empty;

    [Column("Barcodes")]
    public string[] Barcodes { get; set; } = Array.Empty<string>();
}
