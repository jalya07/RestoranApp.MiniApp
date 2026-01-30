using Microsoft.EntityFrameworkCore;
using RestoranApp.DAL.Data;
using RestoranApp.DAL.Models;

namespace RestoranApp.PL.Presentation;

public static class MenuItemPresentation
{
    public static List<MenuItem> menuItems = new();
    // private static readonly RestoranAppDbContext _context;
    public static void AddMenuItem()
    {    
        using var context = new RestoranAppDbContext();
        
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
        
        menuItems.Add(new MenuItem
        {
            Name = name,
            Category = category,
            Price = price
        });
        
        context.menuItems.AddRange(menuItems);
        context.SaveChanges();
        
        Console.WriteLine("Menu item added successfully.");
        Console.Clear();
        
        Console.WriteLine("Current Menu:");
        var items = context.menuItems.ToList();
        foreach (var item in items)
        {
            Console.WriteLine(
                $"ID: {item.Id} | {item.Name} | {item.Category} | {item.Price}"
            );
        }
        
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }
    
    public static void ShowAllMenuItems()
    {
        using var context = new RestoranAppDbContext();

        var items = context.menuItems.ToList();

        Console.WriteLine("Menu Items:");
        foreach (var item in items)
        {
            Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Price: {item.Price}, Category: {item.Category}");
        }
    }
    
    public static void DeleteMenuItem()
    {
        using var context = new RestoranAppDbContext();
        
        Console.WriteLine("Enter the ID of the menu item to delete: ");
        var idInput = Console.ReadLine();
        
        if (!int.TryParse(idInput, out var id))
        {
            Console.WriteLine("Invalid ID. Must be a number.");
            return;
        }
        var itemToRemove = context.menuItems.FirstOrDefault(m => m.Id == id);
        if (itemToRemove == null)
        {
            Console.WriteLine("Menu item not found.");
            return;
        }
        context.menuItems.Remove(itemToRemove);
        context.SaveChanges();
        Console.WriteLine("Menu item deleted successfully.");
        
        Console.Clear();
        Console.WriteLine("Current Menu:");
        var items = context.menuItems.ToList();
        foreach (var item in items)
        {
            Console.WriteLine(
                $"ID: {item.Id} | {item.Name} | {item.Category} | {item.Price}"
            );
        }
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
        
    }

    public static void ShowMenuItemsByCategory()
    {
        using var context = new RestoranAppDbContext();

        Console.WriteLine("Enter category to filter by: ");
        var category = Console.ReadLine();

        var items = context.menuItems
            .Where(m => m.Category.ToLower().Contains(category.ToLower()))
            .ToList();

        if (!items.Any())
        {
            Console.WriteLine("No items found in this category.");
        }
        
        Console.WriteLine($"Menu Items in Category '{category}':");
        
        foreach (var item in items)
        {
            Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Price: {item.Price}, Category: {item.Category}");
        }
        
    }

    public static void AskRetryOrBack()
    {
        Console.WriteLine("Try again or go back? (T/B): ");
        var choice = Console.ReadLine();
        if (choice?.ToUpper() == "T")
        {
            ShowMenuItemsByCategory();
        }
    }
    public static void ShowMenuitemsSortedByPrice()
    {
        using var context = new RestoranAppDbContext();
        Console.WriteLine("Enter menu items sorted by Price:");
        Console.WriteLine("Low to High or High to Low (L/H): ");
        var sortChoice = Console.ReadLine();
        List<MenuItem> items;
        if (sortChoice?.ToUpper() == "L")
        {
            items = context.menuItems
                .OrderBy(m => m.Price)
                .ToList();
        }
        else if (sortChoice?.ToUpper() == "H")
        {
            items = context.menuItems
                .OrderByDescending(m => m.Price)
                .ToList();
        }
        else
        {
            Console.WriteLine("Invalid choice. Must be L or H.");
            return;
        }
        
        Console.WriteLine("Menu Items sorted by Price:");
        foreach (var item in items)
        {
            Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Price: {item.Price}, Category: {item.Category}");
        }
    }
    public static void ShowMenuItemsByPriceRange()
    {
        using var context = new RestoranAppDbContext();
        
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
        
        var items = context.menuItems
            .Where(m => m.Price >= minPrice && m.Price <= maxPrice)
            .ToList();
        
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

    public static void SearchMenuItemByName()
    {
        using var context = new RestoranAppDbContext();

        Console.WriteLine("Enter name to search for: ");
        var name = Console.ReadLine();

        var items = context.menuItems
            .Where(m => m.Name.ToLower().Contains(name.ToLower()))
            .ToList();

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