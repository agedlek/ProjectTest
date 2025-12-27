using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProjectTest.Data;
using ProjectTest.Dto;
using ProjectTest.Model;
using ProjectTest.Service;
using System.Data;

namespace ProjectTest.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController:ControllerBase
    {

        private readonly ILogger<OrderController> _orderLogger;
        private readonly IOrderService _orderService;
        

        public OrderController(ILogger<OrderController> orderLogger, IOrderService orderService)
        {
            _orderLogger = orderLogger;
            _orderService = orderService;
            
        }

        [HttpGet(Name = "GetOrders")]
        public IEnumerable<Order> GetAllOrders()
        {
            return _orderService.GetAllOrders();

        }

        [HttpGet("{id}")]
        public Order? GetOrder(Guid id)
        {
            return _orderService.GetOrder(id);
        }

        [HttpPut("{id}")]

        public Order UpdateOrder(Guid id, UpdateOrder updateOrder)
        {
            return _orderService.UpdateOrder(id,updateOrder);
        }

        [HttpPost(Name = "CreateOrder")]
        public Order CreateOrder(AddOrder addOrder)
        {
            return _orderService.AddOrder(addOrder);
        }

        [HttpDelete("id")]
        public IActionResult DeleteOrder(Guid id)
        {
            _orderService.DeleteOrder(id);
            return Ok();

        }
      }

}
