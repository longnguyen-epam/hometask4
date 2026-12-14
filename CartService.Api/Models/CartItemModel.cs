using CartService.Entities;

namespace CartService.Api.Models;

/// <summary>An item in a cart.</summary>
public record CartItemModel
{
    /// <summary>Id of the item (the catalog product id). Must be positive.</summary>
    public required int Id { get; init; }

    /// <summary>Item name. Required.</summary>
    public required string Name { get; init; }

    /// <summary>Optional absolute URL of the item image.</summary>
    public string? ImageUrl { get; init; }

    /// <summary>Optional alternative text for the image.</summary>
    public string? ImageAltText { get; init; }

    /// <summary>Price of one item. Not negative.</summary>
    public required decimal Price { get; init; }

    /// <summary>How many items. Must be positive. Adding an item that is already in the cart increases its quantity.</summary>
    public required int Quantity { get; init; }

    public CartItem ToEntity() => new()
    {
        Id = Id, Name = Name, ImageUrl = ImageUrl, ImageAltText = ImageAltText, Price = Price, Quantity = Quantity,
    };

    public static CartItemModel From(CartItem item) => new()
    {
        Id = item.Id, Name = item.Name, ImageUrl = item.ImageUrl, ImageAltText = item.ImageAltText,
        Price = item.Price, Quantity = item.Quantity,
    };
}
