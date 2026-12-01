namespace PortalApp.Controllers;
using Microsoft.AspNetCore.Mvc;
using CustomerOrder.Models;

public class ProductController : Controller
{
    public IActionResult Index()
    {
        Catalog catalog = new Catalog();
      
        this.ViewData["allProducts"] = catalog.GetAllProducts();
        return View();
    }
}