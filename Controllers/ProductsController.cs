using ASPNETCoreWebAPI_Pagination.Dtos.Products;
using ASPNETCoreWebAPI_Pagination.Services;
using ASPNETCoreWebAPI_PaginationFilteringSearch.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace ASPNETCoreWebAPI_Pagination.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;
    private readonly IMapper _mapper;

    public ProductsController(
      ProductService productService,
      IMapper mapper)
    {
        _productService = productService;
        _mapper = mapper;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);

        if (product is null) return NotFound(); // 404 Not Found

        // Projection
        // Mappa Product -> ProductDto
        var response = _mapper.Map<ProductDto>(product);

        return Ok(response);
    }


    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page, [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        // Hämta alla producter från databasen
        var products = await _productService.GetProductsAsync(page, pageSize);

        var totalCount = products.Count();

        //var result = new PagedResult<Product>(
        //    Items: products,
        //    TotalCount: totalCount,
        //    Page: page,
        //    PageSize: pageSize
        //);

        // Projection
        // Mappa IEnumerable<Product> -> IReadOnlyList<ProductDto>

        //IReadOnlyList<Product> productList = new List<Product>();

        var productDtos = _mapper.Map<IReadOnlyList<ProductDto>>(products);

        // DTO
        var response = new PagedResponse<ProductDto>(
            Data: productDtos,
            Metadata: new PageMetadata(page, pageSize, productDtos.Count, 0));

        return Ok(response);
    }
}

// INTE EN DTO - representerar svaret på en fråga i systemet.
public sealed record PagedResult<T>(
  IReadOnlyList<T> Items,
  int TotalCount,
  int Page,
  int PageSize
);

// DTO - PagedResponse är hur svaret ser ut på internet / del av API-kontraktet
public sealed record PagedResponse<T>(
  IReadOnlyList<T> Data,
  PageMetadata Metadata
);

public sealed record PageMetadata(
  int Page,
  int PageSize,
  int TotalCount,
  int TotalPages
);



