using BLL.MapperProfile;
using BLL.Services;
using DLL.Context;
using DLL.Repository;
using Microsoft.AspNetCore.Identity;
using EFDIExample.MapperProfiles;
using EFDIExample.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Domain.Models;
using DLL.Queries;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.OpenApi;
using System.Security.Claims;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSerilog((context, cfg) =>
{
    cfg.ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(context)
    .Enrich.FromLogContext();// appsettings -> configuration
});

builder.Services.AddHttpClient<CurrencyService>(client =>
{
    client.BaseAddress = new Uri("https://api.privatbank.ua/");
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddOpenApi();
// Додаємо контекст бази даних та налаштовуємо підключення до SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("def")
    ));
// Додаємо Identity та налаштовуємо параметри пароля
builder.Services.AddIdentityCore<User>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 6;

    // User settings
    options.Lockout.AllowedForNewUsers = true;
    options.SignIn.RequireConfirmedEmail = false;
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@";


    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
    options.Lockout.MaxFailedAccessAttempts = 3;
    options.Lockout.AllowedForNewUsers = true;
})
.AddRoles<IdentityRole>()
.AddSignInManager<SignInManager<User>>()
.AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddScoped<IdentitySeeder>();

// Додаємо аутентифікацію з використанням JWT
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer("Bearer", options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, //  Перевіряємо видавця токена
            ValidateAudience = true, //  Перевіряємо аудиторію токена
            ValidateLifetime = true, //  Перевіряємо термін дії токена
            ValidateIssuerSigningKey = true, //  Перевіряємо підис токена
            ValidIssuer = builder.Configuration["JWT:issuer"], //  Встановлюємо допустимого видавця токена
            ValidAudience = builder.Configuration["JWT:audience"], // Встановлюємо допустиму аудиторію токена
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:key"] ?? "123--NOPRIVATEKEY--123")), //
            ClockSkew = TimeSpan.Zero, //
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = JwtRegisteredClaimNames.UniqueName, //
        };
});
builder.Services.AddAuthorization(options =>
{

    options.AddPolicy("ManageCatalog", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireRole("Admin", "Manager");
        policy.RequireClaim("sub");
    });

    options.AddPolicy("UserPolicy", policy =>
    {
        policy.RequireAuthenticatedUser();
        //policy.RequireRole("User"); why only user, if admin and manager are users too
        policy.RequireClaim("sub");
    });

    options.AddPolicy("DeleteMovie", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireRole("Admin");
        policy.RequireClaim("sub");
    });

    options.AddPolicy("MovieAccess", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("sub");

        //policy.RequireRole(""); Add roles once you need to seperate someone from movie access.
    });
});
//builder.Services.AddAuthorization(options =>
//{
//    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
//    options.AddPolicy("User", policy => policy.RequireRole("User"));
//});
//builder.Services.AddScoped<BookRepository>();
//builder.Services.AddScoped<BookService>();

//builder.Services.AddScoped<AuthorRepository>();
//builder.Services.AddScoped<AuthorService>();
// IDENTITY + JWT
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IdentityAuthService>();
builder.Services.AddScoped<JwtTokenService>();
// MOVIE
builder.Services.AddScoped<IRepository<Movie, MovieFilter>, MovieRepository>();
builder.Services.AddScoped<MovieService>();
// MOVIECOMMENT
builder.Services.AddScoped<ICommentRepository<MovieComment>, MovieCommentRepository>();
builder.Services.AddScoped<MovieCommentService>();
// REFRESHTOKEN REPOSITORY
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
// USERSUBCRIPTION AND SUBSCRIPTIONPLAN REPOSITORY
builder.Services.AddScoped<ISubscriptionPlanRepository, SubscriptionPlanRepository>();
builder.Services.AddScoped<IUserSubscriptionRepository, UserSubscriptionRepository>();
// SUBSCRIPTION SERVICE
builder.Services.AddScoped<SubscriptionService>();
// ------------------VALIDATORS--------------------
builder.Services.AddScoped<RefreshTokenValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<RefreshTokenValidator>();

builder.Services.AddScoped<ChangePasswordValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<ChangePasswordValidator>();

builder.Services.AddScoped<FilterValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<FilterValidator>();

builder.Services.AddScoped<IdentityRegisterRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<IdentityRegisterRequestValidator>();

builder.Services.AddScoped<IndentityLoginValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<IndentityLoginValidator>();

builder.Services.AddScoped<MovieCommentRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<MovieCommentRequestValidator>();

builder.Services.AddScoped<MovieRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<MovieRequestValidator>();


builder.Services.AddAutoMapper(opt =>
{
    opt.AddProfile<RequestResponceProfile>();
    opt.AddProfile<DtoMapperProfile>();
});

builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer",
    });
    c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
    });
});

var app = builder.Build();
app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI(/*o => o.SwaggerEndpoint("/openapi/v1.json", "EFDiExample")*/);

// Configure the HTTP request pipeline.


app.UseHttpsRedirection();

app.UseSerilogRequestLogging(options =>
{
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        var userId = httpContext.User.FindFirst("sub")?.Value ?? "Anonymous";
        diagnosticContext.Set("UserId", userId);
        diagnosticContext.Set("TraceId", httpContext.TraceIdentifier);
    };
});

app.UseAuthentication();// FIRST!! (CHECK PASSWORD LOGIN) } middleware
app.UseAuthorization();// SECOND!! (GIVE RIGHTS)          } middleware
app.MapControllers();

//Add seeder for roles
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var seeder = services.GetRequiredService<IdentitySeeder>();
    await seeder.SeedRolesAsync();
}

app.Run();
