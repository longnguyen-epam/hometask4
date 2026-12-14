using CartService.Api.Controllers;
using CartService.Api.Models;
using CartService.DAL;
using CartService.Entities;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Shouldly;

namespace CartService.Tests.Unit
{
    // The controller with a real CartService over a mocked repository: no HTTP, no database.
    public class CartsControllerTests
    {
        private readonly ICartRepository _repository = Substitute.For<ICartRepository>();
        private readonly CartsController _controller;

        public CartsControllerTests() => _controller = new CartsController(new CartService.BLL.CartService(_repository));

        private static Cart Cart() => new()
        {
            Id = "cart-1",
            Items = [new CartItem { Id = 1, Name = "Book", Price = 10m, Quantity = 2 }],
        };

        [Fact]
        public void GetCart_v1_returns_cart_model()
        {
            _repository.Get("cart-1").Returns(Cart());

            var cart = _controller.GetCart("cart-1").Value;

            cart.ShouldNotBeNull();
            cart.Key.ShouldBe("cart-1");
            cart.Items.ShouldHaveSingleItem().Quantity.ShouldBe(2);
        }

        [Fact]
        public void GetCartItems_v2_returns_only_the_items()
        {
            _repository.Get("cart-1").Returns(Cart());

            var items = _controller.GetCartItems("cart-1").Value;

            items.ShouldNotBeNull().ShouldHaveSingleItem().Name.ShouldBe("Book");
        }

        [Fact]
        public void GetCart_returns_404_for_unknown_cart()
        {
            _controller.GetCart("unknown").Result.ShouldBeOfType<NotFoundResult>();
            _controller.GetCartItems("unknown").Result.ShouldBeOfType<NotFoundResult>();
        }

        [Fact]
        public void AddItem_returns_200_and_saves_cart()
        {
            var item = new CartItemModel { Id = 1, Name = "Book", Price = 10m, Quantity = 1 };

            _controller.AddItem("cart-1", item).ShouldBeOfType<OkResult>();

            _repository.Received(1).Save(Arg.Is<Cart>(c => c.Id == "cart-1"));
        }

        [Fact]
        public void DeleteItem_returns_200_when_deleted_and_404_otherwise()
        {
            _repository.Get("cart-1").Returns(Cart());

            _controller.DeleteItem("cart-1", 99).ShouldBeOfType<NotFoundResult>();
            _controller.DeleteItem("cart-1", 1).ShouldBeOfType<OkResult>();
        }
    }
}
