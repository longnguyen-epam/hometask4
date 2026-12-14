using Asp.Versioning;
using CatalogService.Api.Models;
using CatalogService.Application;
using CatalogService.Domain;
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.Api.Controllers;

/// <summary>Product categories.</summary>
[ApiController]
[ApiVersion(1)]
[Route("api/v{version:apiVersion}/categories")]
[Produces("application/json")]
public class CategoriesController(CategoryService categories) : ControllerBase
{
    /// <summary>Lists all categories.</summary>
    [HttpGet]
    [ProducesResponseType<IEnumerable<CategoryResponse>>(StatusCodes.Status200OK)]
    public async Task<IEnumerable<CategoryResponse>> List() =>
        (await categories.ListAsync()).Select(CategoryResponse.From);

    /// <summary>Gets a category, with links to related actions and resources.</summary>
    /// <response code="404">The category does not exist.</response>
    [HttpGet("{id:int}", Name = RouteNames.GetCategory)]
    [ProducesResponseType<CategoryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryResponse>> Get(int id)
    {
        var category = await categories.GetAsync(id);
        return category is null ? NotFound() : WithLinks(category);
    }

    /// <summary>Creates a category.</summary>
    /// <response code="201">Created. The Location header points to the new category.</response>
    /// <response code="400">The data is invalid.</response>
    [HttpPost]
    [ProducesResponseType<CategoryResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CategoryResponse>> Create(CategoryRequest request)
    {
        var category = request.ToCategory();
        await categories.AddAsync(category);

        var response = WithLinks(category);
        return Created(response.Links![0].Href, response);
    }

    /// <summary>Updates a category.</summary>
    /// <response code="204">Updated.</response>
    /// <response code="400">The data is invalid.</response>
    /// <response code="404">The category does not exist.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, CategoryRequest request) =>
        await categories.UpdateAsync(request.ToCategory(id)) ? NoContent() : NotFound();

    /// <summary>Deletes a category together with its products.</summary>
    /// <response code="204">Deleted.</response>
    /// <response code="404">The category does not exist.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id) =>
        await categories.DeleteAsync(id) ? NoContent() : NotFound();

    private CategoryResponse WithLinks(Category category)
    {
        List<Link> links =
        [
            this.Link("self", "GET", RouteNames.GetCategory, new { id = category.Id }),
            this.Link("update", "PUT", RouteNames.GetCategory, new { id = category.Id }),
            this.Link("delete", "DELETE", RouteNames.GetCategory, new { id = category.Id }),
            this.Link("products", "GET", RouteNames.ListProducts, new { categoryId = category.Id }),
        ];
        if (category.ParentCategoryId is int parentId)
            links.Add(this.Link("parent", "GET", RouteNames.GetCategory, new { id = parentId }));

        return CategoryResponse.From(category) with { Links = links };
    }
}
