using BoilerPlateApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BoilerPlateApi.Services.Account;

public static class ModelBuilderExtensions
{
    public static void Seed(this ModelBuilder modelBuilder, IConfiguration configuration)
    {
        var roles = SeedRoles(modelBuilder);
        SeedUsers(modelBuilder, configuration, roles);
    }

    private static List<IdentityRole> SeedRoles(ModelBuilder modelBuilder)
    {
        List<IdentityRole> roles = new List<IdentityRole>()
        {
            new IdentityRole
            {
                Name = "Admin",
                NormalizedName = "ADMIN"
            },
            new IdentityRole
            {
                Name = "User",
                NormalizedName = "USER"
            },
        };

        modelBuilder.Entity<IdentityRole>().HasData(roles);

        return roles;
    }

    private static void SeedUsers(ModelBuilder modelBuilder, IConfiguration configuration, List<IdentityRole> roles)
    {

            string? password = configuration["DefaultUsers:Admin:Password"];
            string? email = configuration["DefaultUsers:Admin:Email"];

            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email))
            {
                throw new Exception("Password and Email are required to seed users, verify in appsettings.json");
            }
            
            var passwordHasher = new PasswordHasher<User>();
            List<User> users = new List<User>()
            {
                new User()
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    NormalizedEmail = email?.ToUpper(),
                    NormalizedUserName = email?.ToUpper(),
                    LockoutEnabled = false,
                    SecurityStamp = Guid.NewGuid().ToString("D")
                }
            };
            modelBuilder.Entity<User>().HasData(users);
            
           
            
            users[0].PasswordHash = passwordHasher.HashPassword(users[0], password);

            List<IdentityUserRole<string>> userRoles = new List<IdentityUserRole<string>>()
            {
                new IdentityUserRole<string>()
                {
                    UserId = users[0].Id,
                    RoleId = roles[0].Id
                }
            };

            modelBuilder.Entity<IdentityUserRole<string>>().HasData(userRoles);

            List<IdentityUserClaim<string>> userClaims = new List<IdentityUserClaim<string>>()
            {
                new IdentityUserClaim<string>()
                {
                    Id = 1,
                    UserId = users[0].Id,
                    ClaimType = "Permission",
                    ClaimValue = "CanRead"
                },
                new IdentityUserClaim<string>
                {
                    Id = 2,
                    UserId = users[0].Id,
                    ClaimType = "Permission",
                    ClaimValue = "CanWrite"
                }
            };

            modelBuilder.Entity<IdentityUserClaim<string>>().HasData(userClaims);
        }

    
}