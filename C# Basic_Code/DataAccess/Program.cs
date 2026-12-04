
using MySql.Data.MySqlClient;
using DataAccess.Repositories;
using DataAccess.Models;

public class Program
{
    static void Main(string[] args)
    {
        ProductRepository repo = new ProductRepository();
        List<Product> products = repo.GetAllProducts();
        foreach (Product product in products)
        {
            Console.WriteLine($"Id: {product.Id}, Title: {product.Title}, Description: {product.Description}");
        }


        repo.AddProduct(new Product { Title = "New Product", Description = "This is a new product." });

        repo. UpdateProduct(new Product { Id = 1, Title = "Updated Product", Description = "This product has been updated." });

        repo.DeleteProduct(10);

    }
}

