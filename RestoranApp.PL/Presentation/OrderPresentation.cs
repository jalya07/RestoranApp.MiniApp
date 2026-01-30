using System.Net.NetworkInformation;
using RestoranApp.BLL.Exceptions;
using RestoranApp.BLL.Interface;
using RestoranApp.DAL.Data;
using RestoranApp.DAL.Models;

namespace RestoranApp.PL.Presentation;

public static class OrderPresentation
{
    // public static List<Order> orders = new();
    
    private static IOrderService _orderService;

    public static void Initialize(IOrderService orderService)
    {
        _orderService = orderService;
    }
    public  static async Task AddOrder()
    {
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
        
        await _orderService.AddOrderAsync(new BLL.Dtos.OrderDto.OrderCreateDto
        {
            TotalAmount = totalAmount,
            Date = date
        });
        
        Console.WriteLine("Order added successfully.");
        Console.Clear();
        
        await ShowAllOrders();
    }

    public static async Task DeleteOrder()
    {
        Console.WriteLine("Enter Order ID to delete: ");
        var idInput = Console.ReadLine();
        if (!int.TryParse(idInput, out var id))
        {
            Console.WriteLine("Invalid ID. Must be a number.");
            return;
        }
        await _orderService.RemoveOrderAsync(id);
        Console.WriteLine("Order deleted successfully.");
        await ShowAllOrders();
    }
    public static async Task ShowAllOrders()
    {
         var orders = await _orderService.GetAllOrdersAsync();
        Console.WriteLine("Orders:");
        foreach (var order in orders)
        {
            Console.WriteLine($"ID: {order.Id} | Total Amount: {order.TotalAmount} | Date: {order.Date}");
        }
        
    }

    public static async Task ShowAllOrdersByDate()
    {
        Console.WriteLine("Enter date (dd-MM-yyyy): ");
        var dateInput = Console.ReadLine();
        if (!DateTime.TryParse(dateInput, out var date))
        {
            Console.WriteLine("Invalid date format.");
            return;
        }

        var orders = await _orderService.GetOrdersByDateAsync(date);
        if (!orders.Any())
        {
            throw new NotFoundException("No orders found on this date.");
            return;
        }

        Console.WriteLine($"Orders on {date.ToShortDateString()}:");
        foreach (var order in orders)
        {
            Console.WriteLine($"ID: {order.Id} | Total Amount: {order.TotalAmount} | Date: {order.Date}");
        }
    }

    public static async Task ShowAllOrdersByDateRange()
    {
        Console.WriteLine("Enter start date (dd-MM-yyyy): ");
        var startDateInput = Console.ReadLine();
        Console.WriteLine("Enter end date (dd-MM-yyyy): ");
        var endDateInput = Console.ReadLine();
        if (!DateTime.TryParse(startDateInput, out var startDate) || !DateTime.TryParse(endDateInput, out var endDate))
        {
            Console.WriteLine("Invalid date format.");
            return;
        }
        var orders = await _orderService.GetOrdersByDatesIntervalAsync(startDate, endDate);
        if (!orders.Any())
        {
            throw new NotFoundException("No orders found on this date.");
            return;
        }
        Console.WriteLine($"Orders from {startDate.ToShortDateString()} to {endDate.ToShortDateString()}:");
        foreach (var order in orders)
        {
            Console.WriteLine($"ID: {order.Id} | Total Amount: {order.TotalAmount} | Date: {order.Date}");
        }
    }

    public static async Task ShowAllOrdersByPriceRange()
    {
        Console.WriteLine("Enter minimum price: ");
        var minPriceInput = Console.ReadLine();
        Console.WriteLine("Enter maximum price: ");
        var maxPriceInput = Console.ReadLine();
        if (!decimal.TryParse(minPriceInput, out var minPrice) || !decimal.TryParse(maxPriceInput, out var maxPrice))
        {
            throw new NotFoundException("Minimum price must be a number.");
            return;
        }
        var orders = await _orderService.GetOrdersByPriceIntervalAsync(minPrice,maxPrice);

        if (!orders.Any())
        {
            Console.WriteLine("No orders found in this price range.");
            return;
        }

        Console.WriteLine($"Orders in Price Range {minPrice} - {maxPrice}:");
        await ShowAllOrders();
    }

    public static async Task ShowAllOrdersByNumber()
    {
        Console.WriteLine("Enter order number (ID): ");
        var numberInput = Console.ReadLine();
        if (!int.TryParse(numberInput, out var number))
        {
            Console.WriteLine("Invalid number. Must be a number.");
            return;
        }
        await _orderService.GetOrderByNoAsync(number);
        
        Console.WriteLine($"Orders with ID: {number}:");
        foreach (var order in await _orderService.GetAllOrdersAsync())
        {
            if (order.Id == number)
            {
                Console.WriteLine($"ID: {order.Id} | Total Amount: {order.TotalAmount} | Date: {order.Date}");
            }
        }
    }
}