using ASPNETCoreWebAPI_PaginationFilteringSearch.Entities;
using ASPNETCoreWebAPI_PaginationFilteringSearch.Persistance;
using Microsoft.EntityFrameworkCore;

namespace ASPNETCoreWebAPI_Pagination.Persistance;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _applicationDbContext;

    public ProductRepository(ApplicationDbContext applicationDbContext)
    {
        _applicationDbContext = applicationDbContext;
    }

    public async Task<IEnumerable<Product>> GetAllAsync(int page, int pageSize)
   =>   await _applicationDbContext.Products
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    /*
SELECT [p].[Id], [p].[Name], [p].[Price], ...
FROM [Products] AS [p]
ORDER BY [p].[Id]
OFFSET @__p_0 ROWS FETCH NEXT @__p_1 ROWS ONLY;
     */

    public async Task<Product?> GetByIdAsync(int id)
        => await _applicationDbContext.Products.FindAsync(id);

    public async Task AddAsync(Product product)
    {
        await _applicationDbContext.Products.AddAsync(product);
    }

    public async Task AddRangeAsync(IEnumerable<Product> products)
      => await _applicationDbContext.Products.AddRangeAsync(products);
}
