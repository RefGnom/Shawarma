namespace OrderService.Domain;

public record MenuItem(
    string NamedId,
    string Name,
    decimal Cost
);