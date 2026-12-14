using CartService.Entities;

namespace CartService.Api.Models;

/// <summary>A cart: its key and its items.</summary>
/// <param name="Key">Unique cart key, chosen by the client.</param>
/// <param name="Items">Items in the cart.</param>
public record CartModel(string Key, IReadOnlyList<CartItemModel> Items)
{
    public static CartModel From(Cart cart) => new(cart.Id, cart.Items.Select(CartItemModel.From).ToList());
}
