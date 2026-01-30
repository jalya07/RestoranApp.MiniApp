using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RestoranApp.BLL.Dtos.MenuItemDto;
using RestoranApp.BLL.Exceptions;
using RestoranApp.BLL.Interface;
using RestoranApp.BLL.Profiles;
using RestoranApp.DAL.Interface;
using RestoranApp.DAL.Models;



namespace RestoranApp.BLL.Service
{
    public class MenuItemService: IMenuItemService
    {
        private readonly IRepository<MenuItem> _menuRepo;

        public MenuItemService(IRepository<MenuItem> menuRepo)
        {
            _menuRepo = menuRepo;
        }
        
        public async Task<List<MenuItemReturnDto>> GetAllMenuItemsAsync() =>
            await _menuRepo.GetAll()
                .Select(m => MenuItemMapper.ToMenuItemReturnDto(m))
                .ToListAsync();


        public async Task AddMenuItemAsync(MenuItemCreateDto menuItemCreateDto)
        {
            if (string.IsNullOrWhiteSpace(menuItemCreateDto.Name))
                throw new ValidationException("MenuItem name cannot be empty.");

            if (await _menuRepo.GetAll().AnyAsync(d => d.Name.Equals(menuItemCreateDto.Name)))
                throw new DuplicateException($"MenuItem with name '{menuItemCreateDto.Name}' already exists.");

            var menuItem = MenuItemMapper.ToMenuItem(menuItemCreateDto);
            _menuRepo.AddAsync(menuItem);
            await _menuRepo.SaveChangesAsync();
        }

        public async Task<MenuItemReturnDto> GetMenuItemByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ValidationException("Menu item name cannot be empty");

            var menuItem = await _menuRepo.GetAll().FirstOrDefaultAsync(d => d.Name.Equals(name));

            if (menuItem == null)
                throw new NotFoundException($"MenuItem with name '{name}' not found");

            return MenuItemMapper.ToMenuItemReturnDto(menuItem);
        }
        
        public async Task<List<MenuItemReturnDto>> GetMenuItemsByCategoryAsync(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                throw new ValidationException("Category cannot be empty");

            return await _menuRepo.GetAll(m=>m.Category.ToLower().Contains(category.ToLower()))
                .Select(m => MenuItemMapper.ToMenuItemReturnDto(m))
                .ToListAsync();
        }
        
        public async Task<List<MenuItemReturnDto>> GetMenuItemsByPriceAsync(int price)
        {
            if (price<=0)
                throw new ValidationException("Price cannot be negative");
            return await _menuRepo.GetAll(m => m.Price.Equals(price))
                .Select((m => MenuItemMapper.ToMenuItemReturnDto(m)))
                .ToListAsync();
        }
        
        public async Task<List<MenuItemReturnDto>> GetMenuItemBySearchAsync(string search)
        {
            if(string.IsNullOrWhiteSpace(search))
                throw new ValidationException("Search cannot be empty");
            return await _menuRepo.GetAll(m => m.Name.Contains(search))
                .Select(m=>MenuItemMapper.ToMenuItemReturnDto(m))
                .ToListAsync();
        }
        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
                throw new ValidationException("Id cannot be zero or negative");
            var menuItem = await _menuRepo.GetByIdAsync(id);
            if (menuItem == null)
                throw new NotFoundException($"Menu item with id {id} not found");
            _menuRepo.Delete(menuItem);
            await _menuRepo.SaveChangesAsync();
        }

        

        public Task<List<MenuItemReturnDto>> GetMenuItemsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            if (minPrice < 0 || maxPrice < 0)
                throw new ValidationException("Prices cannot be negative");
            if (minPrice > maxPrice)
                throw new ValidationException("Minimum price cannot be greater than maximum price");

            return _menuRepo.GetAll(m => m.Price >= minPrice && m.Price <= maxPrice)
                .Select(m => MenuItemMapper.ToMenuItemReturnDto(m))
                .ToListAsync();
        }

        public Task<List<MenuItemReturnDto>> SearchMenuItemsByNameAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                throw new ValidationException("Search term cannot be empty");

            return _menuRepo.GetAll(m => m.Name.ToLower().Contains(searchTerm.ToLower()))
                .Select(m => MenuItemMapper.ToMenuItemReturnDto(m))
                .ToListAsync();
        }
    }

   
}