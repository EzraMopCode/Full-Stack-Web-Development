namespace AddisEats.Api.Models.Dtos;

/// <summary>A menu item as clients see it.</summary>
/// <param name="Id">Menu item id.</param>
/// <param name="RestaurantId">The restaurant selling it.</param>
/// <param name="Name">Dish name, e.g. Doro Wat.</param>
/// <param name="Category">e.g. Mains or Drinks.</param>
/// <param name="PriceEtb">Price in ETB, e.g. 320.</param>
public record MenuItemDto(int Id, int RestaurantId, string Name, string Category, decimal PriceEtb);
