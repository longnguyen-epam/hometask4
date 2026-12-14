using CatalogService.Api.Controllers;
using CatalogService.Api.Models;
using CatalogService.Application;
using CatalogService.Domain;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Shouldly;

namespace CatalogService.Tests.Unit
{
    // The controller with a real CategoryService over a mocked repository: no HTTP, no database.
    // Only the paths without hypermedia links are tested here; links need routing and are covered by CatalogApiTests.
    public class CategoriesControllerTests
    {
        private readonly ICategoryRepository _categories = Substitute.For<ICategoryRepository>();
        private readonly CategoriesController _controller;

        public CategoriesControllerTests() => _controller = new CategoriesController(new CategoryService(_categories));

        [Fact]
        public async Task List_returns_all_categories_without_links()
        {
            _categories.ListAsync().Returns([new Category { Id = 1, Name = "Books" }, new Category { Id = 2, Name = "Music" }]);

            var result = (await _controller.List()).ToList();

            result.Select(c => c.Name).ShouldBe(["Books", "Music"]);
            result.ShouldAllBe(c => c.Links == null);
        }

        [Fact]
        public async Task Get_returns_404_for_unknown_category()
        {
            (await _controller.Get(42)).Result.ShouldBeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Update_returns_404_for_unknown_category()
        {
            (await _controller.Update(42, new CategoryRequest("Books", null, null))).ShouldBeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Delete_returns_204_when_deleted_and_404_otherwise()
        {
            _categories.DeleteAsync(1).Returns(true);

            (await _controller.Delete(1)).ShouldBeOfType<NoContentResult>();
            (await _controller.Delete(2)).ShouldBeOfType<NotFoundResult>();
        }
    }
}
