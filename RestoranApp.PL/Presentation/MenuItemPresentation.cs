using Microsoft.EntityFrameworkCore;
using RestoranApp.BLL.Dtos.MenuItemDto;
using RestoranApp.BLL.Interface;
using RestoranApp.DAL.Data;
using RestoranApp.DAL.Models;

namespace RestoranApp.PL.Presentation;

public static  class MenuItemPresentation
{
    // public static List<MenuItem> menuItems = new();
    // private static readonly IMenuItemService menuItemService;
    private static IMenuItemService _menuItemService;

    public static void Initialize(IMenuItemService menuItemService)
    {
        _menuItemService = menuItemService; 
    }
    public static async Task AddMenuItem()
    {   
        
        Console.WriteLine("Name: ");
        var name = Console.ReadLine();
        
        Console.WriteLine("Price: ");
        var priceInput = Console.ReadLine();
        
        Console.WriteLine("Category: ");
        var category = Console.ReadLine();
        
        if (!int.TryParse(priceInput, out var price))
        {
            Console.WriteLine("Invalid price. Must be a number.");
            return;
        }
        
        await _menuItemService.AddMenuItemAsync(new MenuItemCreateDto
        {
            Name = name,
            Price = price,
            Category = category
        });
        
        Console.WriteLine("Menu item added successfully.");
        Console.Clear();
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }
    
    public static async Task ShowAllMenuItems()
    {
        var items = await _menuItemService.GetAllMenuItemsAsync();
        if (!items.Any())
        {
            Console.WriteLine("No menu items found.");
            return;
        }
        Console.WriteLine("Menu Items:");
        foreach (var item in items)
        {
            Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Price: {item.Price}, Category: {item.Category}");
        }
    }
    
    public static async Task DeleteMenuItem()
    {
        
        Console.WriteLine("Enter the ID of the menu item to delete: ");
        var idInput = Console.ReadLine();
        
        if (!int.TryParse(idInput, out var id))
        {
            Console.WriteLine("Invalid ID. Must be a number.");
            return;
        }

        try
        {
            await _menuItemService.DeleteAsync(id);
            Console.WriteLine("Menu item deleted successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("Menu Items");
        await ShowAllMenuItems();
        
    }

    public static async Task ShowMenuItemsByCategory()
    {
        Console.WriteLine("Enter category to filter by: ");
        var category = Console.ReadLine();
        Console.WriteLine($"Menu Items in Category '{category}':");
        var items = await _menuItemService.GetMenuItemsByCategoryAsync(category);
        if (!items.Any())
        {
            Console.WriteLine("No items found in this category.");
            return;
        }
        foreach (var item in items)
        {
            Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Price: {item.Price}, Category: {item.Category}");
        }   
        
    }

    public static async Task AskRetryOrBack()
    {
        Console.WriteLine("Try again or go back? (T/B): ");
        var choice = Console.ReadLine();
        if (choice?.ToUpper() == "T")
        {
           await ShowMenuItemsByCategory();
        }
    }
    
    public static async Task ShowMenuItemsByPriceRange()
    {
        Console.WriteLine("Enter minimum price: ");
        var minPriceInput = Console.ReadLine();
        
        Console.WriteLine("Enter maximum price: ");
        var maxPriceInput = Console.ReadLine();
        
        if (!decimal.TryParse(minPriceInput, out var minPrice) ||
            !decimal.TryParse(maxPriceInput, out var maxPrice))
        {
            Console.WriteLine("Invalid price range. Must be numbers.");
            return;
        }
        if (minPrice > maxPrice)
        {
            Console.WriteLine("Min price cannot be greater than max price.");
            Console.ReadLine();
            return;
        }
        
        var items = await _menuItemService.GetMenuItemsByPriceRangeAsync(minPrice, maxPrice);
        
        if (!items.Any())
        {
            Console.WriteLine("No items found in this price range.");
            return;
        }
        
        Console.WriteLine($"Menu Items in Price Range {minPrice} - {maxPrice}:");
        foreach (var item in items)
        {
            Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Price: {item.Price}, Category: {item.Category}");
        }
    }

    public static async Task SearchMenuItemByName()
    {
        Console.WriteLine("Enter name to search for: ");
        var name = Console.ReadLine();
        var items = await _menuItemService.SearchMenuItemsByNameAsync(name);
        if (!items.Any())
        {
            Console.WriteLine("No items found with this name.");
            return;
        }

        Console.WriteLine($"Menu Items matching '{name}':");
        foreach (var item in items)
        {
            Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Price: {item.Price}, Category: {item.Category}");
        }
    }
    
}