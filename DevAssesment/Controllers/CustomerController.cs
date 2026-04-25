using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Application.Interfaces;

namespace DevAssesment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService customerService;
        private readonly ILogger<CustomerController> logger;

        public CustomerController(ICustomerService _customerService, ILogger<CustomerController> _logger)
        {
            customerService = _customerService;
            logger = _logger;
        }

        [HttpPost]
        public async Task<ActionResult<CustomerDTO>> Create([FromBody] CreateCustomerDTO dto)
        {
            try
            {
                var customer = await customerService.CreateCustomerAsync(dto);
                logger.LogInformation("Customer created with ID {Id}", customer.Id);
                return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CustomerDTO>> GetById(Guid id)
        {
            var customer = await customerService.GetCustomerByIdAsync(id);
            return customer is null ? NotFound() : Ok(customer);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDTO>>> GetAll()
        {
            var customers = await customerService.GetAllCustomersAsync();
            return Ok(customers);
        }
    }
}
