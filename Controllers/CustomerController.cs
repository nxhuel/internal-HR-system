using CustomersApi.DTOs;
using CustomersApi.Entities;
using CustomersApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomersApi.Controllers
{
    [ApiController]
    [Route("api/v1/customer")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpPost]
        public async Task<ActionResult<CustomerResponse>> SaveCustomer([FromBody] CustomerRequest customerRequest)
        {
            CustomerResponse createdCustomer = await _customerService.CreateCustomer(customerRequest);

            return CreatedAtAction(
                nameof(FindCustomerById),
                new { id = createdCustomer.Id },
                createdCustomer
                );
        }

        //[HttpGet]
        //public async Task<ActionResult<List<CustomerResponse>>> FindAllCustomers()
        //{
        //    List<CustomerResponse> customers = await _customerService.GetAllCustomers();

        //    return Ok(customers);
        //}

        [HttpGet]
        public async Task<ActionResult<PaginationResult<CustomerResponse>>> FindAllCustomers([FromQuery] int page, [FromQuery] int pageSize)
        {
            PaginationResult<CustomerResponse> customers = await _customerService.GetAllCustomers(page, pageSize);
            return Ok(customers);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<CustomerResponse>> FindCustomerById(long id)
        {
            CustomerResponse customerFound = await _customerService.GetCustomerById(id);

            return Ok(customerFound);
        }

        //[HttpGet("search")]
        //public async Task<ActionResult<List<CustomerResponse>>> SearchCustomers(
        //    [FromQuery] string? firstName,
        //    [FromQuery] string? lastName)
        //{
        //    List<CustomerResponse> customers = await _customerService.SearchCustomers(firstName, lastName);

        //    return Ok(customers);
        //}

        [HttpGet("search")]
        public async Task<ActionResult<PaginationResult<CustomerResponse>>> SearchCustomers(
            [FromQuery] string? firstName,
            [FromQuery] string? lastName,
            [FromQuery] int page, [FromQuery] int pageSize)
        {
            PaginationResult<CustomerResponse> customers = await _customerService.SearchCustomers(firstName, lastName, page, pageSize);
            return Ok(customers);
        }

        [HttpPut("{id:long}")]
        public async Task<ActionResult<Customer>> UpdateCustomerById(long id, CustomerRequest customerReq)
        {
            CustomerResponse updatedCustomer = await _customerService.UpdateCustomerById(id, customerReq);

            return Ok(updatedCustomer);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteCustomerById(long id)
        {
            bool deleted = await _customerService.DeleteCustomerById(id);

            return NoContent();
        }
    }
}
