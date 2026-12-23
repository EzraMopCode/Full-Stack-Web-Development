using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

// The controller depends on this interface, not on MenuService.
public interface IMenuService
{
    IReadOnlyList<MenuItem> GetAll(string? category);
    MenuItem? GetById(int id);
    MenuItem Add(string name, string category, decimal priceEtb);
}
