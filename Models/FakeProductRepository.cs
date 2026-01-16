
using Microsoft.AspNetCore.Components.Sections;

namespace SportStore.Models
{
    public class FakeProductRepository : IProductRepository
    {
        public IEnumerable<Product> Products => new List<Product>
        {
            new Product { Name = "Football", Price = 25 },
            new Product { Name = "Surf Board", Price = 179},
            new Product { Name = "Running shoes", Price = 95}
        };

        public Product DeleteProduct(int productID)
        {
            return new Product();
        }

        public void SaveProduct(Product product)
        {
            Products.Append(product);
        }


    }
}
