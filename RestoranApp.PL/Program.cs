using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RestoranApp.BLL.Service;
using RestoranApp.DAL.Data;
using RestoranApp.DAL.Models;
using RestoranApp.PL.Presentation;

namespace RestoranApp.PL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // var serviceCollection = new ServiceCollection();
            // serviceCollection.AddDbContext<RestoranAppDbContext>(options =>
            // {
            //     options.UseSqlServer("Server=localhost,1433;Database=Rest" + "oranApp;User Id=sa;Password=CodeWithArjun123;TrustServerCertificate=True;");
            // });

            Console.WriteLine("Press Enter...");
            Console.ReadLine();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Restoran App is running...");
                Console.WriteLine();
                Console.WriteLine("Please choose an option:");
                Console.WriteLine("1 - Manage menu items");
                Console.WriteLine("2 - Manage orders");
                Console.WriteLine("0 - Exit");
                Console.Write("Choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowMenuManagement();
                        break;
                    case "2":
                        ShowOrderManagement();
                        break;
                    case "0":
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        Console.WriteLine("Press Enter to continue...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private static void ShowMenuManagement()
        {
            Console.Clear();
            Console.WriteLine("Menu management (placeholder)");
            Console.WriteLine("1. Show all menu items");
            Console.WriteLine("2. Add new menu item");
            Console.WriteLine("3. Delete menu item");
            Console.WriteLine("4. Categories management ");
            Console.WriteLine("5.Show items sorted by price  ");
            Console.WriteLine("6.Show items by price range");
            Console.WriteLine("7.Search menu item by name");
            Console.WriteLine("0. Back");
            Console.Write("Choice: ");

            var choise = Console.ReadLine();

            switch (choise)
            {
                case "1":
                    Console.WriteLine("Showing all menu items ");
                    MenuItemPresentation.ShowAllMenuItems();
                    break;
                case "2":
                    Console.WriteLine("Add new menu item ");
                    MenuItemPresentation.AddMenuItem();
                    break;
                case "3":
                    Console.WriteLine("Delete menu item ");
                    MenuItemPresentation.DeleteMenuItem();
                    break;
                case "4":
                    Console.WriteLine("Categories management ");
                    MenuItemPresentation.ShowMenuItemsByCategory();
                    MenuItemPresentation.AskRetryOrBack();
                    break;
                case "5":
                    Console.WriteLine("Prices management ");
                    MenuItemPresentation.ShowMenuitemsSortedByPrice();
                    break;
                case "6":
                    Console.WriteLine("Price range management ");
                    MenuItemPresentation.ShowMenuItemsByPriceRange();
                    break;
                case "7":
                    Console.WriteLine("Search menu item by name ");
                    MenuItemPresentation.SearchMenuItemByName();
                    break;
                case "0. Back":
                    return;
                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }

            Console.WriteLine("Press Enter to return...");
            Console.ReadLine();
        }

        private static void ShowOrderManagement()
        {
            Console.Clear();
            Console.WriteLine("Order management ");
            Console.WriteLine("1. Add new order");
            Console.WriteLine("2. Delete order");
            Console.WriteLine("3. Show all orders ");
            Console.WriteLine("4. Show orders by date range ");
            Console.WriteLine("5. Show orders by price range ");
            Console.WriteLine("6.Show orders by date");
            Console.WriteLine("7.Show orders by number");
            Console.WriteLine("0. Back");
            Console.Write("Choice: ");
            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    Console.WriteLine("Add new order");
                    OrderPresentation.AddOrder();
                    break;
                case "2":
                    Console.WriteLine("Delete order");
                    OrderPresentation.DeleteOrder();
                    break;
                case "3":
                    Console.WriteLine("Show all orders ");
                    OrderPresentation.ShowAllOrders();
                    break;
                case "4":
                    Console.WriteLine("Price range management ");
                    OrderPresentation.ShowAllOrdersByPriceRange();
                    break;
                case "5":
                    Console.WriteLine("Date range management ");
                    OrderPresentation.ShowAllOrdersByDateRange();
                    break;
                case "6":
                    Console.WriteLine("Show orders by date ");
                    OrderPresentation.ShowAllOrdersByDate();
                    break;
                case "7":
                    Console.WriteLine("Show orders by number ");
                    OrderPresentation.ShowAllOrdersByNumber();
                    break;
                case "0. Back":
                    return;
                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }

            Console.WriteLine("Press Enter to return...");
            Console.ReadLine();
        }
    }
}
