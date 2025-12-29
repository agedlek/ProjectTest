using Microsoft.EntityFrameworkCore;
using ProjectTest.Data;
using ProjectTest.Model;

namespace ProjectTest.Repository
{
    public class ProductRepository : IProductRepository
    {

        private readonly ProjectTestDbContext _projectTestDb;

        public ProductRepository(ProjectTestDbContext projectDb)
        {
            _projectTestDb = projectDb;
        }
        public void Add(Product product)
        {
            _projectTestDb.Product.Add(product);
            _projectTestDb.SaveChanges();
        }

        public void Delete(Product product)
        {
            _projectTestDb.Product.Remove(product);
            _projectTestDb.SaveChanges();
        }

        public IEnumerable<Product> GetAll()
        {
            return _projectTestDb.Product.ToList();
        }

        public Product? GetById(Guid id)
        {
            return _projectTestDb.Product.FirstOrDefault(p => p.Id == id); ;
        }

        public void Update(Product product)
        {
            _projectTestDb.Product.Update(product);
            _projectTestDb.SaveChanges();
        }
    }

}

