using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Project_Le_Thi_Phuong_Uyen.Data;
using Project_Le_Thi_Phuong_Uyen.Services;
namespace Project_Le_Thi_Phuong_Uyen
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<ShopContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("ShopContext") ?? throw new InvalidOperationException("Connection string 'ShopContext' not found.")));

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            // Đăng ký HttpClient và gán nó với Service của mình
            builder.Services.AddHttpClient<ISentimentService, SentimentService>(client =>
            {
                // Nhớ thay port bằng port thật của bạn (lấy từ Swagger) // CỰC KỲ QUAN TRỌNG: Thay số 57488 bằng Port thật của Web API máy bạn
                // (Lấy từ link Swagger: https://localhost:xxxx/swagger)
                client.BaseAddress = new Uri("https://localhost:57488/");
            });


            var app = builder.Build();
            //Tạo một "phạm vi" (scope) làm việc tạm thời
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider; // Lấy ra bộ quản lý dịch vụ (để lát nữa lấy DbContext từ đây)
                DbInitializer.Initialize(services);// Gọi hàm Initialize mà bạn đã viết ở Bước 6 để nạp dữ liệu
            }               

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
