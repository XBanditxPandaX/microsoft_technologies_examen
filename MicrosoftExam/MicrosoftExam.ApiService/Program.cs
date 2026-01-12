using Microsoft.EntityFrameworkCore;
using MicrosoftExam.ApiService.Data;
using MicrosoftExam.ApiService.Models;
using MicrosoftExam.ApiService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.AddServiceDefaults();

builder.Services.AddDbContext<ECommerceDbContext>(options =>
    options.UseInMemoryDatabase("ECommerceDb"));

builder.Services.AddSingleton<ProductService>();

builder.Services.AddScoped<IProductService, DatabaseProductService>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ECommerceDbContext>();
    context.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/products", (IProductService productService) =>
{
    return Results.Ok(productService.GetAllProducts());
});

app.MapPost("/orders", (OrderRequest request, OrderService orderService) =>
{
    var (response, errors) = orderService.ProcessOrder(request);

    if (errors != null)
    {
        return Results.Ok(errors);
    }

    return Results.Ok(response);
});

app.Run();
