using CustomersApi.DTOs;

namespace CustomersApi.Services
{
    public interface ICustomerService
    {
        Task<CustomerResponse> CreateCustomer(CustomerRequest customerReq);

        // Task<List<CustomerResponse>> GetAllCustomers();

        Task<PaginationResult<CustomerResponse>> GetAllCustomers(int page, int pageSize);

        Task<CustomerResponse> GetCustomerById(long id);

        // Task<List<CustomerResponse>> SearchCustomers(string? firstName, string? lastName);

        Task<PaginationResult<CustomerResponse>> SearchCustomers(string? firstName, string? lastName, int page, int pageSize);

        Task<CustomerResponse> UpdateCustomerById(long id, CustomerRequest customerReq);

        Task<bool> DeleteCustomerById(long id); 

    }
}
