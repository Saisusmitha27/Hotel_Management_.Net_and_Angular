
using HotelManagement.Entities;
using HotelManagement.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Data;

public static class AdminSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        const string email = "admin@hotel.com";

        if (await context.Users.AnyAsync(user => user.Email == email))
        {
            return;
        }

        var admin = new User
        {
            FullName = "Sharmi",
            Email = email,
            PhoneNumber = string.Empty,
            Role = UserRole.Admin,
            IsActive = true
        };

        var passwordHasher = new PasswordHasher<User>();

        admin.PasswordHash =
            passwordHasher.HashPassword(admin, "Sharmi@12345");

        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}
