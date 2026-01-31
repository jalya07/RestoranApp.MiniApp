# 🍽️ Restaurant Management Console Application

## Description
This is a console-based Restaurant Management Application developed in C# using .NET and Entity Framework Core.

The application allows users to manage menu items and orders through an interactive console menu.
It follows a clean architecture approach using Dependency Injection, Repository Pattern, and Service Layer.

---

## Features

### Menu Management
- Show all menu items
- Add a new menu item
- Delete a menu item
- Show menu items by category
- Show menu items by price range
- Search menu items by name

### Order Management
- Add a new order
- Delete an order
- Show all orders
- Show orders by date
- Show orders by date range
- Show orders by price range
- Show orders by order number

---

## Technologies Used
- C#
- .NET
- Entity Framework Core
- Dependency Injection
- Console Application

---

## How to Run
1. Clone the repository:
   git clone <repository-url>

2. Open the project in Visual Studio or Rider

3. Restore dependencies

4. Run the application

5. Use the console menu to manage menu items and orders

---

## Project Structure
- Presentation Layer – Console UI
- Service Layer – Business logic
- Repository Layer – Data access
- DbContext – Database configuration

---

## Main Menu
1 - Manage menu items  
2 - Manage orders  
0 - Exit  

---

## Notes
- Dependency Injection is configured using ServiceCollection
- Repository pattern is used for data access
- The project is created for learning and practice purposes
