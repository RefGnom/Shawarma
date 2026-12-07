using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderService.Infrastructure.Dbos;

[Table("order_items")]
public class OrderItemDbo
{
    [Column("id", TypeName = "uuid"), Key]
    public required Guid Id { get; init; }

    [Column("order_id", TypeName = "uuid")]
    public required Guid OrderId { get; init; }

    [Column("named_id", TypeName = "varchar(127)")]
    public required string NamedId { get; init; }
}