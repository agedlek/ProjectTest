using AutoMapper;
using ProjectTest.Dto;

namespace ProjectTest.Model
{
    public class ProductProfile:Profile
    {
        public ProductProfile()
        {
            CreateMap<AddProduct, Product>();
            CreateMap<UpdateProduct, Product>();
            CreateMap<Product, ProductDto>();
        }
    }
}
