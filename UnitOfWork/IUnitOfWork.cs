using Lab08_PaulDelgado.Repositories.Interfaces;

namespace Lab08_PaulDelgado.UnitOfWork;

public interface IUnitOfWork
{
    IClientRepository Clients { get; }
    IProductRepository Products { get; }
    IOrderRepository Orders { get; }
}