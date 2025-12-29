using FluentValidation;
using Mapster;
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


        public OrderDto AddOrder(AddOrder addOrder)
        {

            _addOrderValidator.ValidateAndThrow(addOrder);

            var newOrder = new Order
            {
                Id = Guid.NewGuid(),
                OrderName = addOrder.OrderName,
                OrderSurname = addOrder.OrderSurname,
                OrderAdress = addOrder.OrderAdress, 
                OrderLines = addOrder.OrderLines.Select(line => new OrderLine
                {
                    Id = Guid.NewGuid(),
                    ProductId = line.ProductId,
                    Quantity = line.Quantity
                    
                }).ToList()
            };

            _orderRepository.Add(newOrder);
            return newOrder.Adapt<OrderDto>();
         }

        public void DeleteOrder(Guid id)
        {
            var order = _orderRepository.GetById(id);

            if (order == null)
            {
                throw new Exception("Order not found");
            }

            _orderRepository.Delete( order );
        }

        public IEnumerable<OrderDto> GetAllOrders()
        {
            var orders = _orderRepository.GetAll();
            return orders.Adapt<List<OrderDto>>();
        }

        public OrderDto GetOrder(Guid id)
        {
            var order = _orderRepository.GetById(id);

            if (order == null)
            {
                throw new Exception("Order not found");
            }
            return order.Adapt<OrderDto>();
        }

        public OrderDto UpdateOrder(Guid id, UpdateOrder updateOrder)
        {
            _updateOrderValidator.ValidateAndThrow(updateOrder);

            var order = _orderRepository.GetById(id);

            if (order == null)
            {
                throw new Exception("Order not found");
            }
            updateOrder.Adapt(order);

            _orderRepository.Update(order);
            return order.Adapt<OrderDto>();
        }
    }
}
