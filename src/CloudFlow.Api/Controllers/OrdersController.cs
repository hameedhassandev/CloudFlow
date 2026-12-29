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
        return order is null
            ? Problem(detail: error, statusCode: StatusCodes.Status400BadRequest)
            : CreatedAtAction(nameof(Get), new { id = order.Id }, order);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderDto>> Get(Guid id, CancellationToken ct)
    {
        var order = await orders.GetAsync(id, ct);
        return order is null ? NotFound() : order;
    }

    [HttpGet]
    public Task<PagedResult<OrderDto>> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default) =>
        orders.ListAsync(page, pageSize, ct);
}
