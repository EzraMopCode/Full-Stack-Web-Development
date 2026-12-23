namespace AddisEats.Api.Models;

// What the client sends on POST. The server makes the Id.
public record CreateMenuItemRequest(string Name, string Category, decimal PriceEtb);
