using Lab08_PaulDelgado.Models;
using Lab08_PaulDelgado.DTO;
using Lab08_PaulDelgado.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Lab08_PaulDelgado.Repositories.Implementations;

public class OrderRepository : IOrderRepository
{
    private readonly LabDbContext _context;

    public OrderRepository(LabDbContext context)
    {
        _context = context;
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

    public async Task<List<Order>> Ej6()
    {
        return await _context.Orders
            .Where(o => o.Orderdate > new DateTime(2025, 5, 1))
            .ToListAsync();
    }

    public async Task<List<ProductOrderDTO>> Ej10()
    {
        return await (
            from od in _context.Orderdetails
            join o in _context.Orders on od.Orderid equals o.Orderid
            join p in _context.Products on od.Productid equals p.Productid
            select new ProductOrderDTO
            {
                OrderId = o.Orderid,
                Name = p.Name,
                Quantity = od.Quantity,
                OrderDate = o.Orderdate
            }
        ).ToListAsync();
    }
}