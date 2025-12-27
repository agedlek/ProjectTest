using ProjectTest.Dto;
using ProjectTest.Model;

namespace ProjectTest.Service
{
    public interface IProductService
    {
        IEnumerable<Product> GetProducts();
        Product GetProduct (Guid Id);
        Product AddProduct(AddProduct addproduct);
        Product UpdateProduct(Guid id, UpdateProduct updateProduct);
        void DeleteProduct(Guid id);

    }
}
