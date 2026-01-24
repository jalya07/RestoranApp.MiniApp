using System;
using Microsoft.EntityFrameworkCore;
using RestoranApp.BLL.Dtos.MenuItemDto;
using RestoranApp.BLL.Profiles;
using RestoranApp.DAL.Data;
using RestoranApp.DAL.Models;

namespace RestoranApp.BLL.Service
{
    public class MenuItemService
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

        public async Task<MenuItemReturnDto> GetMenuItemByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Menu item name cannot be empty.");

            var menuItem = await restoranAppDbContext.menuItems
                .FirstOrDefaultAsync(d => d.Name.Equals(name));

            if (menuItem == null)
                throw new Exception($"MenuItem with name '{name}' not found.");

            return MenuItemMapper.ToMenuItemReturnDto(menuItem);
        }

        public List<MenuItemReturnDto> GetMenuItemsByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                throw new Exception("Category cannot be empty.");

            return restoranAppDbContext.menuItems
                .Where(m => m.Category.Equals(category))
                .Select(m => MenuItemMapper.ToMenuItemReturnDto(m))
                .ToList();
        }

        public async Task<List<MenuItemReturnDto>> GetMenuItemsByCategoryAsync(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                throw new Exception("Category cannot be empty.");

            return await restoranAppDbContext.menuItems
                .Where(m => m.Category.Equals(category))
                .Select(m => MenuItemMapper.ToMenuItemReturnDto(m))
                .ToListAsync();
        }

        public List<MenuItemReturnDto> GetMenuItemsByPriceRange(int minPrice, int maxPrice)
        {
            if (minPrice < 0 || maxPrice < 0)
                throw new Exception("Price cannot be negative.");

            if (minPrice > maxPrice)
                throw new Exception("Minimum price cannot be greater than maximum price.");

            return restoranAppDbContext.menuItems
                .Where(m => m.Price >= minPrice && m.Price <= maxPrice)
                .Select(m => MenuItemMapper.ToMenuItemReturnDto(m))
                .ToList();
        }

        public async Task<List<MenuItemReturnDto>> GetMenuItemsByPriceRangeAsync(int minPrice, int maxPrice)
        {
            if (minPrice < 0 || maxPrice < 0)
                throw new Exception("Price cannot be negative.");

            if (minPrice > maxPrice)
                throw new Exception("Minimum price cannot be greater than maximum price.");

            return await restoranAppDbContext.menuItems
                .Where(m => m.Price >= minPrice && m.Price <= maxPrice)
                .Select(m => MenuItemMapper.ToMenuItemReturnDto(m))
                .ToListAsync();
        }

        public List<MenuItemReturnDto> SearchMenuItems(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                throw new Exception("Search term cannot be empty.");

            return restoranAppDbContext.menuItems
                .Where(m => m.Name.Contains(searchTerm) || m.Category.Contains(searchTerm))
                .Select(m => MenuItemMapper.ToMenuItemReturnDto(m))
                .ToList();
        }

        public async Task<List<MenuItemReturnDto>> SearchMenuItemsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                throw new Exception("Search term cannot be empty.");

            return await restoranAppDbContext.menuItems
                .Where(m => m.Name.Contains(searchTerm) || m.Category.Contains(searchTerm))
                .Select(m => MenuItemMapper.ToMenuItemReturnDto(m))
                .ToListAsync();
        }

       
    }
}