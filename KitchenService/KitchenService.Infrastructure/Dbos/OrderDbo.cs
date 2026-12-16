using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using KitchenService.Domain;

namespace KitchenService.Infrastructure.Dbos;

[Table("kitchen_orders")]
public class OrderDbo
{
    [Column("id", TypeName = "uuid"), Key]
    public required Guid Id { get; init; }

    [Column("number", TypeName = "varchar(7)")]
    public required string Number { get; init; }

    [Column("state", TypeName = "int4")]
    public required OrderState State { get; set; }
}