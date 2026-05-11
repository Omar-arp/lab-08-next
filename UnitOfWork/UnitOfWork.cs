using Lab08_PaulDelgado.Repositories.Interfaces;
namespace Lab08_PaulDelgado.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    public IClientRepository Clients { get; }
    public IProductRepository Products { get; }
    public IOrderRepository Orders { get; }

    public UnitOfWork(
        IClientRepository clients,
        IProductRepository products,
        IOrderRepository orders)
    {
        Clients = clients;
        Products = products;
        Orders = orders;
    }
}