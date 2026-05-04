using Lab08_PaulDelgado.Models;

namespace Lab08_PaulDelgado.Repositories.Interfaces;

public interface ILinqRepository
{
    Task<List<Client>> Ej1();
    Task<List<Product>> Ej2();
    Task<List<object>> Ej3(int id);
    Task<int> Ej4(int id);
    Task<Product?> Ej5();
    Task<List<Order>> Ej6();
    Task<decimal> Ej7();
    Task<List<Product>> Ej8();
    Task<List<object>> Ej9();
    Task<List<object>> Ej10();
    Task<List<object>> Ej11();
    Task<List<object>> Ej12();
}