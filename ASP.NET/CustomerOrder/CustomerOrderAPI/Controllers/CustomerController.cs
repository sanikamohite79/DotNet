using Microsoft.AspNetCore.Mvc;
using CustomerOrder.Repositories;
using CustomerOrder.Entities;
using CustomerOrder.Services;
namespace CustomerOrderAPI.Controllers;

// class Attributes
[ApiController]
[Route("api/[controller]")]

public class CustomerController : ControllerBase
{
    private  ICustomerService _customerService;
    public CustomerController(ICustomerService customerService)
    {
       this. _customerService = customerService;
    }

    // Method Attributes Metadata
   [HttpGet]
   public List<Customer> GetAll()
   {
        List<Customer> customer = new List<Customer>();
        customer = this._customerService.GetAll();
        return customer;   
   } 

   [HttpGet("{id}")]
    public ActionResult<Customer> GetCustomerById(int id)
    {
        Customer customer = this._customerService.GetCustomerById(id);
        if (customer == null)
        {
            return NotFound("Customer not found");
        }
        return Ok(customer);
    }

    [HttpPost]
    public ActionResult<Customer> AddCustomer([FromBody] Customer customer)
    {
        bool status = this._customerService.AddCustomer(customer);

        if (status)
        {
            return Ok("Customer added successfully");
        }
        else
        {
            return NotFound("Failed to add customer");
        }
    }


    [HttpPut("{id}")]
    public ActionResult UpdateCustomer(int id, Customer customer)
    {
        if (id != customer.Id)
        {
            return NotFound("Customer ID mismatch");
        }
        
        bool status = this._customerService.UpdateCustomer(customer);
        if (status)
        {
            return Ok("Customer updated successfully");
        }
        else
        {
            return NotFound("Customer not found");
        }
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteCustomer(int id)
    {
        bool status = this._customerService.DeleteCustomer(id);
        if (status)
        {
            return Ok("Customer deleted successfully");
        }
        else
        {
            return NotFound("Customer not found");
        }
    }

}

// decorater gives you meetadata about the class and methods. It is used to define the routing and behavior of the controller and its actions.
// Attributes are used to provide additional information about the class or method they are applied to. In this case, the attributes are used to define the routing and behavior of the CustomerController class and its methods.
// async methods are used to perform asynchronous operations, allowing the application to handle multiple requests concurrently without blocking the execution of other tasks. In this case, the methods in the CustomerController class are not asynchronous, but they could be modified to be asynchronous if needed.
// await is used to asynchronously wait for the completion of a task or operation. In this case, the methods in the CustomerController class are not asynchronous, so await is not used. However, if the methods were modified to be asynchronous, await could be used to wait for the completion of those tasks before proceeding with the execution of the code.