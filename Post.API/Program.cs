using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Post.API.Infrastructure;
using Post.BLL.Services;
using Post.BLL.Services.Interfaces;
using Post.DAL.Context;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;
var authority = configuration["Authentication:Authority"] ?? "http://authservice";
const string audience = "agroscout.api";

// DbContext (PostgreSQL)
builder.Services.AddDbContext<PostDbContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString("PostDatabase"), x => x.UseNetTopologySuite()));

// Authentication (JWT from IdentityServer)
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = authority;
        options.RequireHttpsMetadata = false;
        options.ConfigurationManager = new JwtConfigurationManager(authority);
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuers = new[] { authority, "http://authservice", "http://localhost:6000", "http://127.0.0.1:8080", "http://user.api:8080" },
            ValidAudiences = new[] { audience, $"{authority.TrimEnd('/')}/resources", "http://authservice/resources", "http://authservice:8080/resources", "http://localhost:6000/resources", "http://127.0.0.1:8080/resources", "http://user.api:8080/resources" },
            ValidateIssuer = true,
            ValidateAudience = true
        };
    });

builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "PostService API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT from IdentityServer. Obtain via User.API /api/auth/login"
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

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PostDbContext>();
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
