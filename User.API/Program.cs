using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using User.API.Config;
using User.API.Infrastructure;
using User.API.Services;
using User.BLL.Constants;
using User.BLL.Services;
using User.BLL.Services.Interfaces;
using User.DAL.Context;
using Duende.IdentityServer;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;
var authority = configuration["IdentityServer:Authority"] ?? "https://localhost:7028";

// DbContext (PostgreSQL)
builder.Services.AddDbContext<UserDbContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString("UserDatabase")));

// Identity
builder.Services
    .AddIdentity<User.DAL.Entity.User, IdentityRole<Guid>>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
    })
    .AddEntityFrameworkStores<UserDbContext>()
    .AddDefaultTokenProviders();

// IdentityServer
builder.Services.AddIdentityServer(options =>
{
    options.IssuerUri = authority;
    options.Events.RaiseErrorEvents = true;
    options.Events.RaiseInformationEvents = true;
    options.Events.RaiseFailureEvents = true;
    options.Events.RaiseSuccessEvents = true;
    options.EmitStaticAudienceClaim = true;
})
    .AddInMemoryIdentityResources(IdentityServerConfig.IdentityResources)
    .AddInMemoryApiScopes(IdentityServerConfig.ApiScopes)
    .AddInMemoryClients(IdentityServerConfig.Clients)
    .AddAspNetIdentity<User.DAL.Entity.User>()
    .AddProfileService<ProfileService>()
    .AddDeveloperSigningCredential();

builder.Services.AddLocalApiAuthentication();

// Authentication (JWT from IdentityServer)
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = authority;
        options.RequireHttpsMetadata = false;
        // Щоб UserManager.GetUserAsync(User) бачив стандартні ClaimTypes з JWT (sub → nameidentifier).
        options.MapInboundClaims = true;
        // Custom manager fixes "signature key was not found" (NET 8 + self-signed dev cert)
        options.ConfigurationManager = new JwtConfigurationManager(authority);
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuers = new[]
            {
                authority,
                "http://localhost:5190",
                "https://localhost:7028",
                "http://localhost:8080",
                "http://127.0.0.1:8080",
                "http://localhost:6000",
                "http://authservice",
                "http://authservice:8080",
                "http://user.api:8080"
            },
            ValidAudiences = new[] { IdentityServerConfig.AgroScoutApiScope, $"{authority.TrimEnd('/')}/resources", "http://localhost:5190/resources", "https://localhost:7028/resources", "http://localhost:8080/resources", "http://127.0.0.1:8080/resources", "http://localhost:6000/resources" },
            ValidateIssuer = true,
            ValidateAudience = true
        };
    });

// BLL services
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddHttpClient();
builder.Services.AddScoped<TokenService>();

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "UserService API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT from IdentityServer: POST /connect/token with grant_type=password"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Migrations and roles
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UserDbContext>();
    await db.Database.MigrateAsync();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
    foreach (var roleName in UserRoles.All)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
            await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
    }
}

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseIdentityServer();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
