using AutoMapper;
using FluentValidation;
using ProjectTest.Dto;
using ProjectTest.Model;
using ProjectTest.Repository;

namespace ProjectTest.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<AddProduct> _addProductValidator;
        private readonly IValidator<UpdateProduct> _updateProductValidator;
        public ProductService(IProductRepository productRepository, IMapper mapper,IValidator<AddProduct> addProductValidator,
        IValidator<UpdateProduct> updateProductValidator)
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _addProductValidator = addProductValidator;
            _updateProductValidator = updateProductValidator;
        }
        public Product AddProduct(AddProduct addproduct)
        {
            _addProductValidator.ValidateAndThrow(addproduct);
            var product = _mapper.Map<Product>(addproduct);
            product.Id = new Guid();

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

            _mapper.Map(updateProduct, product);

            _productRepository.Update(product);

            return product;

        }
    }
}
