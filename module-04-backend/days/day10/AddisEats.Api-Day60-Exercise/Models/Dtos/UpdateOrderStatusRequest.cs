namespace AddisEats.Api.Models.Dtos;

// What the client sends on PATCH: the new status only.
public record UpdateOrderStatusRequest(OrderStatus Status);
