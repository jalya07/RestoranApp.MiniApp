using Microsoft.EntityFrameworkCore;
using RestoranApp.BLL.Dtos.OrderDto;
using RestoranApp.BLL.Interface;
using RestoranApp.BLL.Profiles;
using RestoranApp.DAL.Data;
using RestoranApp.DAL.Models;

namespace RestoranApp.BLL.Service;

public class OrderService: IOrderService
{
    private readonly RestoranAppDbContext restoranAppDbContext;
    public OrderService(RestoranAppDbContext restoranAppDbContext)
    {
        this.restoranAppDbContext = restoranAppDbContext;
    }
    public List<OrderReturnDto> GetAllOrders() =>
        restoranAppDbContext.orders
            .Select(o => OrderMapper.ToOrderReturnDto(o))
            .ToList();
    public async Task<List<OrderReturnDto>> GetAllOrdersAsync()=>
       await restoranAppDbContext.orders
            .Select(o => OrderMapper.ToOrderReturnDto(o))
            .ToListAsync();

    public void AddOrder(OrderCreateDto orderCreateDto)
    {
        if(orderCreateDto.TotalAmount <= 0)
            throw new Exception("Total amount must be greater than zero.");
        var order = OrderMapper.ToOrder(orderCreateDto);
        restoranAppDbContext.orders.Add(order);
        restoranAppDbContext.SaveChanges();
    }
    public async Task AddOrderAsync(OrderCreateDto orderCreateDto)
    {
        if(orderCreateDto.TotalAmount <= 0)
            throw new Exception("Total amount must be greater than zero.");
        var order = OrderMapper.ToOrder(orderCreateDto);
        restoranAppDbContext.orders.Add(order);
        await restoranAppDbContext.SaveChangesAsync();
    }

    public List<OrderReturnDto> GetOrdersByDate(DateTime date)
    {
        if(date == DateTime.MinValue)
            throw new Exception("Date is not valid.");
        var orders = restoranAppDbContext.orders
            .Where(o => o.Date.Date == date.Date)
            .Select(o => OrderMapper.ToOrderReturnDto(o))
            .ToList();
        return orders;
    }

    public async Task<List<OrderReturnDto>> GetOrdersByDateAsync(DateTime date)
    {
        if(date== DateTime.MinValue)
            throw new Exception("Date is not valid.");
        return await restoranAppDbContext.orders
            .Where(o=>o.Date.Date==date.Date)
            .Select(o=>OrderMapper.ToOrderReturnDto(o))
            .ToListAsync();
    }
    public List<OrderReturnDto> GetOrdersByDatesInterval(DateTime startDate, DateTime endDate)
    {
        if(startDate == DateTime.MinValue || endDate == DateTime.MinValue)
            throw new Exception("Dates are not valid.");
        if(startDate > endDate)
            throw new Exception("Start date cannot be greater than end date.");
        return restoranAppDbContext.orders
            .Where(o => o.Date.Date >= startDate.Date && o.Date.Date <= endDate.Date)
            .Select(o => OrderMapper.ToOrderReturnDto(o))
            .ToList();
    }

    public async Task<List<OrderReturnDto>> GetOrdersByDatesIntervalAsync(DateTime startDate, DateTime endDate)
    {
        if(startDate==DateTime.MinValue || endDate==DateTime.MinValue)
            throw new Exception("Dates are not valid.");
        if(startDate>=endDate)
            throw new Exception("Start date cannot be greater than end date.");
        return await restoranAppDbContext.orders
            .Where(o=>o.Date.Date>=startDate.Date && o.Date.Date<=endDate.Date)
            .Select(o=>OrderMapper.ToOrderReturnDto(o))
            .ToListAsync();
    }

    public List<OrderReturnDto> GetOrdersByPriceInterval(int minPrice, int maxPrice)
    {
        if(minPrice==0 || maxPrice==0)
            throw new Exception("Prices must be greater than zero.");
        if(minPrice>maxPrice)
            throw new Exception("Minimum price cannot be greater than maximum price.");
        return restoranAppDbContext.orders
            .Where(o => o.TotalAmount >= minPrice && o.TotalAmount <= maxPrice)
            .Select(o => OrderMapper.ToOrderReturnDto(o))
            .ToList();
    }

    public async Task<List<OrderReturnDto>> GetOrdersByPriceIntervalAsync(int minPrice, int maxPrice)
    {
        if(minPrice==0 || maxPrice==0)
            throw new Exception("Prices must be greater than zero.");
        if(minPrice>=maxPrice)
            throw new Exception("Minimum price cannot be greater than maximum price.");
        return await restoranAppDbContext.orders
            .Where(o=>o.TotalAmount>=minPrice && o.TotalAmount<=maxPrice)
            .Select(o=>OrderMapper.ToOrderReturnDto(o))
            .ToListAsync();
    }

    public List<OrderReturnDto> GetOrderByNo(int no)
    {
        if(no==0)
            throw new Exception("Order number must be greater than zero.");
        return restoranAppDbContext.orders
            .Where(o=>o.Id.Equals(no))
            .Select(o=>OrderMapper.ToOrderReturnDto(o))
            .ToList();
    }

    public async Task<List<OrderReturnDto>> GetOrderByNoAsync(int no)
    {
        if(no==0)
            throw new Exception("Order number must be greater than zero.");
        return await restoranAppDbContext.orders
            .Where(o=>o.Id.Equals(no))
            .Select(o=>OrderMapper.ToOrderReturnDto(o))
            .ToListAsync();
    }
    public void RemoveOrder ( int id ) 
    {
        if(id==0)
            throw new Exception("Order number cannot be zero.");
        var order = restoranAppDbContext.orders.Find(id);
        if (order == null)
            throw new Exception("Order not found.");
        restoranAppDbContext.orders.Remove(order);
        restoranAppDbContext.SaveChanges();
    }
    public async Task RemoveOrderAsync ( int id ) 
    {
        if(id==0)
            throw new Exception("Order number cannot be zero.");
        var order = await restoranAppDbContext.orders.FindAsync(id);
        if (order == null)
            throw new Exception("Order not found.");
        restoranAppDbContext.orders.Remove(order);
        await restoranAppDbContext.SaveChangesAsync();
    }
    
}