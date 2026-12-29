using System.ComponentModel.DataAnnotations;
using CloudFlow.Domain;
using Microsoft.EntityFrameworkCore;

namespace CloudFlow.Application;

public record ProductDto(int Id, string Name, decimal Price, int Stock);
public record CreateOrderItem([Range(1, int.MaxValue)] int ProductId, [Range(1, 100)] int Quantity);
public record CreateOrderRequest(
    [Required, EmailAddress, StringLength(256)] string CustomerEmail,
    [Required, MinLength(1), MaxLength(50)] List<CreateOrderItem> Items);
public record OrderItemDto(int ProductId, int Quantity, decimal UnitPrice);
public record OrderDto(Guid Id, string CustomerEmail, DateTime CreatedUtc, string Status, decimal Total, List<OrderItemDto> Items);
public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalCount);

public interface IAppDbContext
{
    DbSet<Product> Products { get; }
    DbSet<Order> Orders { get; }
    DbSet<IntegrationLog> IntegrationLogs { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
