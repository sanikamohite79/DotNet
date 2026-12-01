namespace CustomerOrder.Models;
using CustomerOrder.Models;

public class Catalog
{
    public List<Product> products= new List<Product>();

    public Catalog()
    {
        this.products.Add(new Product { Id = 1, Title = "Product 1", Price = 10.99m });
        this.products.Add(new Product { Id = 2, Title = "Product 2", Price = 19.99m });
    }

//indexer
    public Product this[int index]
        {
            get{return products[index];}
            set{products[index] = value;}
        }
    public List<Product> GetAllProducts()
        {
            return products;
        }
    }    