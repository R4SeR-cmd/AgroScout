using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Post.API.Hubs;
using Post.API.Infrastructure;
using Post.API.Services;
using Post.BLL.Messaging;
using Post.BLL.Services;
using Post.BLL.Services.Interfaces;
using Post.DAL.Context;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;
var authority = configuration["Authentication:Authority"] ?? "http://authservice";
const string audience = "agroscout.api";

builder.Services.AddDbContext<PostDbContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString("PostDatabase"), x => x.UseNetTopologySuite()));

builder.Services.AddSignalR();
builder.Services.AddSingleton<IPostEventPublisher, SignalRPostEventPublisher>();

// AI-асистент: HTTP-клієнт до AI.API з фолбеком на статичну заглушку,
// якщо мікросервіс недоступний.
builder.Services.AddSingleton<StaticAiFirstCommentTextProvider>();
var aiBaseUrl = configuration["AiService:BaseUrl"] ?? "http://ai.api:8080";
builder.Services.AddHttpClient("ai", client =>
{
    client.BaseAddress = new Uri(aiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(5);
});
builder.Services.AddSingleton<IAiFirstCommentTextProvider>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return new HttpAiFirstCommentTextProvider(
        factory.CreateClient("ai"),
        sp.GetRequiredService<ILogger<HttpAiFirstCommentTextProvider>>(),
        sp.GetRequiredService<StaticAiFirstCommentTextProvider>());
});

var userServiceBase = configuration["UserService:BaseUrl"] ?? "http://localhost:8080";
builder.Services.AddHttpClient("userapi", client =>
{
    client.BaseAddress = new Uri(userServiceBase.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddSingleton<IUserPublicProfileProvider, HttpUserPublicProfileProvider>();

builder.Services.AddScoped<IPostService, PostService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = authority;
        options.RequireHttpsMetadata = false;
        options.MapInboundClaims = true;
        options.ConfigurationManager = new JwtConfigurationManager(authority);
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuers = new[]
            {
                authority,
                "http://authservice",
                "http://authservice:8080",
                "http://localhost:6000",
                "http://127.0.0.1:8080",
                "http://localhost:8080",
                "http://user.api:8080"
            },
            ValidAudiences = new[] { audience, $"{authority.TrimEnd('/')}/resources", "http://authservice/resources", "http://authservice:8080/resources", "http://localhost:6000/resources", "http://127.0.0.1:8080/resources", "http://user.api:8080/resources" },
            ValidateIssuer = true,
            ValidateAudience = true,
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.NameIdentifier
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var path = context.HttpContext.Request.Path;
                if (path.StartsWithSegments("/hubs") &&
                    context.Request.Query.TryGetValue("access_token", out var token))
                    context.Token = token;
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedFor;
});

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

var uploadsPath = Path.Combine(app.Environment.ContentRootPath, "uploads");
Directory.CreateDirectory(uploadsPath);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads"
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseForwardedHeaders();
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<PostHub>("/hubs/post");

app.Run();
