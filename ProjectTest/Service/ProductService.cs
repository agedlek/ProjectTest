using FluentValidation;
using ProjectTest.Dto;
using ProjectTest.Model;
using ProjectTest.Repository;

namespace ProjectTest.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IValidator<AddProduct> _addProductValidator;
        private readonly IValidator<UpdateProduct> _updateProductValidator;
        public ProductService(IProductRepository productRepository, IValidator<AddProduct> addProductValidator,
        IValidator<UpdateProduct> updateProductValidator)
        {
            _productRepository = productRepository;
            _addProductValidator = addProductValidator;
            _updateProductValidator = updateProductValidator;
        }
        public Product AddProduct(AddProduct addproduct)
        {
            _addProductValidator.ValidateAndThrow(addproduct);
            var product = new Product
            {
                Id = Guid.NewGuid(),
                ProductName = addproduct.ProductName,
                UnitPrice = addproduct.UnitPrice,
                QuantityInStock = addproduct.QuantityInStock
            };

            _productRepository.Add(product);
        
            return product;
        }

        public void DeleteProduct(Guid id)
        {
            var product = GetProduct(id);

            _productRepository.Delete(product);
        }

        public Product GetProduct(Guid id)
        {
            var product = _productRepository.GetById(id);

            if (product == null)
            {
                throw new Exception("Product not found");
            }
            return product;
        }


        public IEnumerable<Product> GetProducts()
        {
            return _productRepository.GetAll();
        }

        public Product UpdateProduct(Guid id, UpdateProduct updateProduct)
        {
            _updateProductValidator.ValidateAndThrow(updateProduct);
            var product = GetProduct(id);

            product.ProductName = updateProduct.ProductName;
            product.UnitPrice = updateProduct.UnitPrice;
            product.QuantityInStock = updateProduct.QuantityInStock;

            _productRepository.Update(product);

            return product;

        }
    }
}
