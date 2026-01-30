using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RestoranApp.BLL.Dtos.MenuItemDto;
using RestoranApp.BLL.Interface;
using RestoranApp.BLL.Profiles;
using RestoranApp.DAL.Interface;
using RestoranApp.DAL.Models;



namespace RestoranApp.BLL.Service
{
    public class MenuItemService(IRepository<MenuItem>_menuRepo,IMapper mapper): IMenuItemService
    {
        public async Task<List<MenuItemReturnDto>> GetAllMenuItemsAsync() =>
            await _menuRepo.GetAll()
                .Select(m => MenuItemMapper.ToMenuItemReturnDto(m))
                .ToListAsync();


        public async Task AddMenuItemAsync(MenuItemCreateDto menuItemCreateDto)
        {
            if (string.IsNullOrWhiteSpace(menuItemCreateDto.Name))
                throw new Exception("MenuItem name cannot be empty.");

            if (await _menuRepo.GetAll().AnyAsync(d => d.Name.Equals(menuItemCreateDto.Name)))
                throw new Exception($"MenuItem with name '{menuItemCreateDto.Name}' already exists.");

            var menuItem = MenuItemMapper.ToMenuItem(menuItemCreateDto);
            _menuRepo.AddAsync(menuItem);
            await _menuRepo.SaveChangesAsync();
        }

        public async Task<MenuItemReturnDto> GetMenuItemByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Menu item name cannot be empty");

            var menuItem = await _menuRepo.GetAll().FirstOrDefaultAsync(d => d.Name.Equals(name));

            if (menuItem == null)
                throw new Exception($"MenuItem with name '{name}' not found");

            return MenuItemMapper.ToMenuItemReturnDto(menuItem);
        }
        
        public async Task<List<MenuItemReturnDto>> GetMenuItemsByCategoryAsync(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                throw new Exception("Category cannot be empty");

            return await _menuRepo.GetAll(m=>m.Category.Equals(category))
                .Select(m => MenuItemMapper.ToMenuItemReturnDto(m))
                .ToListAsync();
        }
        
        public async Task<List<MenuItemReturnDto>> GetMenuItemsByPriceAsync(int price)
        {
            if (price<=0)
                throw new Exception("Price cannot be negative");
            return await _menuRepo.GetAll(m => m.Price.Equals(price))
                .Select((m => MenuItemMapper.ToMenuItemReturnDto(m)))
                .ToListAsync();
        }
        
        public async Task<List<MenuItemReturnDto>> GetMenuItemBySearchAsync(string search)
        {
            if(string.IsNullOrWhiteSpace(search))
                throw new Exception("Search cannot be empty");
            return await _menuRepo.GetAll(m => m.Name.Contains(search))
                .Select(m=>MenuItemMapper.ToMenuItemReturnDto(m))
                .ToListAsync();
        }
        
    }

   
}