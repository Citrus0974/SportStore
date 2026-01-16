
namespace SportStore.Models
{
    public class EFProductRepository : IProductRepository
    {
        private AppDBContext context;
        public EFProductRepository(AppDBContext ctx)
        {
            this.context = ctx;
        }
        public IEnumerable<Product> Products => context.Products;

        public void SaveProduct(Product product)
        {
            if(product.ProductID == 0)
                {
                    context.Products.Add(product);
                }
                else
                {
                    Product dbEntry = context.Products.FirstOrDefault(p => p.ProductID == product.ProductID);
                    if(dbEntry != null)
                    {
                        dbEntry.Name = product.Name;
                        dbEntry.Description = product.Description;
                        dbEntry.Price = product.Price;
                        dbEntry.Category = product.Category;
                    }
                }
        context.SaveChanges();
        }
    }
}
