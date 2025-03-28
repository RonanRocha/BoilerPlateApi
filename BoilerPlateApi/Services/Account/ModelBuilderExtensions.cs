using BoilerPlateApi.Models.Account;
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

            var admin = configuration["DefaultUsers:Admin:Name"];
            var defaultUser = configuration["DefaultUsers:User"];
            var passwordHasher = new PasswordHasher<User>();
            List<User> users = new List<User>()
            {
                new User()
                {
                    UserName = configuration["DefaultUsers:Admin:Email"],
                    Name = "Admin User",
                    Email = configuration["DefaultUsers:Admin:Email"],
                    EmailConfirmed = true,
                    NormalizedEmail = configuration["DefaultUsers:Admin:Email"].ToUpper(),
                    NormalizedUserName = configuration["DefaultUsers:Admin:Email"].ToUpper(),
                    LockoutEnabled = false,
                    SecurityStamp = Guid.NewGuid().ToString("D")
                },
                new User()
                {
                    UserName = configuration["DefaultUsers:User:Email"],
                    Name = "Default User",
                    Email = configuration["DefaultUsers:User:Email"],
                    EmailConfirmed = true,
                    NormalizedEmail = configuration["DefaultUsers:User:Email"].ToUpper(),
                    NormalizedUserName = configuration["DefaultUsers:User:Email"].ToUpper(),
                    LockoutEnabled = false,
                    SecurityStamp = Guid.NewGuid().ToString("D")
                }
            };
            modelBuilder.Entity<User>().HasData(users);
            
            users[0].PasswordHash = passwordHasher.HashPassword(users[0],configuration["DefaultUsers:Admin:Password"]);
            users[1].PasswordHash = passwordHasher.HashPassword(users[1],configuration["DefaultUsers:User:Password"]);


            List<IdentityUserRole<string>> userRoles = new List<IdentityUserRole<string>>()
            {
                new IdentityUserRole<string>()
                {
                    UserId = users[0].Id,
                    RoleId = roles[0].Id
                },
                new IdentityUserRole<string>()
                {
                    UserId = users[1].Id,
                    RoleId = roles[1].Id
                },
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
                },
                
                new IdentityUserClaim<string>
                {
                    Id = 3,
                    UserId = users[1].Id,
                    ClaimType = "Permission",
                    ClaimValue = "CanRead"
                },
          
            };
            
            modelBuilder.Entity<IdentityUserClaim<string>>().HasData(userClaims);

    }
}