using Microsoft.AspNetCore.Mvc.Formatters.Xml;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace SportStore.Models
{
    public class Order
    {
        [BindNever]
        public int OrderID { get; set; }

        [BindNever]
        public ICollection<ShoppingCart.CartLine>? Lines { get; set; }

        [BindNever]
        public bool shipped { get; set; }

        [Required(ErrorMessage = "Please ener a name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter adress string")]
        public string AdressLine1 { get; set; }
        public string? AdressLine2 { get; set; }
        public string? AdressLine3 { get; set; }

        [Required(ErrorMessage = "Please enter a city name")]
        public string City { get; set; }

        [Required(ErrorMessage = "Please enter a country")]
        public string Country { get; set; }
        public bool GiftWrap { get; set; }


    }
}
