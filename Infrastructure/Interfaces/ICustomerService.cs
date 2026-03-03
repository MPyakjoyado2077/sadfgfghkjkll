using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ICustomerService
{
    Task CreateCustomerAsync(Customer customer);
    Task<List<Customer>> GetAllCustomerAsync();
    Task<Customer> GetByIdCustomerAsync(int id);
    Task DeleteCustomerAsync(int id);
    Task<int> UpdateCustomerAsync(Customer customer);
}
