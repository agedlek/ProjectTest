using Microsoft.AspNetCore.Mvc;
using ProjectTest.Data;
using ProjectTest.Dto;
using ProjectTest.Model;
using ProjectTest.Service;

namespace ProjectTest.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase
    {
        
        private readonly ILogger<ProductController> _logger;
        private readonly IProductService _productService;


        public ProductController(ILogger<ProductController> logger, IProductService productService)
        {
            _logger = logger;
            _productService = productService;
        }

        [HttpGet(Name = "GetProducts")]
        public IEnumerable<ProductDto> GetProducts()
        {
            return _productService.GetProducts();
        }

        [HttpGet("{id}")]
        public ProductDto? GetProduct(Guid id)
        {
            return _productService.GetProduct(id);
        }

        [HttpPost(Name = "CreateProduct")]
        public ProductDto AddProduct(AddProduct addproduct)
        {
            return _productService.AddProduct(addproduct);
        }
        
           

        [HttpDelete("id")]
        public IActionResult DeleteProduct(Guid id)
        {
            _productService.DeleteProduct(id);
            return Ok();


        }

        [HttpPut("id")]

        public ProductDto? UpdateProduct(Guid id, UpdateProduct updateProduct)
        {
           return _productService.UpdateProduct(id, updateProduct);
        }

    }
}
