using RestoranApp.BLL.Dtos.OrderDto;
using RestoranApp.DAL.Models;

namespace RestoranApp.BLL.Profiles;

public class OrderMapper
{
    public static OrderReturnDto ToOrderReturnDto(Order order) =>
        new OrderReturnDto
        {
            Id = order.Id,
            TotalAmount = order.TotalAmount,
            Date = order.Date
        };
    
    public static Order ToOrder(OrderCreateDto orderCreateDto) =>
        new Order
        {
            TotalAmount = orderCreateDto.TotalAmount,
            Date = orderCreateDto.Date
        };
 
}