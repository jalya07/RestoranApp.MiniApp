using RestoranApp.BLL.Dtos.MenuItemDto;

namespace RestoranApp.BLL.Interface;

public interface IMenuItemService
{
     Task<List<MenuItemReturnDto>> GetAllMenuItemsAsync();
     Task AddMenuItemAsync(MenuItemCreateDto menuItemCreateDto);
     Task<MenuItemReturnDto> GetMenuItemByNameAsync(string name);
     Task<List<MenuItemReturnDto>> GetMenuItemsByCategoryAsync(string category);
     Task<List<MenuItemReturnDto>> GetMenuItemsByPriceAsync(int price);
     Task<List<MenuItemReturnDto>> GetMenuItemBySearchAsync(string search);
     Task DeleteAsync(int id);
     Task<List<MenuItemReturnDto>> GetMenuItemsByPriceRangeAsync(decimal minPrice, decimal maxPrice);
     Task<List<MenuItemReturnDto>> SearchMenuItemsByNameAsync(string searchTerm);




}