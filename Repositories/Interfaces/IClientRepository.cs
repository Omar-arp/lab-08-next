using Lab08_PaulDelgado.Models;
using Lab08_PaulDelgado.DTO;
namespace Lab08_PaulDelgado.Repositories.Interfaces;

public interface IClientRepository
{
    Task<List<Client>> Ej1();
    Task<List<OrderClientDTO>> Ej9();
    Task<List<ClientOrderCountDTO>> Ej12();
}