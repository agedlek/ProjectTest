using ProjectTest.Model;

namespace ProjectTest.Repository
{
    public interface IOrderRepository
    {
        IEnumerable<Order> GetAll();
        Order? GetById(Guid id);
        void Add(Order order);
        void Update(Order order);
        void Delete(Order order);

    }
}
