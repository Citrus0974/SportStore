using System;

namespace SportStore.Models
{
    public class SeedData
    {
        public static void EnsurePopulated(IApplicationBuilder app)
        {
            //AppDBContext context = app.ApplicationServices.GetRequiredService<AppDBContext>();
            using var scope = app.ApplicationServices.CreateScope();

            AppDBContext context = scope.ServiceProvider.GetRequiredService<AppDBContext>();
            //context.Database.EnsureCreated();

            if (!context.Products.Any())
            {
                context.Products.AddRange(
                    new Product { Name = "Kayak", Description = "Boat for person", Category = "Watersport", Price = 50000.95M},
                    new Product { Name = "Lifejacket", Description = "Fashion jacket", Category = "Watersport", Price = 25000M},
                    new Product { Name = "Soccer ball", Description = "FIFA ball", Category = "Football", Price = 8500.57M},
                    new Product { Name = " Corne r Flags ", Description = "Give your pl aying field а professional touch", Category = " Soccer",Price = 34.95m },
                    new Product { Name = " Stadium", Description = " Fl at- packed 35, 000 - seat stadi um ", Category = " Soccer", Price = 79500},
                    new Product { Name = " Thinking Сар", Description = "Improve brain ef ficien cy Ьу 75%", Category = "Chess", Price = 16},
                    new Product { Name = "Unst eady Chair", Description = "Secr etly give your oppone nt а disadvantage", Category = " Chess", Price = 29.95m }, 
                    new Product { Name = " Human Chess Board", Description = "А fun game for t he family", Category = "Chess", Price = 75 },
                    new Product { Name = "Bling-Bling King", Description = "Gold-plated, diamond-s t udd ed King", Category = "Che ss", Price = 1200 }
                    );
                context.SaveChanges();
            }
            if (!context.Orders.Any())
            {
                context.Orders.AddRange(
                    new Order { Lines = null, Name = "test", AdressLine1 = "gde123", City = "Siettle", Country = "Belarus", GiftWrap = false },
                    new Order { Lines = null, Name = "test2", AdressLine1 = "gde1234", AdressLine2 = "kuda4321", City = "Siettle1", Country = "Belarus2", GiftWrap = true }
                    );
                context.SaveChanges();
            }
        }
    }
}
