using Microsoft.AspNetCore.Mvc;
using Schema_to_POCO.Application.DTOs.Orders;
using Schema_to_POCO.Application.Interfaces;

namespace Schema_to_POCO.Api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderResponse>>> GetAll(CancellationToken cancellationToken)
        {
            var orders = await _orderService.GetAllAsync(cancellationToken);
            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderRequest>> GetById(int id, CancellationToken cancellationToken)
        {
            var order = await _orderService.GetByIdAsync(id, cancellationToken);

            if (order == null)
                return NotFound();

            return Ok(order);
        }

        [HttpGet("customer/{customerId:int}")]
        public async Task<ActionResult<IEnumerable<OrderRequest>>> GetByCustomer(int customerId, CancellationToken cancellationToken)
        {
            var orders = await _orderService.GetByCustomerAsync(
                customerId,
                cancellationToken);

            return Ok(orders);
        }

        [HttpPost]
        public async Task<ActionResult<OrderRequest>> Create([FromBody] OrderRequest order, CancellationToken cancellationToken)
        {
            var createdOrder =
                await _orderService.CreateAsync(order, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdOrder.OrderId },
                createdOrder);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] OrderRequest request, CancellationToken cancellationToken)
        {
            await _orderService.UpdateAsync(
                id,
                request,
                cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _orderService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
