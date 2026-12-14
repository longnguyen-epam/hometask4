using CatalogService.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.Api;

// Builds HATEOAS links (Richardson level 3) from named routes, keeping the API version of the current request.
internal static class LinkExtensions
{
    public static Link Link(this ControllerBase controller, string rel, string method, string routeName, object? values = null)
    {
        var routeValues = new RouteValueDictionary(values) { ["version"] = controller.RouteData.Values["version"] };
        var href = controller.Url.Link(routeName, routeValues)
            ?? throw new InvalidOperationException($"Route '{routeName}' not found.");
        return new Link(rel, href, method);
    }
}
