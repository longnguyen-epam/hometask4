using System.Net;
using System.Net.Http.Json;
using CatalogService.Api.Models;
using Shouldly;

namespace CatalogService.Tests.Integration
{
    // HTTP requests through the whole stack: routing, versioning, JSON, controllers, services, EF Core, SQL Server.
    public sealed class CatalogApiTests(CatalogApiFactory factory) : IClassFixture<CatalogApiFactory>
    {
        private readonly HttpClient _client = factory.CreateClient();

        private async Task<CategoryResponse> CreateCategory(string name = "Books")
        {
            var response = await _client.PostAsJsonAsync("/api/v1/categories", new CategoryRequest(name, null, null));
            response.StatusCode.ShouldBe(HttpStatusCode.Created);
            return (await response.Content.ReadFromJsonAsync<CategoryResponse>())!;
        }

        private async Task<ProductResponse> CreateProduct(int categoryId, string name = "Clean Code")
        {
            var response = await _client.PostAsJsonAsync(
                "/api/v1/products", new ProductRequest(name, "<b>Classic</b>", null, categoryId, 39.99m, 3));
            response.StatusCode.ShouldBe(HttpStatusCode.Created);
            return (await response.Content.ReadFromJsonAsync<ProductResponse>())!;
        }

        [Fact]
        public async Task Created_category_has_location_and_hypermedia_links()
        {
            var response = await _client.PostAsJsonAsync("/api/v1/categories", new CategoryRequest("Books", null, null));
            var category = await response.Content.ReadFromJsonAsync<CategoryResponse>();

            response.StatusCode.ShouldBe(HttpStatusCode.Created);
            response.Headers.Location!.AbsolutePath.ShouldBe($"/api/v1/categories/{category!.Id}");
            category.Links!.Select(l => l.Rel).ShouldBe(["self", "update", "delete", "products"]);

            // A client can follow the links instead of building URLs itself (Richardson level 3).
            var products = category.Links!.Single(l => l.Rel == "products");
            var page = await _client.GetFromJsonAsync<ProductPageResponse>(products.Href);
            page.ShouldNotBeNull().TotalCount.ShouldBe(0);
        }

        [Fact]
        public async Task Products_are_filtered_by_category_and_paginated()
        {
            var books = await CreateCategory("Books");
            var music = await CreateCategory("Music");
            for (var i = 1; i <= 3; i++) await CreateProduct(books.Id, $"Book {i}");
            await CreateProduct(music.Id, "Album");

            var first = await _client.GetFromJsonAsync<ProductPageResponse>(
                $"/api/v1/products?categoryId={books.Id}&page=1&pageSize=2");

            first.ShouldNotBeNull();
            first.Items.Select(p => p.Name).ShouldBe(["Book 1", "Book 2"]);
            first.TotalCount.ShouldBe(3);
            first.TotalPages.ShouldBe(2);

            var next = first.Links.Single(l => l.Rel == "next");
            var second = await _client.GetFromJsonAsync<ProductPageResponse>(next.Href);
            second.ShouldNotBeNull().Items.ShouldHaveSingleItem().Name.ShouldBe("Book 3");
            second.Links.Select(l => l.Rel).ShouldBe(["self", "prev"]);
        }

        [Fact]
        public async Task Product_can_be_updated_and_deleted()
        {
            var category = await CreateCategory();
            var product = await CreateProduct(category.Id);
            var url = $"/api/v1/products/{product.Id}";

            (await _client.PutAsJsonAsync(url, new ProductRequest("Clean Code", null, null, category.Id, 44.99m, 10)))
                .StatusCode.ShouldBe(HttpStatusCode.NoContent);
            (await _client.GetFromJsonAsync<ProductResponse>(url))!.Amount.ShouldBe(10);

            (await _client.DeleteAsync(url)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
            (await _client.GetAsync(url)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Deleting_category_deletes_its_products()
        {
            var category = await CreateCategory();
            var product = await CreateProduct(category.Id);

            (await _client.DeleteAsync($"/api/v1/categories/{category.Id}")).StatusCode.ShouldBe(HttpStatusCode.NoContent);

            (await _client.GetAsync($"/api/v1/products/{product.Id}")).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Invalid_data_returns_400_and_unknown_id_returns_404()
        {
            var invalid = await _client.PostAsJsonAsync("/api/v1/products", new ProductRequest("Book", null, null, 999_999, 1m, 1));
            invalid.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
            invalid.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");

            (await _client.PutAsJsonAsync("/api/v1/categories/999999", new CategoryRequest("Books", null, null)))
                .StatusCode.ShouldBe(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Version_1_has_its_own_OpenAPI_document()
        {
            var document = await _client.GetStringAsync("/openapi/v1.json");

            document.ShouldContain("/api/v1/categories");
            document.ShouldContain("/api/v1/products");
        }
    }
}
