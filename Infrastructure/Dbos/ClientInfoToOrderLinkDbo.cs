using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderService.Infrastructure.Dbos;

[Table("client_info_to_order_link")]
public class ClientInfoToOrderLinkDbo
{
    [Column("id", TypeName = "uuid"), Key]
    public required Guid Id { get; init; }

    [Column("client_info_id", TypeName = "uuid")]
    public required Guid ClientInfoId { get; init; }

    [Column("order_id", TypeName = "uuid")]
    public required Guid OrderId { get; init; }
}