using ASPDotNetWebAPIRestorent.DTOs;

namespace ASPDotNetWebAPIRestorent.Services.IServices
{
    public interface IOrderService
    {
        void PlaceOrder(OrderCreateDto dto);
        OrderReadDto GetOrder(int id);
        List<OrderReadDto> GetAllOrders();
        void UpdateOrder(int id, OrderUpdateDto dto);
        void DeleteOrder(int id);
    }
}