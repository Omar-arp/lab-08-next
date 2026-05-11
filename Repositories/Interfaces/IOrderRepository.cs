using Lab08_PaulDelgado.Models;
using Lab08_PaulDelgado.DTO;
namespace Lab08_PaulDelgado.Repositories.Interfaces;

public interface IOrderRepository
{
    Task<List<object>> Ej3(int id);
    Task<int> Ej4(int id);
    Task<List<Order>> Ej6();
    Task<List<ProductOrderDTO>> Ej10();
}