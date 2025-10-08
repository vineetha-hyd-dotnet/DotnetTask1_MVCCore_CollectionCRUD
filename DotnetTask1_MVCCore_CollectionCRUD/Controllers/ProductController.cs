using DotnetTask1_MVCCore_CollectionCRUD.Models;
using DotnetTask1_MVCCore_CollectionCRUD.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DotnetTask1_MVCCore_CollectionCRUD.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _repository;
        public ProductController(IProductRepository repository)
        {
            _repository = repository;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult DisplayAllProducts()
        {
            var products = _repository.GetAll();
            return View(products);
        }
        [HttpGet]
        public IActionResult DisplayProductById()
        {
            return View();
        }
        [HttpPost]
        public IActionResult DisplayProductById(int id)
        {
            var product = _repository.GetById(id);
            return View(product);
        }
        [HttpGet]
        public IActionResult AddNewProduct() 
        { 
            return View();
        }
        [HttpPost]
        public IActionResult AddNewProduct(Product product)
        {
            _repository.Add(product);
            return View(product);
        }
        [HttpGet]
        public IActionResult UpdateProductPrice()
        {
            return View();
        }
        [HttpPost]
        public IActionResult UpdateProductPrice(int id, double price)
        {
            _repository.Update(id, price);
            var product = _repository.GetById(id);
            return View(product);
        }
        [HttpGet]
        public IActionResult DeleteProduct()
        {
            return View();
        }
        [HttpPost]
        public IActionResult DeleteProduct(int id)
        {
            _repository.Delete(id);
            TempData["SuccessMessage"] = "Product deleted successfully!";
            return View();
        }

    }
}
