using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RestoranApp.BLL.Dtos.OrderDto;
using RestoranApp.BLL.Exceptions;
using RestoranApp.BLL.Interface;
using RestoranApp.BLL.Profiles;
using RestoranApp.DAL.Data;
using RestoranApp.DAL.Interface;
using RestoranApp.DAL.Models;
using ValidationException = System.ComponentModel.DataAnnotations.ValidationException;

namespace RestoranApp.BLL.Service;

public class OrderService: IOrderService
{
    
    private readonly IRepository<Order> _repo;

    public OrderService(IRepository<Order> orderRepo) 
    {
        _repo = orderRepo;
    }
    
    public async Task<List<OrderReturnDto>> GetAllOrdersAsync()=>
       await _repo.GetAll()
            .Select(o => OrderMapper.ToOrderReturnDto(o))
            .ToListAsync();

    
    public async Task AddOrderAsync(OrderCreateDto orderCreateDto)
    {
        if(orderCreateDto.TotalAmount <= 0)
            throw new Exceptions.ValidationException("Total amount must be greater than zero.");
        var order = OrderMapper.ToOrder(orderCreateDto);
        _repo.AddAsync(order);
        await _repo.SaveChangesAsync();
    }
    
    public async Task<List<OrderReturnDto>> GetOrdersByDateAsync(DateTime date)
    {
        if (date == DateTime.MinValue)
            throw new ValidationException("Date is not valid.");

        return await _repo.GetAll(false,
                o => o.Date >= date.Date && o.Date < date.Date.AddDays(1))
            .Select(o => OrderMapper.ToOrderReturnDto(o))
            .ToListAsync();
    }
    
    public async Task<List<OrderReturnDto>> GetOrdersByDatesIntervalAsync(DateTime startDate, DateTime endDate)
    {
        if (startDate == DateTime.MinValue || endDate == DateTime.MinValue)
            throw new Exceptions.ValidationException("Dates are not valid.");

        if (startDate > endDate)
            throw new Exceptions.ValidationException("Start date cannot be greater than end date.");

        return await _repo.GetAll(false,
                o => o.Date >= startDate.Date && o.Date < endDate.Date.AddDays(1))
            .Select(o => OrderMapper.ToOrderReturnDto(o))
            .ToListAsync();
    }
    
    public async Task<List<OrderReturnDto>> GetOrdersByPriceIntervalAsync(decimal minPrice, decimal maxPrice)
    {
        if(minPrice<=0 || maxPrice<=0)
            throw new Exceptions.ValidationException("Prices must be greater than zero.");
        if(minPrice>=maxPrice)
            throw new Exceptions.ValidationException("Minimum price cannot be greater than maximum price.");
        return await _repo.GetAll(false,
                o => o.TotalAmount >= minPrice && o.TotalAmount <= maxPrice)
            .Select(o => OrderMapper.ToOrderReturnDto(o))
            .ToListAsync();
    }
    
    public async Task GetOrderByNoAsync(int no)
    {
        if (no == 0)
            throw new Exceptions.ValidationException("Order number must be greater than zero.");
        var order = await _repo.GetByIdAsync(no, false, "OrderItems");
        if (order == null)
            throw new NotFoundException($"No order found with ID {no}");
        
    }
    
    public async Task RemoveOrderAsync ( int id ) 
    {
        if(id==0)
            throw new Exceptions.ValidationException("Order number cannot be zero.");
        var order = await _repo.GetByIdAsync(id);
        if (order == null)
            throw new NotFoundException("Order not found.");
        _repo.Delete(order);
        await _repo.SaveChangesAsync();
    }
    
}