namespace CustomerOrder.Repositories;
using CustomerOrder.Entities;
using CustomerOrderAPI.Helpers;

public class CustomerRepository: ICustomerRepository
{
    string filePath = @"D:\TAP\DotNet\CustomerOrder\CustomerOrderAPI\Data\Customers.json";

    public CustomerRepository()
    {
        Console.WriteLine("CustomerRepository instance created");
    }
    
    public List<Customer> GetAll()
    {
        Console.WriteLine("GetAllCustomers invoked");
        List<Customer> AllCustomers = PersistManager.Load(filePath);
        return AllCustomers;
    }

    public Customer GetCustomerById(int id)
    {
        List<Customer> allCustomers = GetAll();
        Customer theCustomer = null;

        for(int i=0; i<allCustomers.Count; i++)
        {
            if(allCustomers[i].Id == id)
            {
                theCustomer = allCustomers[i];
                return theCustomer;
            }
        }
         return theCustomer;
    }

    public bool AddCustomer(Customer thecustomer)
    {
        bool status = false;
        List<Customer> AllCustomers = GetAll();
        AllCustomers.Add(thecustomer);
        PersistManager.Dump(filePath, AllCustomers);
        status = true;
        return status;
    }

    public bool UpdateCustomer(Customer customer)
    {
        bool status = false;
        List<Customer> allCustomers = GetAll();
        foreach(Customer existingCustomer in allCustomers)
        {
            if(existingCustomer.Id == customer.Id)
            {
                allCustomers[allCustomers.IndexOf(existingCustomer)] = customer;
            //IndexOf(existingCustomer) – Finds the position (index) of the existing customer in the list. 
            //allCustomers[index] – Accesses that position in the list.
            //= customer – Replaces the old customer with the new customer.

                PersistManager.Dump(filePath, allCustomers);
                status = true;
                break;
            }
        }
        if(status)
        {
            PersistManager.Dump(filePath, allCustomers);
        }
        return status;
    }
   

    public bool DeleteCustomer(int id)
    {
        bool status = false;
        List<Customer> allCustomers = GetAll();
        foreach(Customer existingCustomer in allCustomers)
        {
            if(existingCustomer.Id == id)
            {
                allCustomers.Remove(existingCustomer);
                PersistManager.Dump(filePath, allCustomers);
                status = true;
                break;
            }
        }
        return status;
    }
    
    
}
