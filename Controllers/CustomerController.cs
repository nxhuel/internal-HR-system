using CustomersApi.Entities;
using CustomersApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomersApi.Controllers
{
    [ApiController]
    [Route("api/v1/customer")]
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpPost]
        public async Task<ActionResult<Customer>> SaveCustomer(Customer customer)
        {
            Customer createdCustomer = await _customerService.CreateAsync(customer);

            return CreatedAtAction(
                nameof(FindCustomerById),
                new { id = createdCustomer.Id },
                createdCustomer
                );
        }

        [HttpGet]
        public async Task<ActionResult<List<Customer>>> FindAllCustomers()
        {
            List<Customer> customers = await _customerService.GetAllAsync();

            return Ok(customers);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<Customer>> FindCustomerById(long id)
        {
            Customer customerFound = await _customerService.GetByIdAsync(id);

            if (customerFound is null) return NotFound();

            return Ok(customerFound);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Customer>> UpdateCustomerById(int id, Customer customer)
        {
            var updatedCustomer = await _customerService.UpdateAsync(id, customer);

            if (updatedCustomer is null) return NotFound();

            return Ok(updatedCustomer);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCustomerById(int id)
        {
            var deleted = await _customerService.DeleteAsync(id);

            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
