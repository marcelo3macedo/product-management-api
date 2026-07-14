using Microsoft.EntityFrameworkCore;
using MassTransit;
using FluentValidation;
using ProductManagement.Domain.Repositories;
using ProductManagement.Infrastructure.Data;
using ProductManagement.Infrastructure.Repositories;
using ProductManagement.Infrastructure.Messaging.Consumers;
using ProductManagement.Application.Services;
using ProductManagement.Application.Validators;
using ProductManagement.API.Middleware;
using ProductManagement.API.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure PostgreSQL DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Host=postgres;Database=productdb;Username=postgres;Password=postgres";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Add Repositories
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IStockMovementRepository, StockMovementRepository>();

// Add Application Services
builder.Services.AddScoped<CategoryAppService>();
builder.Services.AddScoped<ProductAppService>();
builder.Services.AddScoped<InventoryAppService>();
builder.Services.AddScoped<StockMovementAppService>();
builder.Services.AddScoped<DashboardAppService>();

// Add FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductDtoValidator>();

// Add Global Exception Handler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Configure MassTransit with RabbitMQ
builder.Services.AddMassTransit(x =>
{
    // Register consumers
    x.AddConsumer<ProductCreatedConsumer>();
    x.AddConsumer<StockMovementCreatedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitHost = builder.Configuration["RabbitMQ:Host"] ?? "rabbitmq";
        var rabbitUser = builder.Configuration["RabbitMQ:Username"] ?? "guest";
        var rabbitPassword = builder.Configuration["RabbitMQ:Password"] ?? "guest";

        cfg.Host(rabbitHost, "/", h =>
        {
            h.Username(rabbitUser);
            h.Password(rabbitPassword);
        });

        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

// Auto-apply DB creation on startup with retries (PostgreSQL could take a few seconds to start in Docker)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    for (int i = 0; i < 15; i++)
    {
        try
        {
            var db = services.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
            logger.LogInformation("Database initialized and connected successfully.");
            break;
        }
        catch (Exception ex)
        {
            logger.LogWarning("Waiting for database to be ready... Attempt {Attempt}/15. Error: {Message}", i + 1, ex.Message);
            System.Threading.Thread.Sleep(3000);
        }
    }
}

// Global Exception Handler Middleware
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Product API v1");
    c.RoutePrefix = string.Empty; // Serve Swagger at app's root URL
});

// Map Layer Endpoints
app.MapCategoryEndpoints();
app.MapProductEndpoints();
app.MapInventoryEndpoints();
app.MapStockMovementEndpoints();
app.MapDashboardEndpoints();

app.Run();
