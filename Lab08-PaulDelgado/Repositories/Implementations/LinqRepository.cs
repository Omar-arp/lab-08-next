using Lab08_PaulDelgado.Models;
using Lab08_PaulDelgado.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lab08_PaulDelgado.Repositories.Implementations;

public class LinqRepository : ILinqRepository
{
    private readonly LabDbContext _context;

    public LinqRepository(LabDbContext context)
    {
        _context = context;
    }

    public async Task<List<Client>> Ej1()
    {
        return await _context.Clients
            .Where(c => c.Name.StartsWith("Juan"))
            .ToListAsync();
    }

    public async Task<List<Product>> Ej2()
    {
        return await _context.Products
            .Where(p => p.Price > 20)
            .ToListAsync();
    }

    public async Task<List<object>> Ej3(int id)
    {
        return await _context.Orderdetails
            .Where(od => od.Orderid == id)
            .Select(od => new
            {
                od.Productid,
                od.Quantity
            })
            .ToListAsync<object>();
    }

    public async Task<int> Ej4(int id)
    {
        return await _context.Orderdetails
            .Where(od => od.Orderid == id)
            .SumAsync(od => od.Quantity);
    }

    public async Task<Product?> Ej5()
    {
        return await _context.Products
            .OrderByDescending(p => p.Price)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Order>> Ej6()
    {
        return await _context.Orders
            .Where(o => o.Orderdate > new DateTime(2025, 5, 1))
            .ToListAsync();
    }

    public async Task<decimal> Ej7()
    {
        return await _context.Products
            .AverageAsync(p => p.Price);
    }

    public async Task<List<Product>> Ej8()
    {
        return await _context.Products
            .Where(p => p.Description == null || p.Description == "")
            .ToListAsync();
    }

    public async Task<List<object>> Ej9()
    {
        return await (
            from o in _context.Orders
            join c in _context.Clients on o.Clientid equals c.Clientid
            select new
            {
                o.Orderid,
                Cliente = c.Name,
                o.Orderdate
            }
        ).ToListAsync<object>();
    }

    public async Task<List<object>> Ej10()
    {
        return await (
            from od in _context.Orderdetails
            join o in _context.Orders on od.Orderid equals o.Orderid
            join p in _context.Products on od.Productid equals p.Productid
            select new
            {
                o.Orderid,
                p.Name,
                od.Quantity,
                o.Orderdate
            }
        ).ToListAsync<object>();
    }

    public async Task<List<object>> Ej11()
    {
        return await (
            from od in _context.Orderdetails
            group od by od.Productid into g
            select new
            {
                Productid = g.Key,
                Total = g.Sum(x => x.Quantity)
            }
        ).ToListAsync<object>();
    }

    public async Task<List<object>> Ej12()
    {
        return await (
            from o in _context.Orders
            group o by o.Clientid into g
            select new
            {
                Clientid = g.Key,
                TotalPedidos = g.Count()
            }
        ).ToListAsync<object>();
    }
}