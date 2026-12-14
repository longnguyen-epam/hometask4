using System.Net;
using System.Net.Http.Json;
using CartService.Api.Models;
using Shouldly;

namespace CartService.Tests.Integration
{
    // HTTP requests through the whole stack: routing, versioning, JSON, controller, BLL, LiteDB.
    public sealed class CartApiTests(CartApiFactory factory) : IClassFixture<CartApiFactory>
    {
        private readonly HttpClient _client = factory.CreateClient();

        // Every test uses its own cart, so tests don't affect each other.
        private readonly string _cartKey = $"cart-{Guid.NewGuid():N}";

        private static CartItemModel Item(int id = 1) => new() { Id = id, Name = "Book", Price = 9.99m, Quantity = 1 };

        [Fact]
        public async Task V1_returns_cart_model_and_v2_returns_list_of_items()
        {
            (await _client.PostAsJsonAsync($"/api/v1/carts/{_cartKey}/items", Item(1))).StatusCode.ShouldBe(HttpStatusCode.OK);
            (await _client.PostAsJsonAsync($"/api/v2/carts/{_cartKey}/items", Item(2))).StatusCode.ShouldBe(HttpStatusCode.OK);

            var cart = await _client.GetFromJsonAsync<CartModel>($"/api/v1/carts/{_cartKey}");
            cart.ShouldNotBeNull();
            cart.Key.ShouldBe(_cartKey);
            cart.Items.Count.ShouldBe(2);

            var items = await _client.GetFromJsonAsync<List<CartItemModel>>($"/api/v2/carts/{_cartKey}");
            items.ShouldNotBeNull().Select(i => i.Id).ShouldBe([1, 2]);
        }

        [Fact]
        public async Task Unknown_cart_returns_404()
        {
            var response = await _client.GetAsync($"/api/v1/carts/{_cartKey}");

            response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Delete_returns_200_for_existing_item_and_404_after_that()
        {
            await _client.PostAsJsonAsync($"/api/v1/carts/{_cartKey}/items", Item(1));

            (await _client.DeleteAsync($"/api/v1/carts/{_cartKey}/items/1")).StatusCode.ShouldBe(HttpStatusCode.OK);
            (await _client.DeleteAsync($"/api/v1/carts/{_cartKey}/items/1")).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Invalid_item_returns_400_problem_details()
        {
            var response = await _client.PostAsJsonAsync($"/api/v1/carts/{_cartKey}/items", Item() with { Quantity = 0 });

            response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
            response.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
        }

        // With the version in the URL, an unknown version is simply a URL that does not exist.
        [Fact]
        public async Task Unsupported_version_returns_404()
        {
            var response = await _client.GetAsync($"/api/v3/carts/{_cartKey}");

            response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        }

        [Theory]
        [InlineData("v1", "Gets a cart: its key and its items.")]
        [InlineData("v2", "Gets the items of a cart.")]
        public async Task Each_version_has_its_own_OpenAPI_document_with_XML_comments(string version, string getSummary)
        {
            var document = await _client.GetStringAsync($"/openapi/{version}.json");

            document.ShouldContain($"/api/{version}/carts/{{cartKey}}");
            document.ShouldContain(getSummary);
        }
    }
}
