using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DangKyHocPhan_2380601073.Data; // Thay bằng namespace thực tế của bạn
using Microsoft.AspNetCore.Authentication.Google;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình Database (SQL Server)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Đăng ký Identity (User & Role)
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        IConfigurationSection googleAuthNSection = builder.Configuration.GetSection("Authentication:Google");

        options.ClientId = googleAuthNSection["ClientId"];
        options.ClientSecret = googleAuthNSection["ClientSecret"];

        // Đường dẫn callback sau khi login thành công (phải khớp với Google Console)
        options.CallbackPath = "/signin-google";
    });
// 3. Cấu hình Password (Cho phép mật khẩu đơn giản để dễ đi thi)
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 4;
    options.User.RequireUniqueEmail = true;
});

// 4. Cấu hình đường dẫn khi bị chặn quyền (Redirect)
builder.Services.ConfigureApplicationCookie(options =>
{
    // Khi chưa đăng nhập mà bấm "Đăng ký", nó sẽ dẫn vào đây:
    options.LoginPath = "/Account/Login";

    // Nếu đăng nhập rồi nhưng sai quyền (ví dụ Admin vào trang Student)
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// 5. CẤU HÌNH MIDDLEWARE (Thứ tự rất quan trọng!)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // ĐỂ HIỆN ẢNH TRONG wwwroot

app.UseRouting();

app.UseAuthentication(); // XÁC THỰC (AI ĐÂY?)
app.UseAuthorization();  // PHÂN QUYỀN (ĐƯỢC LÀM GÌ?)

// 6. CHẠY SEED DATA (Tạo Role và Admin mặc định)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await DbInitializer.SeedRolesAndAdminAsync(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Có lỗi khi tạo dữ liệu mẫu (Seed Data).");
    }
}

// 7. ĐỊNH NGHĨA ROUTE (Đường dẫn)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();