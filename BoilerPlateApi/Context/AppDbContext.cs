using BoilerPlateApi.Models.Account;
using BoilerPlateApi.Services.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BoilerPlateApi.Context;

public class AppDbContext : IdentityDbContext<User>
{
    private readonly IConfiguration _configuration;
    public AppDbContext(DbContextOptions<AppDbContext> options, IConfiguration configuration) : base(options)
    {
        _configuration = configuration;
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ModelBuilderExtensions.Seed(modelBuilder, _configuration);
        base.OnModelCreating(modelBuilder);
        
        
        modelBuilder.Entity<User>(b =>
        {
            b.ToTable("user");
        });

        modelBuilder.Entity<IdentityRole>(b =>
        {
            b.ToTable("role");
        });
        
        modelBuilder.Entity<IdentityUserClaim<string>>(b =>
        {
            b.ToTable("user_claims");
        });

        modelBuilder.Entity<IdentityUserLogin<string>>(b =>
        {
            b.ToTable("user_logins");
        });

        modelBuilder.Entity<IdentityUserToken<string>>(b =>
        {
            b.ToTable("user_tokens");
        });

   

        modelBuilder.Entity<IdentityRoleClaim<string>>(b =>
        {
            b.ToTable("role_claims");
        });

        modelBuilder.Entity<IdentityUserRole<string>>(b =>
        {
            b.ToTable("user_roles");
        });
        
        
    }

}