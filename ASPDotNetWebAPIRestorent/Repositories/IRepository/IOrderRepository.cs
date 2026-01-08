using ASPDotNetWebAPIRestorent.Models;
using Microsoft.EntityFrameworkCore;
namespace ASPDotNetWebAPIRestorent.Repositories.IRepository
{
    public interface IOrderRepository
    {
        //void BeginTransaction();
        //void CommitTransaction();
        //void RollbackTransaction();

        void CreateOrder(Order order);
        Order GetOrderById(int id);
        List<Order> GetAllOrders();
        Order GetOrderForUpdate(int id);
        void SaveChanges();

        void DeleteOrder(Order order);

    }
}