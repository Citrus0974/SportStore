using Azure.Core.Pipeline;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using SportStore.Models;
using System.Net.Security;

namespace SportStore.Components
{
    public class NavigationMenuViewComponent : ViewComponent
    {
        private IProductRepository _repository;
        public NavigationMenuViewComponent(IProductRepository repository)
        {
            _repository = repository;
        }   

        //private object obj = new object();
        public IViewComponentResult Invoke()
        {
            //RouteData?.Values.TryGetValue("category", out obj);
            //ViewBag.SelectedCategory = obj;
            return View(_repository.Products.Select(x => x.Category).Distinct().OrderBy(x => x));
        }
    }
}
