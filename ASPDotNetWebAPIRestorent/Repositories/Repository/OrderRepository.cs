using ASPDotNetWebAPIRestorent.Data;
using ASPDotNetWebAPIRestorent.Models;
using ASPDotNetWebAPIRestorent.Repositories.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;


namespace ASPDotNetWebAPIRestorent.Repositories.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;
        private IDbContextTransaction? _transaction;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }
        //public void BeginTransaction()
        //{
        //    _transaction=_context.Database.BeginTransaction();
        //}
        //public void CommitTransaction()
        //{
        //    _context.SaveChanges();
        //    _transaction?.Commit();
        //}
        //public void RollbackTransaction()
        //{
        //    _transaction?.Rollback();
        //}
        public void CreateOrder(Order order)
        {
            _context.Orders.Add(order);
            _context.SaveChanges();
        }

        public Order GetOrderById(int id)
        {
            return _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o => o.Id == id);
        }
        public List<Order> GetAllOrders()
        {
            return _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ToList();
        }
        public Order GetOrderForUpdate(int id)
        {
            return _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.Id == id);
        }
        public void SaveChanges()
        {
            _context.SaveChanges();
        }
        public void DeleteOrder(Order order)
        {
            _context.Orders.Remove(order);
        }

    }


}