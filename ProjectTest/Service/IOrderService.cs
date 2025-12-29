using ProjectTest.Dto;
using ProjectTest.Model;

namespace ProjectTest.Service
{
    public interface IOrderService
    {
        IEnumerable<OrderDto> GetAllOrders();
        OrderDto GetOrder(Guid id);
        OrderDto UpdateOrder(Guid id, UpdateOrder updateOrder);
        OrderDto AddOrder(AddOrder addOrder);
        void DeleteOrder(Guid id);
    }
}
