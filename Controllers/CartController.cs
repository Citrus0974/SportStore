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

        public CartController(IProductRepository repository)
        {
            _repository = repository;
        }

        public RedirectToActionResult AddToCart(int ProductID, string returnUrl)
        {
            Product product = _repository.Products.FirstOrDefault(p => p.ProductID == ProductID);
            if (product != null) {
                ShoppingCart cart = GetShoppingCart();
                cart.AddItem(product, 1);
                SaveCart(cart);
            }
            return RedirectToAction("Index", new { returnUrl });
        }

        public RedirectToActionResult RemoveFromCart(int prodictID, string returnUrl)
        {
            Product product = _repository.Products.FirstOrDefault(p => p.ProductID == prodictID);
            if (product != null)
            {
                ShoppingCart cart = GetShoppingCart();
                cart.RemoveLine(product);
                SaveCart(cart);
            }
            return RedirectToAction("Index", new { returnUrl });
        }

        private ShoppingCart GetShoppingCart()
        {
            ShoppingCart cart = HttpContext.Session.GetJson<ShoppingCart>("ShoppingCart") ?? new ShoppingCart();
            return cart;
        }

        private void SaveCart(ShoppingCart cart)
        {
            HttpContext.Session.SetJson("ShoppingCart", cart);
        }

        public IActionResult Index(string returnUrl)
        {
            return View(new CartIndexViewModel { Cart = GetShoppingCart(), ReturnUrl = returnUrl });
        }
    }
}
