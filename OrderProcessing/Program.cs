using OrderProcessing.Models;
using OrderProcessing.Repositories;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

OrderRepository repo = new OrderRepository();
app.MapGet("/api/Orders",()=>{return repo.GetAll();});

app.MapGet("/api/Orders/{id}",(int id) => {
    return repo.GetById(id);
});

app.MapPost("/api/Orders", (Order order) =>
{
    bool status = repo.Create(order);

    return status
        ? Results.Ok("Order added successfully")
        : Results.BadRequest("Unable to add order");
});

app.MapPut("/api/orders/{id}", (int id, Order order) =>
{
    order.OrderId = id;
    repo.Update(order);
    return "Order Update succesfully";
});

app.MapDelete("/api/orders/{id}",(int id)=>{
    repo.Delete(id);
    return " Order Deleted";
});  

app.Run();


