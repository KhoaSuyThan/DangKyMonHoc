using Microsoft.AspNetCore.Identity;

namespace DangKyHocPhan_2380601073.Data
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // 1. Tạo các Role nếu chưa tồn tại
            string[] roleNames = { "ADMIN", "STUDENT" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. Tạo tài khoản Admin mặc định
            string adminEmail = "admin@gmail.com";
            string adminPassword = "Admin@123"; // Lưu ý: Identity mặc định yêu cầu chữ hoa, số và ký tự đặc biệt

            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var user = new IdentityUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var createPowerUser = await userManager.CreateAsync(user, adminPassword);
                if (createPowerUser.Succeeded)
                {
                    // Gán quyền ADMIN cho tài khoản này
                    await userManager.AddToRoleAsync(user, "ADMIN");
                }
            }
        }
    }
}
