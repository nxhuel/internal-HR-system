using CustomersApi.DTOs;
using CustomersApi.Entities;
using CustomersApi.Mappers;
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
        public async Task<ActionResult<CustomerResponse>> SaveCustomer([FromBody] CustomerRequest customerRequest)
        {
            CustomerResponse createdCustomer = await _customerService.Createcustomer(customerRequest);

            return CreatedAtAction(
                nameof(FindCustomerById),
                new { id = createdCustomer.Id },
                createdCustomer
                );
        }

        [HttpGet]
        public async Task<ActionResult<List<CustomerResponse>>> FindAllCustomers()
        {
            List<CustomerResponse> customers = await _customerService.GetAllCustomers();

            return Ok(customers);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<CustomerResponse>> FindCustomerById(long id)
        {
            CustomerResponse customerFound = await _customerService.GetCustomerById(id);

            return Ok(customerFound);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Customer>> UpdateCustomerById(int id, CustomerRequest customerReq)
        {
            CustomerResponse updatedCustomer = await _customerService.UpdateCustomerById(id, customerReq);

            return Ok(updatedCustomer);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCustomerById(int id)
        {
            bool deleted = await _customerService.DeleteCustomerById(id);

            return NoContent();
        }
    }
}
