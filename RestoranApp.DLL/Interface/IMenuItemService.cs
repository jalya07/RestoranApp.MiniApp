using RestoranApp.BLL.Dtos.MenuItemDto;

namespace RestoranApp.BLL.Interface;

public interface IMenuItemService
{
     List<MenuItemReturnDto> GetAllMenuItems();
     Task<List<MenuItemReturnDto>> GetAllMenuItemsAsync();
     void AddMenuItem(MenuItemCreateDto menuItemCreateDto);
     Task AddMenuItemAsync(MenuItemCreateDto menuItemCreateDto);
     MenuItemReturnDto GetMenuItemByName(string name);
     Task<MenuItemReturnDto> GetMenuItemByNameAsync(string name);
     List<MenuItemReturnDto> GetMenuItemsByCategory(string category);
     Task<List<MenuItemReturnDto>> GetMenuItemsByCategoryAsync(string category);
     List<MenuItemReturnDto> GetMenuItemsByPrice(int price);
     Task<List<MenuItemReturnDto>> GetMenuItemsByPriceAsync(int price);
     List<MenuItemReturnDto> GetMenuItemBySearch(string search);
     Task<List<MenuItemReturnDto>> GetMenuItemBySearchAsync(string search);


}