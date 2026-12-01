using OrderProcessing.Models;


namespace OrderProcessing.Repositories;


public class OrderRepository
{
    public List<Order> Orders = new List <Order>();

    public OrderRepository(){
         Orders.Add(new Order { OrderId = 101, OrderDate = new DateTime(2026, 11, 19), Amount = 1500.50m, CustomerName = "Rahul Patil" });

        Orders.Add(new Order { OrderId = 102, OrderDate = new DateTime(2026, 11, 18), Amount = 2500.00m, CustomerName = "Sneha Joshi" });

        Orders.Add(new Order { OrderId = 103, OrderDate = new DateTime(2026, 11, 17), Amount = 3500.75m, CustomerName = "Akash Shinde" });

        Orders.Add(new Order { OrderId = 104, OrderDate = new DateTime(2026, 11, 16), Amount = 1200.00m, CustomerName = "Priya Sharma" });

        Orders.Add(new Order { OrderId = 105, OrderDate = new DateTime(2026, 11, 15), Amount = 5000.00m, CustomerName = "Amit Kulkarni" });

        Orders.Add(new Order { OrderId = 106, OrderDate = new DateTime(2026, 11, 14), Amount = 1800.50m, CustomerName = "Pooja Patil" });

        Orders.Add(new Order { OrderId = 107, OrderDate = new DateTime(2026, 11, 13), Amount = 3200.00m, CustomerName = "Rohit Desai" });

        Orders.Add(new Order { OrderId = 108, OrderDate = new DateTime(2026, 11, 12), Amount = 4500.75m, CustomerName = "Neha More" });

        Orders.Add(new Order { OrderId = 109, OrderDate = new DateTime(2026, 11, 11), Amount = 2750.00m, CustomerName = "Sagar Patil" });

        Orders.Add(new Order { OrderId = 110, OrderDate = new DateTime(2026, 11, 10), Amount = 6000.00m, CustomerName = "Priyanka Joshi" });

    }

    public List <Order> GetAll(){
        Console.WriteLine("get all Methos Invoked");

        return Orders;
    }

    public Order? GetById(int orderId){
        List<Order> allOrders = GetAll();
        Order? theOrder =null;

        for(int i=0;i < allOrders.Count;i++){
            if(allOrders[i].OrderId == orderId){
                theOrder = allOrders[i];
                return theOrder;
            }
        }
        return theOrder;
    }

    public bool Create (Order theOrder){
        bool status = false;
        this.Orders.Add(theOrder);
        status=true;
        return status;
    }

    public bool Update(Order? OrdertoUpdate){
        bool status=false;
        if (OrdertoUpdate == null)
        {
           return status;
        }
        Order? existingOrder=GetById(OrdertoUpdate.OrderId);
        if(existingOrder!=null){
            existingOrder=OrdertoUpdate;
            status=true;
        }
        return status;
    }

    public bool Delete(int orderId){
        bool status = false;
        Order? existingOrder = GetById(orderId);
        if(existingOrder!=null){
            Orders.Remove(existingOrder);
            status = true;
        }
        return status;
    }

}


