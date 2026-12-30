using CloudFlow.Application;
using Microsoft.AspNetCore.Mvc;

namespace CloudFlow.Api.Controllers;

[ApiController, Route("api/orders")]
public class OrdersController(IOrderService orders) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderRequest request, CancellationToken ct)
    {
        var (order, error) = await orders.CreateAsync(request, HttpContext.TraceIdentifier, ct);
        if (order is null)
            return Problem(detail: error, statusCode: StatusCodes.Status400BadRequest);

        var createResult = CreatedAtAction(nameof(Get), new { id = order.Id }, order);

        return createResult;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderDto>> Get(Guid id, CancellationToken ct)
    {
        var order = await orders.GetAsync(id, ct);

        if (order is null)
            return NotFound();

        return order;
    }

    [HttpGet]
    public Task<PagedResult<OrderDto>> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        return orders.ListAsync(page, pageSize, ct);
    }

}
