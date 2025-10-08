using DotnetTask1_MVCCore_CollectionCRUD.Models;
namespace DotnetTask1_MVCCore_CollectionCRUD.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private static readonly List<Product> _products;
        static ProductRepository()
        {
            _products = new List<Product>()
            {
                new Product { Id = 1, Name = "Diet Coke", Price = 40 },
                new Product { Id = 2, Name = "Chocolate", Price = 120 },
                new Product { Id = 3, Name = "Kinder Joy", Price = 50 }
            };
        }
        public IEnumerable<Product> GetAll()
        {
            return _products;
        }
        public Product GetById(int id)
        {
            return _products.FirstOrDefault(x => x.Id == id);
        }
        public void Add(Product product)
        {
            _products.Add(product);
        }
        public void Update(int id, double price)
        {
            var product = _products.FirstOrDefault(x => x.Id == id);
            if (product != null) 
            { 
                product.Price = price;
            }
        }
        public void Delete(int id)
        {
            var product = _products.FirstOrDefault(x => x.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
        }

    }
}
