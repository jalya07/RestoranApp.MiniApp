using RestoranApp.BLL.Dtos.OrderDto;

namespace RestoranApp.BLL.Interface;

public interface IOrderService
{
    Task<List<OrderReturnDto>> GetAllOrdersAsync();
    Task AddOrderAsync(OrderCreateDto orderCreateDto);
    Task<List<OrderReturnDto>> GetOrdersByDateAsync(DateTime date);
    Task<List<OrderReturnDto>> GetOrdersByDatesIntervalAsync(DateTime startDate, DateTime endDate);
    Task<List<OrderReturnDto>> GetOrdersByPriceIntervalAsync(decimal minPrice, decimal maxPrice);
    Task GetOrderByNoAsync(int no);
    Task RemoveOrderAsync(int id);




}