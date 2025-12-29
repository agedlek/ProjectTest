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
        public IEnumerable<OrderDto> GetAllOrders()
        {
            return _orderService.GetAllOrders();

        }

        [HttpGet("{id}")]
        public OrderDto GetOrder(Guid id)
        {
            return _orderService.GetOrder(id);
        }

        [HttpPut("{id}")]

        public OrderDto UpdateOrder(Guid id, UpdateOrder updateOrder)
        {
            return _orderService.UpdateOrder(id,updateOrder);
        }

        [HttpPost(Name = "CreateOrder")]
        public OrderDto CreateOrder(AddOrder addOrder)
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
