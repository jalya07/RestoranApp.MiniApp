using System;
using AutoMapper;
using RestoranApp.BLL.Dtos.MenuItemDto;
using RestoranApp.DAL.Models;

namespace RestoranApp.BLL.Profiles
{
    public class MenuItemMapper
    {
        public static MenuItemReturnDto ToMenuItemReturnDto(MenuItem menuItem) =>
            new MenuItemReturnDto
            {
                Id = menuItem.Id,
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