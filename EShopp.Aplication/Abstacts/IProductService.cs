using EShopp.Domain.Entities;

public interface IProductService
{
    Task AddProductAsync(Product product);
    Task RemoveProductAsync(int id);
    Task UpdateProductAsync(Product product);
    Task<IEnumerable<Product>> GetAllProductsAsync();
    Task<Product> GetProductByIdAsync(int id);
}
