using System.Text.Json.Serialization;
using CatalogService.Domain;

namespace CatalogService.Api.Models;

/// <summary>Data to create or update a product.</summary>
/// <param name="Name">Required, at most 50 characters.</param>
/// <param name="Description">Optional, may contain HTML.</param>
/// <param name="ImageUrl">Optional absolute URL.</param>
/// <param name="CategoryId">Id of an existing category.</param>
/// <param name="Price">Not negative.</param>
/// <param name="Amount">Positive.</param>
public record ProductRequest(string Name, string? Description, string? ImageUrl, int CategoryId, decimal Price, int Amount)
{
    public Product ToProduct(int id = 0) => new()
    {
        Id = id, Name = Name, Description = Description, ImageUrl = ImageUrl,
        CategoryId = CategoryId, Price = Price, Amount = Amount,
    };
}

/// <summary>A product.</summary>
public record ProductResponse(int Id, string Name, string? Description, string? ImageUrl, int CategoryId, decimal Price, int Amount)
{
    /// <summary>Hypermedia links.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<Link>? Links { get; init; }

    public static ProductResponse From(Product p) =>
        new(p.Id, p.Name, p.Description, p.ImageUrl, p.CategoryId, p.Price, p.Amount);
}

/// <summary>One page of products, with links to the neighbouring pages.</summary>
public record ProductPageResponse(
    IReadOnlyList<ProductResponse> Items, int Page, int PageSize, int TotalCount, int TotalPages, IReadOnlyList<Link> Links);
