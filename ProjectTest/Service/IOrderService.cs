using ProjectTest.Dto;
using ProjectTest.Model;

namespace ProjectTest.Service
{
    public interface IOrderService
    {
        IEnumerable<Order> GetAllOrders();
        Order GetOrder(Guid id);
        Order UpdateOrder(Guid id, UpdateOrder updateOrder);
        Order AddOrder(AddOrder addOrder);
        void DeleteOrder(Guid id);
    }
}
