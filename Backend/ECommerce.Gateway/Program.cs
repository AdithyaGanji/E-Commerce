using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Ocelot Configuration
builder.Configuration
    .SetBasePath(
        builder.Environment.ContentRootPath
    )
    .AddJsonFile(
        "ocelot.json", optional: false, reloadOnChange: true
    );

// CORS Configuration
builder.Services.AddCors(options => {
    options.AddPolicy("ReactFrontend", policy => {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();

app.UseCors("ReactFrontend");

await app.UseOcelot();

await app.RunAsync();
