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
        public ProductDto AddProduct(AddProduct addproduct)
        {
            _addProductValidator.ValidateAndThrow(addproduct);
            var product = _mapper.Map<Product>(addproduct);
            product.Id = new Guid();

            _productRepository.Add(product);
        
            return _mapper.Map<ProductDto>(product);

        }

        public void DeleteProduct(Guid id)
        {
            var product = _productRepository.GetById(id);

            if (product == null)
            {
                throw new Exception("Product not found");
            }

            _productRepository.Delete(product);
        }

        public ProductDto GetProduct(Guid id)
        {
            var product = _productRepository.GetById(id);

            if (product == null)
            {
                throw new Exception("Product not found");
            }
          return _mapper.Map<ProductDto>(product);
        }


        public IEnumerable<ProductDto> GetProducts()
        {
           var products =  _productRepository.GetAll();
           return _mapper.Map<List<ProductDto>>(products);
        }

        public ProductDto UpdateProduct(Guid id, UpdateProduct updateProduct)
        {
            _updateProductValidator.ValidateAndThrow(updateProduct);
            var product = _productRepository.GetById(id);

            if (product == null)
            {
                throw new Exception("Product not found");
            }

            _mapper.Map(updateProduct, product);

            _productRepository.Update(product);

            return _mapper.Map<ProductDto>(product);

        }
    }
}
