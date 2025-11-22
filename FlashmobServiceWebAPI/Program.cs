using FlashmobServiceWebAPI.Data;
using FlashmobServiceWebAPI.Interfaces;
using FlashmobServiceWebAPI.Models;
using FlashmobServiceWebAPI.Repositories;
using FlashmobServiceWebAPI.Services;
using MongoDB.Driver;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Додано: Налаштування порту для Railway
var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(Int32.Parse(port));
});

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FlashmobServiceWebAPI",
        Version = "v1",
        Description = "Flashmob Service Web API with JWT Authentication",
        Contact = new OpenApiContact
        {
            Name = "Flashmob Team",
            Email = "support@flashmob.com"
        }
    });

    // Додавання схеми безпеки для JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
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

// MongoDB
builder.Services.AddSingleton<IMongoClient>(serviceProvider =>
{
    var connectionString = builder.Configuration.GetConnectionString("MongoDB");
    return new MongoClient(connectionString);
});

// JWT Configuration
var jwtSettings = new JwtSettings
{
    Secret = builder.Configuration["JwtSettings:Secret"] ?? "DefaultSuperSecretKeyForDevelopment_MustBeLongEnough",
    Issuer = builder.Configuration["JwtSettings:Issuer"] ?? "FlashmobServiceWebAPI",
    Audience = builder.Configuration["JwtSettings:Audience"] ?? "FlashmobServiceWebAPI-Users",
    ExpirationMinutes = int.TryParse(builder.Configuration["JwtSettings:ExpirationMinutes"], out var minutes) ? minutes : 60
};
builder.Services.AddSingleton(jwtSettings);

// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Services
builder.Services.AddScoped<MongoDbContext>();
builder.Services.AddScoped<IRepository<User>, MongoUserRepository>();
builder.Services.AddScoped<IUserRepository, MongoUserRepository>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<IJwtService, JwtService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // ПРОСТИЙ ВИКЛИК БЕЗ НАЛАШТУВАНЬ
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();