using ASPDotNetWebAPIRestorent.DTOs;
using ASPDotNetWebAPIRestorent.Models;
using ASPDotNetWebAPIRestorent.Repositories.IRepository;
using ASPDotNetWebAPIRestorent.Services.IServices;
using System.Linq.Expressions;

namespace ASPDotNetWebAPIRestorent.Services.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly ILogger<OrderService> _logger;


        public OrderService(IOrderRepository repository, ILogger<OrderService> logger)
        {
            _repository = repository;
            _logger = logger;
        }
        public void PlaceOrder(OrderCreateDto dto)
        {
            //DTO->Entity
            var order = new Order
            {
                CustomerId = dto.CustomerId,
                OrderDate = dto.UtcNow,
                OrderItems = dto.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity

                }).ToList()
            };
            _logger.LogInformation("Creating order for CustomerId {CustomerId}", dto.CustomerId);
            _repository.CreateOrder(order);
        }

        //public void PlaceOrder(OrderCreateDto dto)
        //{
        //    _repository.BeginTransaction();
        //    try
        //    {
        //        //DTO->Entity
        //        var order = new Order
        //        {
        //            CustomerId = dto.CustomerId,
        //            OrderDate = dto.UtcNow,
        //        };
        //        foreach (var item in dto.Items)
        //        {
        //            order.OrderItems.Add(new OrderItem
        //            {
        //                ProductId = item.ProductId,
        //                Quantity = item.Quantity,

        //            });
        //        }

        //        _logger.LogInformation("Creating order for CustomerId {CustomerId}", dto.CustomerId);
        //        _repository.CreateOrder(order);
        //        _repository.CommitTransaction();
        //    }
        //    catch
        //    {
        //        _repository.RollbackTransaction();
        //        throw;
        //    }
        //}
        public OrderReadDto GetOrder(int id)
        {
            var order = _repository.GetOrderById(id);

            if (order == null)
                throw new KeyNotFoundException("Order not found with this order key");

            //Entity-> DTO
            return new OrderReadDto
            {
                OrderId = order.Id,
                CustomerName = order.Customer.Name,
                Items = order.OrderItems.Select(oi => new OrderItemReadDto
                {
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity
                }).ToList()

            };
        }
        public List<OrderReadDto> GetAllOrders()
        {
            var orders = _repository.GetAllOrders();
            return orders.Select(order => new OrderReadDto
            {
                OrderId = order.Id,
                CustomerName = order.Customer.Name,
                Items = order.OrderItems.Select(oi => new OrderItemReadDto
                {
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity
                }).ToList()
            }).ToList();
        }
        public void UpdateOrder(int id, OrderUpdateDto dto)
        {
            var order = _repository.GetOrderForUpdate(id);

            if (order == null)
                throw new Exception("Order not found for update");



            //remove old items
            order.OrderItems.Clear();
            _logger.LogInformation("Updating Order {OrderId}", id);
            //add updated items
            foreach (var item in dto.Items)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                });
            }
            _repository.SaveChanges();
        }
        public void DeleteOrder(int id)
        {
            var order = _repository.GetOrderById(id);

            if (order == null)
                throw new Exception("Order not found to delete");

            _logger.LogWarning("Deleting order with OrderId {OrderId}", id);
            _repository.DeleteOrder(order);
            _repository.SaveChanges();
        }
    }
}