
using Microsoft.AspNetCore.Identity;
using WebLabsV06_Lab3.DAL.Entities;

namespace WebLabsV06_Lab3.DAL.Data
{
    public class DbInitializer
    {
        public static async Task Seed(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // Создаём роль администратора
            string roleName = "admin";

            if (await roleManager.FindByNameAsync(roleName) == null)
            {
                await roleManager.CreateAsync(
                    new IdentityRole(roleName));
            }

            // Создаём первого пользователя
            string adminEmail = "admin@mail.ru";

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(
                    admin, "Admin123!");

               
                if (!result.Succeeded)
                {
                    throw new Exception(
                        string.Join("; ", result.Errors.Select(e => e.Description)));
                }

                await userManager.AddToRoleAsync(admin, roleName);
            }

            // Создаём второго пользователя
            string userEmail = "user@mail.ru";

            if (await userManager.FindByEmailAsync(userEmail) == null)
            {
                var user = new ApplicationUser
                {
                    UserName = userEmail,
                    Email = userEmail,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(user, "User123!");
            }
        }
    }
}
