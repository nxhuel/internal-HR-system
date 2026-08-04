using CustomersApi.DTOs;

namespace CustomersApi.Services
{
    public interface ICustomerService
    {
        Task<CustomerResponse> CreateCustomer(CustomerRequest customerReq);

        Task<List<CustomerResponse>> GetAllCustomers();

        Task<CustomerResponse> GetCustomerById(long id);

        Task<CustomerResponse> UpdateCustomerById(long id, CustomerRequest customerReq);

        Task<bool> DeleteCustomerById(long id); 

    }
}
