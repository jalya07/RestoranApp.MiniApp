using RestoranApp.BLL.Interface;
using RestoranApp.DAL.Data;
using RestoranApp.DAL.Models;

namespace RestoranApp.PL.Presentation;

public static class OrderPresentation
{
    public static List<Order> orders = new();
    
    private static IOrderService _orderService;

    public static void Initialize(IOrderService orderService)
    {
        _orderService = orderService;
    }
    public  static void AddOrder()
    {
        using var context = new RestoranAppDbContext();
        
        Console.WriteLine("Total Amount: ");
        var totalAmountInput = Console.ReadLine();
        
        Console.WriteLine("Date (yyyy-MM-dd): ");
        var dateInput = Console.ReadLine();
        
        if (!decimal.TryParse(totalAmountInput, out var totalAmount))
        {
            Console.WriteLine("Invalid total amount. Must be a number.");
            return;
        }
        
        if (!DateTime.TryParse(dateInput, out var date))
        {
            Console.WriteLine("Invalid date format.");
            return;
        }
        
        orders.Add(new Order
        {
            TotalAmount = totalAmount,
            Date = date
        });
        
        context.orders.AddRange(orders);
        context.SaveChanges();
        
        Console.WriteLine("Order added successfully.");
        Console.Clear();
        
        ShowAllOrders();
    }

    public static void DeleteOrder()
    {
        using var context = new RestoranAppDbContext();
        Console.WriteLine("Enter Order ID to delete: ");
        var idInput = Console.ReadLine();
        if (!int.TryParse(idInput, out var id))
        {
            Console.WriteLine("Invalid ID. Must be a number.");
            return;
        }
        var order = context.orders.Find(id);
        if (order == null)
        {
            Console.WriteLine("Order not found.");
            return;
        }
        context.orders.Remove(order);
        context.SaveChanges();
        Console.WriteLine("Order deleted successfully.");
        ShowAllOrders();
    }
    public static void ShowAllOrders()
    {
        using var context = new RestoranAppDbContext();
        var orders = context.orders.ToList();;
        Console.WriteLine("Orders:");
        foreach (var order in orders)
        {
            Console.WriteLine($"ID: {order.Id} | Total Amount: {order.TotalAmount} | Date: {order.Date}");
        }
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
        
    }

    public static void ShowAllOrdersByDate()
    {
        using var context = new RestoranAppDbContext();
        Console.WriteLine("Enter date (yyyy-MM-dd): ");
        var dateInput = Console.ReadLine();
        if (!DateTime.TryParse(dateInput, out var date))
        {
            Console.WriteLine("Invalid date format.");
            return;
        }
        var orders = context.orders
            .Where(o => o.Date.Date == date.Date)
            .ToList();
        if (!orders.Any())
        {
            Console.WriteLine("No orders found on this date.");
            return;
        }
        Console.WriteLine($"Orders on {date.ToShortDateString()}:");
        foreach (var order in orders)
        {          
            Console.WriteLine($"ID: {order.Id} | Total Amount: {order.TotalAmount} | Date: {order.Date}");
        }
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }

    public static void ShowAllOrdersByDateRange()
    {
        using var context = new RestoranAppDbContext();
        Console.WriteLine("Enter start date (yyyy-MM-dd): ");
        var startDateInput = Console.ReadLine();
        Console.WriteLine("Enter end date (yyyy-MM-dd): ");
        var endDateInput = Console.ReadLine();
        if (!DateTime.TryParse(startDateInput, out var startDate) || !DateTime.TryParse(endDateInput, out var endDate))
        {
            Console.WriteLine("Invalid date format.");
            return;
        }
        if (startDate > endDate)
        {
            Console.WriteLine("Start date cannot be after end date.");
            Console.ReadLine();
            return;
        }
        var orders = context.orders
            .Where(o => o.Date.Date >= startDate.Date && o.Date.Date <= endDate.Date)
            .ToList();
        if (!orders.Any())
        {
            Console.WriteLine("No orders found in this date range.");
            return;
        }
        Console.WriteLine($"Orders from {startDate.ToShortDateString()} to {endDate.ToShortDateString()}:");
        foreach (var order in orders)
        {           
            Console.WriteLine($"ID: {order.Id} | Total Amount: {order.TotalAmount} | Date: {order.Date}");
        }
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine(); 
    }

    public static void ShowAllOrdersByPriceRange()
    {
        using var context = new RestoranAppDbContext();
        Console.WriteLine();
        Console.WriteLine("Enter minimum price: ");
        var minPriceInput = Console.ReadLine();
        Console.WriteLine("Enter maximum price: ");
        var maxPriceInput = Console.ReadLine();
        if (!decimal.TryParse(minPriceInput, out var minPrice) || !decimal.TryParse(maxPriceInput, out var maxPrice))
        {
            Console.WriteLine("Invalid price input. Must be numbers.");
            return;
        }

        if (minPrice > maxPrice)
        {
            Console.WriteLine("Min price cannot be greater than max price.");
            Console.ReadLine();
            return;
        }
        var orders = context.orders
            .Where(o => o.TotalAmount >= minPrice && o.TotalAmount <= maxPrice)
            .ToList();
        if (!orders.Any())
        {
            Console.WriteLine("No orders found in this price range.");
            return;
        }
        Console.WriteLine($"Orders in Price Range {minPrice} - {maxPrice}:");
        foreach (var order in orders)
        {  
            Console.WriteLine($"ID: {order.Id} | Total Amount: {order.TotalAmount} | Date: {order.Date}");
        }
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }
    public static void ShowAllOrdersByNumber()
    {
        using var context = new RestoranAppDbContext();
        Console.WriteLine("Enter order number (ID): ");
        var numberInput = Console.ReadLine();
        if (!int.TryParse(numberInput, out var number))
        {
            Console.WriteLine("Invalid number. Must be a number.");
            return;
        }
        var orders = context.orders.Where(o => o.Id == number).ToList();
        if (!orders.Any())
        {
            Console.WriteLine("No orders found with this ID.");
            return;
        }
        Console.WriteLine($"Orders with ID: {number}:");
        foreach (var order in orders)
        {
            Console.WriteLine($"ID: {order.Id} | Total Amount: {order.TotalAmount} | Date: {order.Date}");
        }
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }
}