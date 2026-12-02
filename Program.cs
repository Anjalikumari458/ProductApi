using Microsoft.EntityFrameworkCore;
using ProductApi.Data;
using ProductApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<ProductContext>(options =>
    options.UseInMemoryDatabase("ProductDb"));

var app = builder.Build();

// Seed some sample data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProductContext>();
    db.Products.AddRange(
        new Product { Name = "Laptop", Price = 55000m },
        new Product { Name = "Keyboard", Price = 1500m },
        new Product { Name = "Mouse", Price = 700m });
    db.SaveChanges();
}

app.MapControllers();

app.Run();
