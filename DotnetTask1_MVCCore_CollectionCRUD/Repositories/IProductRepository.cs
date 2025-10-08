using DotnetTask1_MVCCore_CollectionCRUD.Models;

namespace DotnetTask1_MVCCore_CollectionCRUD.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product GetById(int id);
        void Add(Product product);
        void Update(int id, double price);
        void Delete(int id);
    }
}
