using CustomersApi.Data;
using CustomersApi.DTOs;
using CustomersApi.Entities;
using CustomersApi.Exceptions;
using CustomersApi.Mappers;
using Microsoft.EntityFrameworkCore;

namespace CustomersApi.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<CustomerService> _logger;


        public CustomerService(AppDbContext context, ILogger<CustomerService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // bussiness logic
        private static bool IsValidInstitutionalEmail(string email)
        {
            return email.EndsWith("@bue.edu.ar", StringComparison.OrdinalIgnoreCase);
        }

        // crud
        public async Task<CustomerResponse> CreateCustomer(CustomerRequest customerReq)
        {
            // bussiness logic
            if (!IsValidInstitutionalEmail(customerReq.Email))
            {
                throw new BadRequestException(
                    "Only email addresses from the @bue.edu.ar domain are allowed.");
            }

            // save customer
            Customer customer = CustomerMapper.ToEntity(customerReq);

            _logger.LogInformation(
                "Creating customer with email {Email}",
                customerReq.Email);

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return CustomerMapper.ToResponse(customer);
        }

        public async Task<List<CustomerResponse>> GetAllCustomers()
        {
            List<Customer> customers = await _context.Customers.ToListAsync();
            
            return CustomerMapper.ToListResponse(customers);
        }

        public async Task<CustomerResponse> GetCustomerById(long id)
        {
            Customer? customer = await _context.Customers.FindAsync(id);

            if (customer is null) throw new NotFoundException($"Customer with id {id} was not found.");

            return CustomerMapper.ToResponse(customer);
        }

        public async Task<CustomerResponse> UpdateCustomerById(long id, CustomerRequest customerReq)
        {
            // bussiness logic
            if (!IsValidInstitutionalEmail(customerReq.Email))
            {
                throw new BadRequestException(
                    "Only email addresses from the @bue.edu.ar domain are allowed.");
            }

            Customer? existingCustomer = await _context.Customers.FindAsync(id);

            if (existingCustomer is null) throw new NotFoundException($"Customer with id {id} was not found.");

            CustomerMapper.UpdateEntity(existingCustomer, customerReq);

            await _context.SaveChangesAsync();
            return CustomerMapper.ToResponse(existingCustomer);
        }

        public async Task<bool> DeleteCustomerById(long id)
        {
            Customer? customer = await _context.Customers.FindAsync(id);

            if (customer is null) throw new NotFoundException($"Customer with id {id} was not found.");

            _context.Customers.Remove(customer); 
            await _context.SaveChangesAsync();

            return true;
        }

    }
}
