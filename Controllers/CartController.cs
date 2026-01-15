using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SportStore.Models;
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

        public RedirectToActionResult AddToCart(int productID, string returnUrl)
        {
            Product product = _repository.Products.FirstOrDefault(p => p.ProductID == productID);
            if (product == null) {
                ShoppingCart cart = GetShoppingCart();
                cart.AddItem(product, 1);
                SaveCart(cart);
            }
        }


        private ShoppingCart GetShoppingCart()
        {
            ShoppingCart cart = new ShoppingCart();
            return cart;
        }

        private void SaveCart(ShoppingCart cart)
        {
            //HttpContext.Session.Set
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
