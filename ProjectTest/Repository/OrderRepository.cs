using Microsoft.EntityFrameworkCore;
using ProjectTest.Data;
using ProjectTest.Model;

namespace ProjectTest.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ProjectTestDbContext _projectTestDb;

        public OrderRepository(ProjectTestDbContext projectDb)
        {
            _projectTestDb = projectDb;
            
        }
        public void Add(Order order)
        {
            _projectTestDb.Order.Add(order);
            _projectTestDb.SaveChanges();
        }

        public void Delete(Order order)
        {
            _projectTestDb.Order.Remove(order);
            _projectTestDb.SaveChanges();
        }

        public IEnumerable<Order> GetAll()
        {
           return  _projectTestDb
                .Order
                .Include(o => o.OrderLines)
                .ToList();

        }

        public Order? GetById(Guid id)
        {
            return _projectTestDb
               .Order
               .Include(o => o.OrderLines)
               .FirstOrDefault(o=>o.Id == id);
        }

        public void Update(Order order)
        {
            _projectTestDb.Order.Update(order);
            _projectTestDb.SaveChanges();
        }
    }
}
