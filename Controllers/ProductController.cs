using Microsoft.AspNetCore.Mvc;
using SportStore.Models;
using SportStore.Models.ViewModels;

namespace SportStore.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _repository;
        private int PageSize = 4;
        public ProductController(IProductRepository repo)
        {
            _repository = repo;
        }
        public ViewResult List(int page = 1)
        {
            //return View(_repository.Products.OrderBy(p => p.ProductID).Skip((page-1)*PageSize).Take(PageSize));
            return View(new ProductsListViewModel
            {
                Products = _repository.Products.OrderBy(p => p.ProductID).Skip((page - 1) * PageSize).Take(PageSize),
                PagingInfo = new PagingInfo { CurrPage = page, ItemsPerPage = PageSize, TotalItems = _repository.Products.Count() }
            });
        }
    }
}
