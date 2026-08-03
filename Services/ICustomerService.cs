using CustomersApi.DTOs;
using CustomersApi.Entities;

namespace CustomersApi.Services
{
    public interface ICustomerService
    {
        Task<CustomerResponse> Createcustomer(CustomerRequest customerReq);

        Task<List<CustomerResponse>> GetAllCustomers();

        Task<CustomerResponse> GetCustomerById(long id);

        Task<CustomerResponse> UpdateCustomerById(long id, CustomerRequest customerReq);

        Task<bool> DeleteCustomerById(long id); 

    }
}
