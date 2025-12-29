using ProjectTest.Dto;
using ProjectTest.Model;

namespace ProjectTest.Service
{
    public interface IProductService
    {
        IEnumerable<ProductDto> GetProducts();
        ProductDto GetProduct (Guid Id);
        ProductDto AddProduct(AddProduct addproduct);
        ProductDto UpdateProduct(Guid id, UpdateProduct updateProduct);
        void DeleteProduct(Guid id);

    }
}
