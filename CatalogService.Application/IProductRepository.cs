using CatalogService.Domain;

namespace CatalogService.Application
{
    public interface IProductRepository
    {
        Task<Product?> GetAsync(int id);
        Task<List<Product>> ListAsync(int? categoryId, int skip, int take);
        Task<int> CountAsync(int? categoryId);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task<bool> DeleteAsync(int id);
    }

}
