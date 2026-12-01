namespace CustomerOrder.Services;
using CustomerOrder.Entities;
using CustomerOrder.Repositories;

public interface ICustomerService
{
    List<Customer> GetAll();
    Customer GetCustomerById(int id);
    bool AddCustomer(Customer customer);
    bool UpdateCustomer(Customer customer);
    bool DeleteCustomer(int id);
}