using System.Text.Json.Serialization;
using CatalogService.Domain;

namespace CatalogService.Api.Models;

/// <summary>Data to create or update a category.</summary>
/// <param name="Name">Required, at most 50 characters.</param>
/// <param name="ImageUrl">Optional absolute URL.</param>
/// <param name="ParentCategoryId">Optional id of an existing parent category.</param>
public record CategoryRequest(string Name, string? ImageUrl, int? ParentCategoryId)
{
    public Category ToCategory(int id = 0) =>
        new() { Id = id, Name = Name, ImageUrl = ImageUrl, ParentCategoryId = ParentCategoryId };
}

/// <summary>A category.</summary>
public record CategoryResponse(int Id, string Name, string? ImageUrl, int? ParentCategoryId)
{
    /// <summary>Hypermedia links; only returned for a single category.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<Link>? Links { get; init; }

    public static CategoryResponse From(Category c) => new(c.Id, c.Name, c.ImageUrl, c.ParentCategoryId);
}
