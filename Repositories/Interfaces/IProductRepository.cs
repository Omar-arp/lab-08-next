using Lab08_PaulDelgado.Models;
using Lab08_PaulDelgado.DTO;
namespace Lab08_PaulDelgado.Repositories.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> Ej2();
    Task<Product?> Ej5();
    Task<decimal> Ej7();
    Task<List<Product>> Ej8();
    Task<List<ProductTotalDTO>> Ej11();
}