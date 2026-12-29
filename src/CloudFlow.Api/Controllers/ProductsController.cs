using CloudFlow.Application;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CloudFlow.Api.Controllers;

[ApiController, Route("api/products")]
public class ProductsController(IAppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<ProductDto>> List(CancellationToken ct)
    {
        var products = await db.Products.Where(p => p.Active).OrderBy(p => p.Name)
            .Select(p => new ProductDto(p.Id, p.Name, p.Price, p.Stock))
            .ToListAsync(ct);

        return products;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> Get(int id, CancellationToken ct)
    {
        var p = await db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && x.Active, ct);
        return p is null ? NotFound() : new ProductDto(p.Id, p.Name, p.Price, p.Stock);
    }
}
