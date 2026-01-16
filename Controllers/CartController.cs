using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SportStore.AdditionalInfrastructure;
using SportStore.Models;
using SportStore.Models.ViewModels;
using System.Data.Common;

namespace SportStore.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductRepository _repository;
        private ShoppingCart _cart;

        public CartController(IProductRepository repository, ShoppingCart cartService)
        {
            _repository = repository;
            _cart = cartService;
        }

        public RedirectToActionResult AddToCart(int ProductID, string returnUrl)
        {
            Product product = _repository.Products.FirstOrDefault(p => p.ProductID == ProductID);
            if (product != null) {
                _cart.AddItem(product, 1);
            }
            return RedirectToAction("Index", new { returnUrl });
        }

        public RedirectToActionResult RemoveFromCart(int productID, string returnUrl)
        {
            Product product = _repository.Products.FirstOrDefault(p => p.ProductID == productID);
            if (product != null)
            {
                _cart.RemoveLine(product);
            }
            return RedirectToAction("Index", new { returnUrl });
        }

        public IActionResult Index(string returnUrl)
        {
            return View(new CartIndexViewModel { Cart = _cart, ReturnUrl = returnUrl });
        }
    }
}
