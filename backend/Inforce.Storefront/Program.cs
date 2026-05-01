using System.Text;
using FluentValidation;
using Inforce.DataProvider;
using Inforce.DataProvider.Entities;
using Inforce.Services;
using Inforce.Services.AboutContents;
using Inforce.Services.AboutContents.Abstractions;
using Inforce.Services.ShortenUrls;
using Inforce.Services.ShortenUrls.Abstraction;
using Inforce.Services.Tokens;
using Inforce.Services.Tokens.Models;
using Inforce.Services.Users;
using Inforce.Services.Users.Abstractions;
using Inforce.Storefront.Models.Auth;
using Inforce.Storefront.Models.Infrastructure;
using Inforce.Storefront.Models.ShortenUrls;
using Inforce.Storefront.Validators.Auth;
using Inforce.Storefront.Validators.ShortenUrls;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);


builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.HttpOnly = HttpOnlyPolicy.Always;
    options.Secure = CookieSecurePolicy.Always;
    options.MinimumSameSitePolicy = SameSiteMode.Lax;
});

builder.Services.AddControllersWithViews();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails();

builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthorization(options =>
{
    foreach (var permission in Enum.GetValues<PermissionType>())
    {
        options.AddPolicy(permission.ToString(), policy =>
        {
            if (permission == PermissionType.UrlDelete)
            {
                policy.AddRequirements(new PermissionRequirement([
                    PermissionType.UrlDelete,
                    PermissionType.UrlDeleteOwn
                ]));
            }
            else
            {
                policy.AddRequirements(new PermissionRequirement([permission]));
            }
        });
    }
});

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtOptions:SecretKey"]!)),
            ValidIssuer = builder.Configuration["JwtOptions:Issuer"],
            ValidAudience = builder.Configuration["JwtOptions:Audience"],
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.Request.Cookies.ContainsKey("token"))
                {
                    context.Token = context.Request.Cookies["token"];
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(nameof(JwtOptions)));
builder.Services.Configure<Inforce.DataProvider.AuthorizationOptions>(builder.Configuration.GetSection(nameof(Inforce.DataProvider.AuthorizationOptions)));
builder.Services.Configure<DataSeedingOptions>(builder.Configuration.GetSection(nameof(DataSeedingOptions)));

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("RedisConnectionString");
    options.InstanceName = "Inforce_";
});
builder.Services.AddDbContext<InforceDbContext>((sp, options) =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("InforceConnectionString"),
        options =>
        {
            options.EnableRetryOnFailure();
        });
    
    options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
    
    options.UseAsyncSeeding(async (context, _, cancellationToken) =>
    {
        if (await context.Set<AboutContent>().AnyAsync(cancellationToken) is false)
        {
            string content = string.Empty;
            
            var fileName = builder.Configuration["AboutFileName"] ?? "algorithm_desc.txt";
            var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);

            if (!File.Exists(filePath)) 
            {
                throw new FileNotFoundException($"File not found {filePath}");
            }

            using (var sr = new StreamReader(filePath))
            {
                content = await sr.ReadToEndAsync(cancellationToken);
            }
            
            await context.AddAsync(new AboutContent
            {
                Text = content,
                UpdatedAt = DateTime.UtcNow
            }, cancellationToken);
        }
        
        var passwordHasher = sp.GetRequiredService<IPasswordHasher>();
        var seedingOptions = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<DataSeedingOptions>>().Value;

        if (await context.Set<User>().AnyAsync(cancellationToken))
        {
            return;
        }

        var adminRole = await context.Set<Role>().FirstAsync(r => r.Id == (int)RoleType.Admin, cancellationToken);
        var userRole = await context.Set<Role>().FirstAsync(r => r.Id == (int)RoleType.User, cancellationToken);

        var users = new List<User>
        {
            new()
            {
                Login = seedingOptions.Admin.Login,
                Email = seedingOptions.Admin.Email,
                PasswordHash = passwordHasher.HashPassword(seedingOptions.Admin.Password),
                CreatedAt = DateTime.UtcNow,
                Roles = [adminRole]
            },
            new()
            {
                Login = seedingOptions.User.Login,
                Email = seedingOptions.User.Email,
                PasswordHash = passwordHasher.HashPassword(seedingOptions.User.Password),
                CreatedAt = DateTime.UtcNow,
                Roles = [userRole]
            }
        };

        await context.Set<User>().AddRangeAsync(users, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    });
});

builder.Services.AddScoped<IAboutRepository, AboutRepository>();
builder.Services.AddScoped<IAboutService, AboutService>();
builder.Services.AddScoped<IValidator<Pagination>, PaginationValidator>();
builder.Services.AddScoped<IUrlCache, UrlCache>();
builder.Services.AddScoped<IShortenUrlService, ShortenUrlService>();
builder.Services.AddScoped<IShortenUrlRepository, ShortenUrlRepository>();
builder.Services.AddScoped<IValidator<ShortenUrlRequest>, ShortenUrlValidator>();
builder.Services.AddScoped<IBase62Converter, Base62Converter>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IJwtTokenProvider, JwtTokenProvider>();
builder.Services.AddScoped<IValidator<LoginRequest>, LoginValidator>();
builder.Services.AddScoped<IValidator<RegisterRequest>, RegisterValidator>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();


var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors();
app.UseCookiePolicy();                                                          

app.MapControllers();

app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<InforceDbContext>();
    await context.Database.MigrateAsync();
}

app.MapStaticAssets();

app.Run();
