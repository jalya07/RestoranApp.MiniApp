using System;

namespace RestoranApp.BLL.Dtos.MenuItemDto
{
    public class MenuItemReturnDto
    {
        public int Id { get; set; }  
        public string Name { get; set; } = null!;
        public int Price { get; set; }
        public string Category { get; set; } = null!;
    }
}