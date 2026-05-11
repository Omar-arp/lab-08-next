using Lab08_PaulDelgado.Models;
using Lab08_PaulDelgado.DTO;
using Lab08_PaulDelgado.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Lab08_PaulDelgado.Repositories.Implementations;

public class ProductRepository : IProductRepository
{
    private readonly LabDbContext _context;

    public ProductRepository(LabDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> Ej2()
    {
        return await _context.Products
            .AsNoTracking()
            .Where(p => p.Price > 20)
            .ToListAsync();
    }

    public async Task<Product?> Ej5()
    {
        return await _context.Products
            .OrderByDescending(p => p.Price)
            .FirstOrDefaultAsync();
    }

    public async Task<decimal> Ej7()
    {
        return await _context.Products.AverageAsync(p => p.Price);
    }

    public async Task<List<Product>> Ej8()
    {
        return await _context.Products
            .Where(p => string.IsNullOrEmpty(p.Description))
            .ToListAsync();
    }

    public async Task<List<ProductTotalDTO>> Ej11()
    {
        return await (
            from od in _context.Orderdetails
            group od by od.Productid into g
            select new ProductTotalDTO
            {
                Productid = g.Key,
                Total = g.Sum(x => x.Quantity)
            }
        ).ToListAsync();
    }
}