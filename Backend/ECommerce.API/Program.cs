using ECommerce.API.Middlewares;
using ECommerce.Application.Data;
using ECommerce.Application.DTOs.Cart;
using ECommerce.Application.DTOs.CartItem;
using ECommerce.Application.DTOs.Categories;
using ECommerce.Application.DTOs.Order;
using ECommerce.Application.DTOs.OrderItem;
using ECommerce.Application.DTOs.Products;
using ECommerce.Application.DTOs.User;
using ECommerce.Application.DTOs.User.ResponseDTOs;
using ECommerce.Application.Repositories;
using ECommerce.Application.Services;
using ECommerce.Domain.Models;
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
builder.Services.AddDbContext<AppDBContext>(options => {
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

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

builder.Services.AddCors(options => {
    options.AddPolicy("ReactFrontend", policy => {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// --- REPOSITORIES ---
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<CartRepository>();
builder.Services.AddScoped<OrderRepository>();
builder.Services.AddScoped<PaymentMethodRepository>();
builder.Services.AddScoped<RefreshTokenRepository>();

// --- SERVICES ---
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<OrderService>();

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

    //o.CreateMap<User, UserLoginResponseDTO>()
    //    .ForMember(
    //        dest => dest.Role,
    //        opt => opt.MapFrom(src => src.Role.ToString())
    //    );

    o.CreateMap<User, UserRegisterResponseDTO>()
        .ForMember(
            dest => dest.Role,
            opt => opt.MapFrom(src => src.Role.ToString())
        );

    o.CreateMap<Cart, CartDTO>();
    o.CreateMap<CartItem, CartItemDTO>()
       .ForMember(
            dest => dest.Product,
            opt => opt.MapFrom(src => src.Product)
        );

    o.CreateMap<Order, OrderDTO>()
        .ForMember(
            dest => dest.OrderStatus,
            opt => opt.MapFrom(src => src.OrderStatus!.Name)
        )
        .ForMember(
            dest => dest.OrderItems,
            opt => opt.MapFrom(src => src.OrderItems)
        )
        .ForMember(
            dest => dest.PaymentMethod,
            opt => opt.MapFrom(src => src.PaymentMethod!.Name)
        );
    o.CreateMap<OrderItem, OrderItemDTO>()
        .ForMember(
            dest => dest.ProductName,
            src => src.MapFrom(src => src.Product!.Name)
        )
        .ForMember(
            dest => dest.ImageURL,
            src => src.MapFrom(src => src.Product!.ImageURL)
        );
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
    app.MapScalarApiReference();
}


app.UseHttpsRedirection();

app.UseCors("ReactFrontend");

app.UseMiddleware<DecryptAndValidateJWT>();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
