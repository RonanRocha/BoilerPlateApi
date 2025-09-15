using System.Threading.RateLimiting;
using Asp.Versioning;
using Asp.Versioning.Conventions;
using BoilerPlateApi.Context;
using BoilerPlateApi.EndPoints;
using BoilerPlateApi.Middlewares;
using BoilerPlateApi.Models;
using BoilerPlateApi.Services.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthorizationBuilder()
  .AddPolicy("administrators", policy =>
        policy
            .RequireRole("Admin"));


builder.Services.AddHttpLogging(o => { });

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message} (User: {UserName}){NewLine}{Exception}")
    .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day, outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message} (User: {UserName}){NewLine}{Exception}")
    .CreateLogger();


builder.Host.UseSerilog();

builder.Services.AddTransient<IEmailSender<User>, EmailSender<User>>();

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
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "BoilerPlateAPI", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = @"JWT Authorization header using the Bearer scheme.
                   \r\n\r\n Enter 'Bearer'[space] and then your token in the text input below.",
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                          new OpenApiSecurityScheme
                          {
                              Reference = new OpenApiReference
                              {
                                  Type = ReferenceType.SecurityScheme,
                                  Id = "Bearer"
                              }
                          },
                         new string[] {}
                    }
                });
});


builder.Services.AddDbContext<AppDbContext>(options =>
{

    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"),
       x => x.MigrationsAssembly(typeof(AppDbContext).Assembly.GetName().ToString()));
    options.UseLowerCaseNamingConvention();

    //options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
    //    x => x.MigrationsAssembly(typeof(AppDbContext).Assembly.GetName().ToString()));
    //options.UseLowerCaseNamingConvention();
});


builder.Services.AddIdentityCore<User>(
    x =>
    {
        x.SignIn.RequireConfirmedEmail = true;
        x.SignIn.RequireConfirmedAccount = true;
        x.SignIn.RequireConfirmedPhoneNumber = false;
    })
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppDbContext>()
.AddSignInManager()
.AddRoleManager<RoleManager<IdentityRole>>()
.AddDefaultTokenProviders();

builder.Services.AddAuthentication();

builder.Services.AddIdentityApiEndpoints<User>();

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




app.UseSerilogRequestLogging();

app.UseRateLimiter();
app.UseHttpsRedirection();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<UserEnricherMIddleware>();

app.AddAuthenticationEndpoints()
    .WithApiVersionSet(apiVersionSet)
    .MapToApiVersion(1.0);

app.AddCustomersEndpoints()
    .WithApiVersionSet(apiVersionSet)
    .MapToApiVersion(1.0);


app.Run();