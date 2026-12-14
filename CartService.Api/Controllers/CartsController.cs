using Asp.Versioning;
using CartService.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace CartService.Api.Controllers;

/// <summary>Shopping carts. A cart is identified by a unique key that the client chooses.</summary>
/// <remarks>
/// Version 1 and version 2 differ only in "Get cart": v1 returns the cart model, v2 returns only the list of items.
/// </remarks>
[ApiController]
[ApiVersion(1)]
[ApiVersion(2)]
[Route("api/v{version:apiVersion}/carts/{cartKey}")]
[Produces("application/json")]
public class CartsController(BLL.CartService carts) : ControllerBase
{
    /// <summary>Gets a cart: its key and its items.</summary>
    /// <param name="cartKey">Unique cart key.</param>
    /// <response code="200">The cart.</response>
    /// <response code="404">There is no cart with this key.</response>
    [HttpGet]
    [MapToApiVersion(1)]
    [ProducesResponseType<CartModel>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<CartModel> GetCart(string cartKey)
    {
        var cart = carts.GetCart(cartKey);
        return cart is null ? NotFound() : CartModel.From(cart);
    }

    /// <summary>Gets the items of a cart.</summary>
    /// <param name="cartKey">Unique cart key.</param>
    /// <response code="200">The cart items.</response>
    /// <response code="404">There is no cart with this key.</response>
    [HttpGet]
    [MapToApiVersion(2)]
    [ProducesResponseType<IReadOnlyList<CartItemModel>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IReadOnlyList<CartItemModel>> GetCartItems(string cartKey)
    {
        var cart = carts.GetCart(cartKey);
        return cart is null ? NotFound() : cart.Items.Select(CartItemModel.From).ToList();
    }

    /// <summary>Adds an item to a cart. Creates the cart if it does not exist yet.</summary>
    /// <param name="cartKey">Unique cart key.</param>
    /// <param name="item">The item to add.</param>
    /// <response code="200">The item was added.</response>
    /// <response code="400">The item is invalid.</response>
    [HttpPost("items")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public IActionResult AddItem(string cartKey, CartItemModel item)
    {
        carts.AddItem(cartKey, item.ToEntity());
        return Ok();
    }

    /// <summary>Deletes an item from a cart.</summary>
    /// <param name="cartKey">Unique cart key.</param>
    /// <param name="itemId">Id of the item to delete.</param>
    /// <response code="200">The item was deleted.</response>
    /// <response code="404">The cart or the item does not exist.</response>
    [HttpDelete("items/{itemId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteItem(string cartKey, int itemId) =>
        carts.RemoveItem(cartKey, itemId) ? Ok() : NotFound();
}
