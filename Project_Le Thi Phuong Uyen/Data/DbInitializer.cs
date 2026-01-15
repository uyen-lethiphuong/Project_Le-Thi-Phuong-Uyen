using Microsoft.EntityFrameworkCore;
using Project_Le_Thi_Phuong_Uyen.Models;

namespace Project_Le_Thi_Phuong_Uyen.Data
{
    public class DbInitializer
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ShopContext(
                serviceProvider.GetRequiredService<DbContextOptions<ShopContext>>()))
            {
                // kiểm tra đã có Baze de Date creată anterior
                if (context.Product.Any())
                {
                    return; // BD a fost creată anterior
                }

                // 1. Thêm Category (pentru a obține ID-ul pentru produse) 
                var cat1 = new Category { Name = "Telefoane" };
                var cat2 = new Category { Name = "Laptopuri" };
                context.Category.AddRange(cat1, cat2);
                context.SaveChanges();

                // 2. Thêm produse Produsele liên quan đến Category
                context.Product.AddRange(
                    new Product { Name = "iPhone 13", Price = 4500, Description = "Ultimul model", CategoryID = cat1.ID },
                    new Product { Name = "Samsung S21", Price = 4000, Description = "Android performant", CategoryID = cat1.ID },
                    new Product { Name = "Dell XPS", Price = 7500, Description = "Subțire și ușor", CategoryID = cat2.ID }
                );

                // 3. Thêm Clienții
                context.Customer.AddRange(
                    new Customer { FullName = "Popescu Ion", Address = "București, Sector 1", Email = "ion.popescu@test.com", BirthDate = DateTime.Parse("1990-01-01") },
                    new Customer { FullName = "Ionescu Maria", Address = "Cluj-Napoca, Centru", Email = "maria.ionescu@test.com", BirthDate = DateTime.Parse("1995-05-05") }
                );

                // Lưu tất cả lại để obține ID-urile
                context.SaveChanges();

                //Thêm dữ liệu mẫu cho Review(Để test ML.NET)
            // Lấy ID của sản phẩm và khách hàng vừa tạo ở trên
                var iphone = context.Product.FirstOrDefault(p => p.Name == "iPhone 13");
                var client = context.Customer.FirstOrDefault(c => c.FullName == "Popescu Ion");

                if (iphone != null && client != null)
                {
                    // // Kiểm tra nếu chưa có review nào thì mới thêm
                    if (!context.Review.Any())
                    {
                        context.Review.AddRange(
                            new Review
                            {
                                Comment = "Un telefon excelent, funcționează foarte rapid.",
                                Rating = 5,
                                ProductID = iphone.ID,
                                CustomerID = client.ID,
                                ReviewDate = DateTime.Now
                            },
                            new Review
                            {
                                Comment = "Livrarea a întârziat și cutia era puțin deteriorată.",
                                Rating = 2,
                                ProductID = iphone.ID,
                                CustomerID = client.ID,
                                ReviewDate = DateTime.Now
                            },
                            new Review
                            {
                                Comment = "Este ok, dar prețul este cam mare pentru ce oferă.",
                                Rating = 3,
                                ProductID = iphone.ID,
                                CustomerID = client.ID,
                                 ReviewDate = DateTime.Now,
                            }
                        );
                        context.SaveChanges();
                    }
                }
            }
        }
    }
}

