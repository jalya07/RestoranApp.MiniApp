using System;
using RestoranApp.BLL.Dtos.MenuItemDto;
using RestoranApp.DAL.Models;

namespace RestoranApp.BLL.Profiles
{
    public class MenuItemMapper
    {
        public static MenuItemReturnDto ToMenuItemReturnDto(MenuItem menuItem) =>
            new MenuItemReturnDto
            {
                Name = menuItem.Name,
                Price = menuItem.Price,
                Category = menuItem.Category
            };

        public static MenuItem ToMenuItem(MenuItemCreateDto menuItemCreateDto) =>
            new MenuItem
            {
                Name = menuItemCreateDto.Name,
                Price = menuItemCreateDto.Price,
                Category = menuItemCreateDto.Category
            };
    }
}