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

        // valida y normaliza la paginación: rechaza páginas/sizes inválidos y limita el tamaño máx
        private static (int Page, int PageSize) NormalizePagination(int page, int pageSize)
        {
            if (page < 1)
                throw new BadRequestException("Page must be at least 1.");

            if (pageSize < 1)
                throw new BadRequestException("Page size must be at least 1.");

            return (page, Math.Min(pageSize, 100));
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

        //public async Task<List<CustomerResponse>> GetAllCustomers()
        //{
        //    List<Customer> customers = await _context.Customers.ToListAsync();
            
        //    return CustomerMapper.ToListResponse(customers);
        //}

        public async Task<PaginationResult<CustomerResponse>> GetAllCustomers(int page, int pageSize)
        {
            (page, pageSize) = NormalizePagination(page, pageSize);

            int totalItems = await _context.Customers.CountAsync();

            List<Customer> customers = await _context.Customers
                .OrderBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginationResult<CustomerResponse>
            {
                Items = CustomerMapper.ToListResponse(customers),
                TotalItems = totalItems,
                PageNumber = page,
                PageSize = pageSize
            };
        }

        public async Task<CustomerResponse> GetCustomerById(long id)
        {
            Customer? customer = await _context.Customers.FindAsync(id);

            if (customer is null) throw new NotFoundException($"Customer with id {id} was not found.");

            return CustomerMapper.ToResponse(customer);
        }

        //public async Task<List<CustomerResponse>> SearchCustomers(string? firstName, string? lastName)
        //{
        //    if (string.IsNullOrWhiteSpace(firstName) && string.IsNullOrWhiteSpace(lastName))
        //        throw new BadRequestException("Provide at least a first name or a last name to search.");

        //    // consultas sql
        //    var query = _context.Customers.AsQueryable();

        //    if (!string.IsNullOrWhiteSpace(firstName))
        //        query = query.Where(c => c.FirstName.Contains(firstName));

        //    if (!string.IsNullOrWhiteSpace(lastName))
        //        query = query.Where(c => c.LastName.Contains(lastName));

        //    // listado de resultados
        //    List<Customer> customers = await query.ToListAsync();

        //    return CustomerMapper.ToListResponse(customers);
        //}

        public async Task<PaginationResult<CustomerResponse>> SearchCustomers(
            string? firstName, string? lastName, int page, int pageSize)
        {
            if (string.IsNullOrWhiteSpace(firstName) && string.IsNullOrWhiteSpace(lastName))
                throw new BadRequestException("Provide at least a first name or a last name to search.");

            (page, pageSize) = NormalizePagination(page, pageSize);

            var query = _context.Customers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(firstName))
                query = query.Where(c => c.FirstName.Contains(firstName));

            if (!string.IsNullOrWhiteSpace(lastName))
                query = query.Where(c => c.LastName.Contains(lastName));

            int totalItems = await query.CountAsync();

            List<Customer> customers = await query
                .OrderBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginationResult<CustomerResponse>
            {
                Items = CustomerMapper.ToListResponse(customers),
                TotalItems = totalItems,
                PageNumber = page,
                PageSize = pageSize
            };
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

            // save customer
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
