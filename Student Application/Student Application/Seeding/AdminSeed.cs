using Student_Application.Data_Models;
using Student_Application.Dbcontext;

namespace Student_Application.Seeding
{
    public class AdminSeed
    {
        public static void SeedAdmin(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<StudentDbcontext>();
            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            // Ensure DB exists
            context.Database.EnsureCreated();

            // 
            if (!context.Users.Any(u => u.Role == "Admin"))
            {
                var adminSection = config.GetSection("AdminUser");

                var admin = new User
                {
                    Username = adminSection["Username"]!,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(adminSection["Password"]!),
                    Role = adminSection["Role"] ?? "Admin"
                };

                context.Users.Add(admin);
                context.SaveChanges();
            }
        }
    }
}
