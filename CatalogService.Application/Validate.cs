namespace CatalogService.Application;

// Field checks shared by CategoryService and ProductService.
internal static class Validate
{
    public const int MaxNameLength = 50;

    public static void Name(string name, string paramName)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.", paramName);
        if (name.Length > MaxNameLength) throw new ArgumentException($"Name max length is {MaxNameLength}.", paramName);
    }

    public static void OptionalAbsoluteUrl(string? url, string paramName)
    {
        if (url is not null && !Uri.IsWellFormedUriString(url, UriKind.Absolute))
            throw new ArgumentException("Image URL must be absolute.", paramName);
    }
}
