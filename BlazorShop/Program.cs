using BlazorShop.Client.Pages;
using BlazorShop.Components;
using BlazorShop.Data;
using Microsoft.EntityFrameworkCore;
using BlazorShop.Client.Models;
using BlazorShop.Client.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=products.db"));

// Register services for pre-rendering
builder.Services.AddHttpClient<ProductService>(client => 
{
    client.BaseAddress = new Uri("http://localhost:5168");
});

var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
    if (!context.Products.Any())
    {
        context.Products.AddRange(
            new Product { Name = "Вентилятор", Price = 170, Description = "фвфвфв", Category = "Электроника", InStock = 20 },
            new Product { Name = "Монитор Dell UltraSharp 27\"", Price = 42500, Description = "4K UHD, IPS, USB-C, 60 Гц, 99% sRGB, поворотная подставка", Category = "Электроника", InStock = 10 },
            new Product { Name = "Наушники Sony WH-1000XM5", Price = 29990, Description = "Беспроводные наушники с активным шумоподавлением, до 30 часов работы", Category = "Аксессуары", InStock = 30 },
            new Product { Name = "Кресло офисное Ergonomic Pro", Price = 18500, Description = "Эргономичное кресло с поддержкой поясницы, регулируемые подлокотники", Category = "Мебель", InStock = 15 },
            new Product { Name = "Смартфон Samsung Galaxy A54", Price = 32990, Description = "6.4\" Super AMOLED, 128 ГБ, камера 50 МП, аккумулятор 5000 мАч", Category = "Электроника", InStock = 50 },
            new Product { Name = "Ноутбук ASUS VivoBook 15", Price = 54990, Description = "Ноутбук с процессором Intel Core i5, 8 ГБ ОЗУ, SSD 512 ГБ, экран 15.6\" Full HD", Category = "Электроника", InStock = 25 }
        );
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(BlazorShop.Client.Routes).Assembly);

app.Run();
