using Microsoft.AspNetCore.Mvc;
using SportStore.Models;

namespace SportStore.Controllers
{
    public class ProductController : Controller
    {
        private IProductRepository _repository;
        public ProductController(IProductRepository repo)
        {
            _repository = repo;
        }
        public ViewResult List()
        {
            return View(_repository.Products);
        }
    }
}
