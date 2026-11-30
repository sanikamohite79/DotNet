namespace CustomerOrder.Services;
using CustomerOrder.Entities;
using CustomerOrder.Repositories;

public class CustomerService : ICustomerService
{
private  ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        this._customerRepository = customerRepository;
    }

    public bool DeleteCustomer(int id)
    {
        return _customerRepository.DeleteCustomer(id);
    }

    public List<Customer> GetAll()
    {
        return _customerRepository.GetAll();
    }

    public Customer GetCustomerById(int id)
    {
        Customer customer = new Customer();
        customer = this._customerRepository.GetCustomerById(id);
        return customer;
    }

    public bool AddCustomer(Customer customer)
    {
        bool status = this._customerRepository.AddCustomer(customer);
        return status;
    }

    public bool UpdateCustomer(Customer customer)
    {
        bool status = this._customerRepository.UpdateCustomer(customer);
        return status;
    }
}