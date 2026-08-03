using CustomersApi.DTOs;
using CustomersApi.Entities;

namespace CustomersApi.Mappers
{
    public class CustomerMapper
    {
        // response to entity
        public static Customer ToEntity(CustomerRequest customerReq)
        {
            return new Customer
            {
                FirstName = customerReq.FirstName,
                LastName = customerReq.LastName,
                Email = customerReq.Email,
                Phone = customerReq.Phone
            };
        }

        // entity to response
        public static CustomerResponse ToResponse(Customer customer)
        {
            return new CustomerResponse
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                Phone = customer.Phone,
                CreatedAt = customer.CreatedAt
            };
        }

        // entities to responses list
        public static List<CustomerResponse> ToListResponse(List<Customer> customers)
        {
            return customers.Select(ToResponse).ToList();
        }

        // update request to entity
        public static void UpdateEntity(Customer customer, CustomerRequest request)
        {
            customer.FirstName = request.FirstName;
            customer.LastName = request.LastName;
            customer.Email = request.Email;
            customer.Phone = request.Phone;
        }
    }
}
