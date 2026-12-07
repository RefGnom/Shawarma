using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OrderService.Domain;

namespace OrderService.Infrastructure.Dbos;

[Table("orders")]
public class OrderDbo
{
    [Column("id", TypeName = "uuid"), Key]
    public required Guid Id { get; init; }

    [Column("state", TypeName = "int4")]
    public required State State { get; set; }
}