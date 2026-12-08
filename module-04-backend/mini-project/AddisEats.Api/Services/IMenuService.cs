using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public interface IMenuService
{
    IReadOnlyList<MenuItemDto> GetAll(string? category, int page, int pageSize);
    MenuItemDto? GetById(int id);
    MenuItemDto Create(CreateMenuItemRequest request);
}
