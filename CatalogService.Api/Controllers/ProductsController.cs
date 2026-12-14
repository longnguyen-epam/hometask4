using Asp.Versioning;
using CatalogService.Api.Models;
using CatalogService.Application;
using CatalogService.Domain;
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.Api.Controllers;

/// <summary>Products.</summary>
[ApiController]
[ApiVersion(1)]
[Route("api/v{version:apiVersion}/products")]
[Produces("application/json")]
public class ProductsController(ProductService products) : ControllerBase
{
    /// <summary>Lists products, one page at a time, optionally only those of one category.</summary>
    /// <param name="categoryId">Only products of this category.</param>
    /// <param name="page">Page number, starting at 1.</param>
    /// <param name="pageSize">Products per page, 1 to 100.</param>
    /// <response code="400">The page or page size is out of range.</response>
    [HttpGet(Name = RouteNames.ListProducts)]
    [ProducesResponseType<ProductPageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ProductPageResponse> List(int? categoryId, int page = 1, int pageSize = 10)
    {
        var result = await products.ListAsync(categoryId, page, pageSize);

        List<Link> links = [PageLink("self", result.Page)];
        if (result.HasPrevious) links.Add(PageLink("prev", result.Page - 1));
        if (result.HasNext) links.Add(PageLink("next", result.Page + 1));

        var items = result.Items
            .Select(p => ProductResponse.From(p) with { Links = [this.Link("self", "GET", RouteNames.GetProduct, new { id = p.Id })] })
            .ToList();
        return new ProductPageResponse(items, result.Page, result.PageSize, result.TotalCount, result.TotalPages, links);

        Link PageLink(string rel, int number) =>
            this.Link(rel, "GET", RouteNames.ListProducts, new { categoryId, page = number, pageSize });
    }

    /// <summary>Gets a product, with links to related actions and resources.</summary>
    /// <response code="404">The product does not exist.</response>
    [HttpGet("{id:int}", Name = RouteNames.GetProduct)]
    [ProducesResponseType<ProductResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductResponse>> Get(int id)
    {
        var product = await products.GetAsync(id);
        return product is null ? NotFound() : WithLinks(product);
    }

    /// <summary>Creates a product.</summary>
    /// <response code="201">Created. The Location header points to the new product.</response>
    /// <response code="400">The data is invalid or the category does not exist.</response>
    [HttpPost]
    [ProducesResponseType<ProductResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductResponse>> Create(ProductRequest request)
    {
        var product = request.ToProduct();
        await products.AddAsync(product);

        var response = WithLinks(product);
        return Created(response.Links![0].Href, response);
    }

    /// <summary>Updates a product.</summary>
    /// <response code="204">Updated.</response>
    /// <response code="400">The data is invalid.</response>
    /// <response code="404">The product does not exist.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, ProductRequest request) =>
        await products.UpdateAsync(request.ToProduct(id)) ? NoContent() : NotFound();

    /// <summary>Deletes a product.</summary>
    /// <response code="204">Deleted.</response>
    /// <response code="404">The product does not exist.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id) =>
        await products.DeleteAsync(id) ? NoContent() : NotFound();

    private ProductResponse WithLinks(Product product) => ProductResponse.From(product) with
    {
        Links =
        [
            this.Link("self", "GET", RouteNames.GetProduct, new { id = product.Id }),
            this.Link("update", "PUT", RouteNames.GetProduct, new { id = product.Id }),
            this.Link("delete", "DELETE", RouteNames.GetProduct, new { id = product.Id }),
            this.Link("category", "GET", RouteNames.GetCategory, new { id = product.CategoryId }),
        ],
    };
}
