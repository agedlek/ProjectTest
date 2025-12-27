using FluentValidation;
using ProjectTest.Dto;
using ProjectTest.Model;
using ProjectTest.Repository;
using System.Linq.Expressions;

namespace ProjectTest.Service
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IValidator<AddOrder> _addOrderValidator;
        private readonly IValidator<UpdateOrder> _updateOrderValidator;



        public OrderService( IOrderRepository orderRepository,IValidator<AddOrder> addOrderValidator, IValidator<UpdateOrder> updateOrderValidator)
        {
            _orderRepository = orderRepository;
            _addOrderValidator = addOrderValidator;
            _updateOrderValidator = updateOrderValidator;
        }


        public Order AddOrder(AddOrder addOrder)
        {
            _addOrderValidator.ValidateAndThrow(addOrder);
            var newOrder = new Order
            {
                Id = new Guid(),
                OrderName = addOrder.OrderName,
                OrderSurname = addOrder.OrderSurname,
                OrderAdress = addOrder.OrderAdress,
                OrderLines = new List<OrderLine>()
            };

            foreach (var line in addOrder.OrderLines)
            {
                newOrder.OrderLines.Add(
                    new OrderLine
                    {
                        Id = Guid.NewGuid(),
                        ProductId = line.ProductId,
                        Quantity = line.Quantity

                    }

                    );                
            }
            _orderRepository.Add( newOrder );
            return newOrder;
         }

        public void DeleteOrder(Guid id)
        {
            var order = GetOrder(id);

            _orderRepository.Delete( order );
        }

        public IEnumerable<Order> GetAllOrders()
        {
            return _orderRepository.GetAll().ToList();
        }

        public Order GetOrder(Guid id)
        {
            var order = _orderRepository.GetById(id);

            if (order == null)
            {
                throw new Exception("Order not found");
            }
            return order;
        }

        public Order UpdateOrder(Guid id, UpdateOrder updateOrder)
        {
            _updateOrderValidator.ValidateAndThrow(updateOrder);

            var order = GetOrder(id);
            order.OrderName = updateOrder.Name;
            order.OrderSurname = updateOrder.Surname;
            order.OrderAdress = updateOrder.Adress;

            _orderRepository.Update( order );
            return order;
        }
    }
}
