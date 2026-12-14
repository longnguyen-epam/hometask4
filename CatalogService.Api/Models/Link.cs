namespace CatalogService.Api.Models;

/// <summary>A hypermedia link: what the client can do next.</summary>
/// <param name="Rel">Relation, e.g. self, next, products.</param>
/// <param name="Href">Absolute URL.</param>
/// <param name="Method">HTTP method to use.</param>
public record Link(string Rel, string Href, string Method);
