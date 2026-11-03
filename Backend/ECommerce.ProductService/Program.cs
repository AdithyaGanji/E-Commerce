using ECommerce.ProductService.Data;
using ECommerce.ProductService.DTOs.Category;
using ECommerce.ProductService.DTOs.Product;
using ECommerce.ProductService.Middlewares;
using ECommerce.ProductService.Models;
using ECommerce.ProductService.Repositories.Classes;
using ECommerce.ProductService.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// --- Database Context Configuration ---
builder.Services.AddDbContext<ProductDBContext>(options => {
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// --- Authentication Configuration ---
builder.Services.AddAuthentication(options => {
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ClockSkew = TimeSpan.Zero,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
                builder.Configuration["Jwt:Key"]!
            )
        )
    };
});

// --- REPOSITORIES ---
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<CategoryRepository>();

// --- SERVICES ---
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<CategoryService>();

// --- Automapper Mappings ---
builder.Services.AddAutoMapper(o => {
    o.CreateMap<Product, ProductDTO>()
        .ForMember(
            dest => dest.CategoryName,
            opt => opt.MapFrom(src => src.Category!.Name)
        );
    o.CreateMap<ProductCreateDTO, Product>().ReverseMap();
    o.CreateMap<ProductUpdateDTO, Product>().ReverseMap();

    o.CreateMap<Category, CategoryDTO>().ReverseMap();
    o.CreateMap<Category, CategoryCreateAndUpdateDTO>().ReverseMap();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseMiddleware<DecryptAndValidateJWT>();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
