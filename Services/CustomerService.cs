using CustomersApi.Data;
using CustomersApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace CustomersApi.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;

        public CustomerService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Customer> CreateAsync(Customer customer)
        {
            _context.Customers.Add(customer);

            await _context.SaveChangesAsync();

            return customer;
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            return await _context.Customers.ToListAsync();
        }

        public async Task<Customer> GetByIdAsync(long id)
        {
            return await _context.Customers.FindAsync(id);
        }

        public async Task<Customer> UpdateAsync(long id, Customer customer)
        {
            Customer existingCustomer = await _context.Customers.FindAsync(id);

            if (existingCustomer is null) return null;

            existingCustomer.FirstName = customer.FirstName;
            existingCustomer.LastName = customer.LastName;
            existingCustomer.Email = customer.Email;
            existingCustomer.Phone = customer.Phone;

            await _context.SaveChangesAsync();
            return existingCustomer;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            Customer customer = await _context.Customers.FindAsync(id);

            if (customer is null) return false;

            _context.Customers.Remove(customer); 
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
