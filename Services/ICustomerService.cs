using CustomersApi.Entities;

namespace CustomersApi.Services
{
    public interface ICustomerService
    {
        Task<Customer> CreateAsync(Customer customer);

        Task<List<Customer>> GetAllAsync();

        Task<Customer> GetByIdAsync(long id);

        Task<Customer> UpdateAsync(long id, Customer customer);

        Task<bool> DeleteAsync(long id); 

    }
}
