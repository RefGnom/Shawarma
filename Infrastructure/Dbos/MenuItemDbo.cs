using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderService.Infrastructure.Dbos;

[Table("menu_items")]
public class MenuItemDbo
{
    [Column("named_id", TypeName = "varchar(127)"), Key]
    public required string NamedId { get; init; }

    [Column("name", TypeName = "varchar(127)")]
    public required string Name { get; init; }

    [Column("cost", TypeName = "numeric"), Required]
    public required decimal Cost { get; init; }
}