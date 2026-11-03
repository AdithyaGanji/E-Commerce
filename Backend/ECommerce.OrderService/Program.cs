using ECommerce.OrderService.Data;
using ECommerce.OrderService.DTOs;
using ECommerce.OrderService.Middlewares;
using ECommerce.OrderService.Models;
using ECommerce.OrderService.Repositories.Classes;
using ECommerce.OrderService.Services;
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

builder.Services.AddHttpClient("ProductService", client => {
    client.BaseAddress = new Uri(
        builder.Configuration["ServiceUrls:ProductService"]!
    );
});
builder.Services.AddHttpClient("UserService", client => {
    client.BaseAddress = new Uri(
        builder.Configuration["ServiceUrls:UserService"]!
    );
});

// --- Database Context Configuration ---
builder.Services.AddDbContext<OrderDBContext>(options => {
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
builder.Services.AddScoped<OrderRepository>();
builder.Services.AddScoped<CartRepository>();
builder.Services.AddScoped<PaymentMethodRepository>();

// --- SERVICES ---
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<ProductServiceClient>();
builder.Services.AddScoped<UserServiceClient>();

// --- Automapper Mappings ---
builder.Services.AddAutoMapper(o => {
    o.CreateMap<Cart, CartDTO>()
        .ForMember(
            dest => dest.Items,
            opt => opt.MapFrom(src => src.Items)
        );

    o.CreateMap<CartItem, CartItemDTO>()
        .ForMember(
            dest => dest.ItemTotal,
            opt => opt.MapFrom(src => src.Product!.Price * src.Quantity)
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

app.UseMiddleware<DecryptAndValidateJWT>();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
