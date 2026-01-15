using GrpcCustomersService;
using GrpcCustomersService.Services;
using Microsoft.EntityFrameworkCore;
using Project_Le_Thi_Phuong_Uyen.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ShopContext>(options =>

options.UseSqlServer(builder.Configuration.GetConnectionString("ShopContext")));

// Add services to the container.
builder.Services.AddGrpc();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<GrpcCRUDService>();
app.MapGrpcService<GrpcCategoryService>(); // Dịch vụ mới
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();