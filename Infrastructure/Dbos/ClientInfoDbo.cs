using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderService.Infrastructure.Dbos;

[Table("client_infos")]
public class ClientInfoDbo
{
    [Column("id", TypeName = "uuid"), Key]
    public required Guid Id { get; init; }


    [Column("name", TypeName = "varchar(127)")]
    public required string ClientName { get; init; }
}