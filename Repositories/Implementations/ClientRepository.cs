using Lab08_PaulDelgado.Models;
using Lab08_PaulDelgado.DTO;
using Lab08_PaulDelgado.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Lab08_PaulDelgado.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly LabDbContext _context;

    public ClientRepository(LabDbContext context)
    {
        _context = context;
    }

    public async Task<List<Client>> Ej1()
    {
        return await _context.Clients
            .AsNoTracking()
            .Where(c => c.Name.StartsWith("Juan"))
            .ToListAsync();
    }

    public async Task<List<OrderClientDTO>> Ej9()
    {
        return await (
            from o in _context.Orders
            join c in _context.Clients on o.Clientid equals c.Clientid
            select new OrderClientDTO
            {
                OrderId = o.Orderid,
                Cliente = c.Name,
                OrderDate = o.Orderdate
            }
        ).ToListAsync();
    }

    public async Task<List<ClientOrderCountDTO>> Ej12()
    {
        return await (
            from o in _context.Orders
            group o by o.Clientid into g
            select new ClientOrderCountDTO
            {
                Clientid = g.Key,
                TotalPedidos = g.Count()
            }
        ).ToListAsync();
    }
}