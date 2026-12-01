namespace CustomerOrder.Repositories;
using CustomerOrder.Entities;
using CustomerOrderAPI.Helpers;

public interface ICustomerRepository
{
    List<Customer> GetAll();
    Customer GetCustomerById(int id);
    bool AddCustomer(Customer customer);
    bool UpdateCustomer(Customer customer);
    bool DeleteCustomer(int id);
}