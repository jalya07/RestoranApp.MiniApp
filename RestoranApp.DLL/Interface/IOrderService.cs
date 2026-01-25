using RestoranApp.BLL.Dtos.OrderDto;

namespace RestoranApp.BLL.Interface;

public interface IOrderService
{
    List<OrderReturnDto> GetAllOrders();
    Task<List<OrderReturnDto>> GetAllOrdersAsync();
    void AddOrder(OrderCreateDto orderCreateDto);
    Task AddOrderAsync(OrderCreateDto orderCreateDto);
    List<OrderReturnDto> GetOrdersByDate(DateTime date);
    Task<List<OrderReturnDto>> GetOrdersByDateAsync(DateTime date);
    List<OrderReturnDto> GetOrdersByDatesInterval(DateTime startDate, DateTime endDate);
    Task<List<OrderReturnDto>> GetOrdersByDatesIntervalAsync(DateTime startDate, DateTime endDate);
    List<OrderReturnDto> GetOrdersByPriceInterval(int minPrice, int maxPrice);
    Task<List<OrderReturnDto>> GetOrdersByPriceIntervalAsync(int minPrice, int maxPrice);
    List<OrderReturnDto> GetOrderByNo(int no);
    Task<List<OrderReturnDto>> GetOrderByNoAsync(int no);
    void RemoveOrder(int id);
    Task RemoveOrderAsync(int id);




}