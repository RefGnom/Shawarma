using System.ComponentModel.DataAnnotations;

namespace OrderService.Api.Models.Order;

public class ClientInfoRequest
{
    [Required(AllowEmptyStrings = false)]
    public required string ClientName { get; init; }
}