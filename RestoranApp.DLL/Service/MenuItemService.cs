using System;
using Microsoft.EntityFrameworkCore;
using RestoranApp.BLL.Dtos.MenuItemDto;
using RestoranApp.BLL.Interface;
using RestoranApp.BLL.Profiles;
using RestoranApp.DAL.Data;
using RestoranApp.DAL.Models;

namespace RestoranApp.BLL.Service
{
    public class MenuItemService: IMenuItemService
    {
        private readonly RestoranAppDbContext restoranAppDbContext;

        public MenuItemService(RestoranAppDbContext restoranAppDbContext)
        {
            this.restoranAppDbContext = restoranAppDbContext;
        }

        public List<MenuItemReturnDto> GetAllMenuItems() =>
            restoranAppDbContext.menuItems
                .Select(m => MenuItemMapper.ToMenuItemReturnDto(m))
                .ToList();

        public async Task<List<MenuItemReturnDto>> GetAllMenuItemsAsync() =>
            await restoranAppDbContext.menuItems
                .Select(m => MenuItemMapper.ToMenuItemReturnDto(m))
                .ToListAsync();

        public void AddMenuItem(MenuItemCreateDto menuItemCreateDto)
        {
            if (string.IsNullOrWhiteSpace(menuItemCreateDto.Name))
                throw new Exception("MenuItem name cannot be empty.");

            if (restoranAppDbContext.menuItems.Any(d => d.Name.Equals(menuItemCreateDto.Name)))
                throw new Exception($"MenuItem with name '{menuItemCreateDto.Name}' already exists.");

            var menuItem = MenuItemMapper.ToMenuItem(menuItemCreateDto);
            restoranAppDbContext.menuItems.Add(menuItem);
            restoranAppDbContext.SaveChanges();
        }

        public async Task AddMenuItemAsync(MenuItemCreateDto menuItemCreateDto)
        {
            if (string.IsNullOrWhiteSpace(menuItemCreateDto.Name))
                throw new Exception("MenuItem name cannot be empty.");

            if (await restoranAppDbContext.menuItems.AnyAsync(d => d.Name.Equals(menuItemCreateDto.Name)))
                throw new Exception($"MenuItem with name '{menuItemCreateDto.Name}' already exists.");

            var menuItem = MenuItemMapper.ToMenuItem(menuItemCreateDto);
            restoranAppDbContext.menuItems.Add(menuItem);
            await restoranAppDbContext.SaveChangesAsync();
        }
        public MenuItemReturnDto GetMenuItemByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Menu item name cannot be empty");

            var menuItem = restoranAppDbContext.menuItems
                .FirstOrDefault(d => d.Name.Equals(name));
            if (menuItem == null)
                throw new Exception($"MenuItem with name '{name}' not found");
            return MenuItemMapper.ToMenuItemReturnDto(menuItem);
        }

        public async Task<MenuItemReturnDto> GetMenuItemByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Menu item name cannot be empty");

            var menuItem = await restoranAppDbContext.menuItems
                .FirstOrDefaultAsync(d => d.Name.Equals(name));

            if (menuItem == null)
                throw new Exception($"MenuItem with name '{name}' not found");

            return MenuItemMapper.ToMenuItemReturnDto(menuItem);
        }

        public List<MenuItemReturnDto> GetMenuItemsByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                throw new Exception("Category cannot be empty");

            return restoranAppDbContext.menuItems
                .Where(m => m.Category.Equals(category))
                .Select(m => MenuItemMapper.ToMenuItemReturnDto(m))
                .ToList();
        }

        public async Task<List<MenuItemReturnDto>> GetMenuItemsByCategoryAsync(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                throw new Exception("Category cannot be empty");

            return await restoranAppDbContext.menuItems
                .Where(m => m.Category.Equals(category))
                .Select(m => MenuItemMapper.ToMenuItemReturnDto(m))
                .ToListAsync();
        }

        public List<MenuItemReturnDto> GetMenuItemsByPrice(int price)
        {
            if(price<=0)
                throw new Exception("Price cannot be negative or zero");
            return restoranAppDbContext.menuItems
                .Where((m => m.Price.Equals(price)))
                .Select((m => MenuItemMapper.ToMenuItemReturnDto(m)))
                .ToList();
        }

        public async Task<List<MenuItemReturnDto>> GetMenuItemsByPriceAsync(int price)
        {
            if (price<=0)
                throw new Exception("Price cannot be negative");
            return await restoranAppDbContext.menuItems
                .Where(m=>m.Price.Equals(price))
                .Select((m => MenuItemMapper.ToMenuItemReturnDto(m)))
                .ToListAsync();
        }

        public List<MenuItemReturnDto> GetMenuItemBySearch(string search)
        {
            if(string.IsNullOrWhiteSpace(search))
                throw new Exception("Search cannot be empty");
            return restoranAppDbContext.menuItems
                .Where(m => m.Name.Contains(search))
                .Select(m=>MenuItemMapper.ToMenuItemReturnDto(m))
                .ToList();
        }

        public async Task<List<MenuItemReturnDto>> GetMenuItemBySearchAsync(string search)
        {
            if(string.IsNullOrWhiteSpace(search))
                throw new Exception("Search cannot be empty");
            return await restoranAppDbContext.menuItems
                .Where(m=>m.Name.Contains(search))
                .Select(m=>MenuItemMapper.ToMenuItemReturnDto(m))
                .ToListAsync();
        }
        
        

    }

   
}