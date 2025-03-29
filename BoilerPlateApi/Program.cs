using System.Threading.RateLimiting;
using Asp.Versioning;
using Asp.Versioning.Conventions;
using BoilerPlateApi.Context;
using BoilerPlateApi.Models;
using BoilerPlateApi.Services.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<IEmailSender, EmailService>();

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
    options.ApiVersionReader = ApiVersionReader.Combine
    (
        new UrlSegmentApiVersionReader(),
        new HeaderApiVersionReader("X-Api-Version")
    );
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

builder.Services.AddRateLimiter(opt =>
{
    opt.AddFixedWindowLimiter("DefaultRateLimit", options =>
    {
        options.PermitLimit = 100;
        options.Window = TimeSpan.FromMinutes(1);
        options.QueueLimit = 5;
        options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });

    opt.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
        x => x.MigrationsAssembly(typeof(AppDbContext).Assembly.GetName().ToString()));
    options.UseLowerCaseNamingConvention();
});


builder.Services.AddIdentityApiEndpoints<User>(x =>
    {
        x.SignIn.RequireConfirmedEmail = true;
        x.SignIn.RequireConfirmedAccount = false;
        x.SignIn.RequireConfirmedPhoneNumber = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication();

var app = builder.Build();

var apiVersionSet = app.NewApiVersionSet()
    .HasApiVersion(1.0)
    .ReportApiVersions().Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseRateLimiter();
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapGroup("/api/v{version:apiVersion}/authentication/")
    .WithApiVersionSet(apiVersionSet)
    .MapToApiVersion(1.0)
    .MapIdentityApi<User>();

app.MapPost("/api/v{version:apiVersion}/authentication/logout",
        async (SignInManager<User> signInManager, [FromBody] object? empty) => { await signInManager.SignOutAsync(); })
    .WithApiVersionSet(apiVersionSet)
    .MapToApiVersion(1.0);

//app.MapControllers();

app.Run();