using CatalogAPI.Repositories;
using CatalogAPI.Services;
using CatalogAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

//DI configuration
builder.Services.AddScoped<IProductRepository, ProductJsonRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();
//Middleware configuration

app.Use(async (context, next) =>{
    Console.WriteLine("Middleware-1 invoked");
    await next();
    Console.WriteLine("Middleware-1 completed");
});


app.Use(async (context, next) =>{
    Console.WriteLine("Middleware-2 invoked");
    await next();
    Console.WriteLine("Middleware-2 completed");
});

app.Use(async (context, next) =>{
    Console.WriteLine("Middleware-3 invoked");
    await next();
    Console.WriteLine("Middleware-3 completed");
});

// app.MapGet("/", () =>
// {
//     return "Hello EveryOne!";
// });

app.MapGet("/products", () =>{
    return new[]{
        new {id=1, name="Product-1"},
        new {id=2, name="Product-2"}
    };
});

app.UseMiddleware<RequestLoggingMiddleware>();
app.MapControllers();
app.Run();