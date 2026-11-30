using Microsoft.AspNetCore.Mvc;
using ProductWebapi.Model;


namespace ProductWebapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public  class ProductController : Controller
    {
        private static List<Product> products = new List<Product>
        {
            new Product
            {
                  Id = 1,
                Name = "Laptop",
                price = 50000
            },
             new Product
             {
                   Id = 2,
                Name = "vivo",
                price = 89400
             },

            new Product
            {
                  Id = 3,
                Name = "samsung",
                price = 500
            },

                 new Product
              {
                  Id = 4,
                Name = "sung",
                price = 5600
            },
                 new Product
              {
                  Id = 5,
                Name = "Iphone",
                price = 48585
            }
        };

        // [HttpGet]
        // public IActionResult GetActionResult()
        // {
        //     return Ok (products);
        // }


        [HttpGet("{id}")]
        public IActionResult GetActionResult(int id)
        {
                Product product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();

            }

            return Ok(product);
        }


        [HttpPost]
        public IActionResult AddProduct(Product product)
    {   
        products.Add(product);

        return Ok(product);
    }


  [HttpGet("{id}")]

   
   public IActionResult UpdateProduct(int id, Product product)
        {
             Product existingProduct = products.FirstOrDefault(p => p.Id == id);
            

        if (existingProduct == null)
            {
                return  NotFound();
            }

             existingProduct.Name = product.Name;
            existingProduct.price = product.price;
                
            
            return Ok (existingProduct);
            
        }


    [HttpDelete("{id}")]
public IActionResult DeleteProduct(int id)
{
    Product product = products.FirstOrDefault(p => p.Id == id);

    if (product == null)
    {
        return NotFound();
    }

    products.Remove(product);

    return Ok(product);
}
    
        
      
        [HttpGet]
        public IActionResult GetActionResult()
        {
            return Ok (products);
        }      
        



    }

}