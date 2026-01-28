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

        var itemToRemove = menuItems.FirstOrDefault(m => m.Id == id);
        if (itemToRemove != null)
        {
            menuItems.Remove(itemToRemove);
            context.SaveChanges();
            Console.WriteLine("Menu item deleted successfully.");
        }
        else
        {
            Console.WriteLine("Menu item not found.");
        }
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
}