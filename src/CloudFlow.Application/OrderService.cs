using CloudFlow.Domain;
using Microsoft.EntityFrameworkCore;

namespace CloudFlow.Application;

public interface IOrderService
{
    Task<(OrderDto? Order, string? Error)> CreateAsync(CreateOrderRequest request, string correlationId, CancellationToken ct);
    Task<OrderDto?> GetAsync(Guid id, CancellationToken ct);
    Task<PagedResult<OrderDto>> ListAsync(int page, int pageSize, CancellationToken ct);
}

public class OrderService(IAppDbContext db) : IOrderService
{
    public async Task<(OrderDto? Order, string? Error)> CreateAsync(CreateOrderRequest request, string correlationId, CancellationToken ct)
    {
        // Merge repeated product lines so the stock check sees the full quantity
        var lines = request.Items.GroupBy(i => i.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(i => i.Quantity) }).ToList();
        var ids = lines.Select(l => l.ProductId).ToList();
        var products = await db.Products.Where(p => ids.Contains(p.Id) && p.Active).ToDictionaryAsync(p => p.Id, ct);

        var order = new Order { CustomerEmail = request.CustomerEmail.Trim() };
        foreach (var line in lines)
        {
            if (!products.TryGetValue(line.ProductId, out var product))
                return (null, $"Product {line.ProductId} is not available.");

            if (product.Stock < line.Quantity)
                return (null, $"Not enough stock for {product.Name}.");

            order.Items.Add(new OrderItem { ProductId = product.Id, Quantity = line.Quantity, UnitPrice = product.Price });
        }
        order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        db.Orders.Add(order);
        db.IntegrationLogs.Add(new IntegrationLog { OrderId = order.Id, CorrelationId = correlationId, Status = "OrderAccepted" });
        await db.SaveChangesAsync(ct); // one SaveChanges = one transaction
        return (ToDto(order), null);
    }

    public async Task<OrderDto?> GetAsync(Guid id, CancellationToken ct)
    {
        var order = await db.Orders.AsNoTracking().Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, ct);

        return order is null ? null : ToDto(order);
    }

    public async Task<PagedResult<OrderDto>> ListAsync(int page, int pageSize, CancellationToken ct)
    {
        page = Math.Clamp(page, 1, 100_000);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var total = await db.Orders.CountAsync(ct);

        var orders = await db.Orders.AsNoTracking().Include(o => o.Items)
            .OrderByDescending(o => o.CreatedUtc).ThenBy(o => o.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return new(orders.Select(ToDto).ToList(), page, pageSize, total);
    }

    private static OrderDto ToDto(Order o)
    {
        return new(o.Id, o.CustomerEmail, o.CreatedUtc, o.Status.ToString(), o.Total,
        o.Items.Select(i => new OrderItemDto(i.ProductId, i.Quantity, i.UnitPrice)).ToList());
    }
}
