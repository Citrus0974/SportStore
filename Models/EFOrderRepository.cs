
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace SportStore.Models
{
    public class EFOrderRepository : IOrderRepository
    {
        private AppDBContext dBContext;
        public EFOrderRepository(AppDBContext context)
        {
            this.dBContext = context;
        }
        IEnumerable<Order> IOrderRepository.Orders
        {
            get 
            {
                return dBContext.Orders.Include(o => o.Lines).ThenInclude(l => l.Product);
            }
        }


        void IOrderRepository.SaveOrder(Order order)
        {
            dBContext.AttachRange(order.Lines.Select(l => l.Product));
            if(order.OrderID == 0)
            {
                dBContext.Orders.Add(order);
            }
            dBContext.SaveChanges();
        }
    }
}
