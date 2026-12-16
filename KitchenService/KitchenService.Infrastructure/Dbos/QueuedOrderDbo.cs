using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KitchenService.Infrastructure.Dbos;

[Table("queued_orders")]
public class QueuedOrderDbo
{
    [Column("order_id", TypeName = "uuid"), Key]
    public required Guid Id { get; init; }

    [Column("position", TypeName = "int4")]
    public required int Position { get; init; }
}