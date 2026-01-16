using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportStore.Models;

namespace SportStore.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private IProductRepository _repository;

        public AdminController(IProductRepository repo)
        {
            _repository = repo;
        }

        public ViewResult Index()
        {
            return View(_repository.Products);
        }

        public ViewResult Edit (int productID)
        {
            return View(_repository.Products.FirstOrDefault(p => p.ProductID == productID));
        }

        [HttpPost]
        public IActionResult Edit (Product product)
        {
            if (ModelState.IsValid)
            {
                _repository.SaveProduct(product);
                TempData["message"]= $"{product.Name} has been saved";
                return RedirectToAction("Index");
            } else
            {
                return View(product);
            }
        }

        public ViewResult Create()
        {
            return View("Edit", new Product());
        }

        [HttpPost]
        public IActionResult Delete(int productID)
        {
            Product deleted = _repository.DeleteProduct(productID);
            if(deleted != null)
            {
                TempData["message"] = $"{deleted.Name} was deleted";
            }
            return RedirectToAction("Index");
        }
    }
}
