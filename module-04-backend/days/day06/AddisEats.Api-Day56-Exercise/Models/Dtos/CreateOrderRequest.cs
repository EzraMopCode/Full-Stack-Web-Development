namespace AddisEats.Api.Models.Dtos;

// What the client sends on POST. The server makes the Id and Status.
public record CreateOrderRequest(int RestaurantId, string Area, int Qty);
