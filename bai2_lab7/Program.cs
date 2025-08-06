using bai2_lab7.Models;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Đăng ký các dịch vụ vào container (tương đương với ConfigureServices trong Startup.cs)

// Lấy chuỗi kết nối từ file appsettings.json
var connectionString = builder.Configuration.GetConnectionString("InventoryDatabase");

// Đăng ký DbContext với SQL Server provider
builder.Services.AddDbContext<InventoryContext>(options =>
    options.UseSqlServer(connectionString));

// Thêm dịch vụ cho MVC Controllers và Views
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 2. Cấu hình HTTP request pipeline (tương đương với Configure trong Startup.cs)

// Cấu hình cho môi trường development
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Cho phép sử dụng các file tĩnh như CSS, JS, hình ảnh trong wwwroot

app.UseRouting();

app.UseAuthorization();

// Thiết lập route mặc định để chạy trang Products đầu tiên
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}");

app.Run();