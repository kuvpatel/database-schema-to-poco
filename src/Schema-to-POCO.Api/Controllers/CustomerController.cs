using Microsoft.AspNetCore.Mvc;
using Schema_to_POCO.Application.Interfaces;
using Schema_to_POCO.Application.DTOs;


namespace Schema_to_POCO.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _service;

        public CustomersController(ICustomerService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetCustomersAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var customer = await _service.GetCustomerAsync(id);

            if (customer == null)
                return NotFound();

            return Ok(customer);
        }

        [HttpPost]
        public async Task<IActionResult> Post(CustomerRequest customer)
        {
            var created = await _service.CreateCustomerAsync(customer);

            return CreatedAtAction(
                nameof(Get),
                new { id = created.Id },
                created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, CustomerRequest customer)
        {
            if (id != customer.Id)
                return BadRequest();

            await _service.UpdateCustomerAsync(customer);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteCustomerAsync(id);

            return NoContent();
        }
    }
}
