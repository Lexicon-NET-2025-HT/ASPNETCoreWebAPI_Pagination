using ASPNETCoreWebAPI_PaginationFilteringSearch.Entities;

namespace ASPNETCoreWebAPI_PaginationFilteringSearch.Persistance;

public interface IProductRepository
{
    Task AddAsync(Product product);
    Task AddRangeAsync(IEnumerable<Product> product);
    Task<IEnumerable<Product>> GetAllAsync(int page, int pageSize);
    Task<Product?> GetByIdAsync(int id);
}
