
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
    }
}
