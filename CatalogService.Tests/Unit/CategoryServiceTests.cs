using CatalogService.Application;
using CatalogService.Domain;
using NSubstitute;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogService.Tests.Unit
{
    public class CategoryServiceTests
    {
        private readonly ICategoryRepository _categories = Substitute.For<ICategoryRepository>();
        private readonly CategoryService _service;

        public CategoryServiceTests() => _service = new CategoryService(_categories);

        [Fact]
        public async Task AddAsync_saves_valid_category()
        {
            var category = new Category { Name = "Books" };

            await _service.AddAsync(category);

            await _categories.Received(1).AddAsync(category);
        }

        [Theory]
        [InlineData("")]
        [InlineData("This name is definitely longer than fifty characters!")]
        public async Task AddAsync_rejects_invalid_name(string name)
        {
            await Should.ThrowAsync<ArgumentException>(() => _service.AddAsync(new Category { Name = name }));
            await _categories.DidNotReceiveWithAnyArgs().AddAsync(default!);
        }

        [Fact]
        public async Task AddAsync_rejects_missing_parent()
        {
            var category = new Category { Name = "Novels", ParentCategoryId = 42 };

            await Should.ThrowAsync<ArgumentException>(() => _service.AddAsync(category));
        }

        [Fact]
        public async Task UpdateAsync_rejects_category_as_its_own_parent()
        {
            _categories.GetAsync(1).Returns(new Category { Id = 1, Name = "Books" });
            var category = new Category { Id = 1, Name = "Books", ParentCategoryId = 1 };

            await Should.ThrowAsync<ArgumentException>(() => _service.UpdateAsync(category));
        }

        [Fact]
        public async Task UpdateAsync_returns_false_when_category_does_not_exist()
        {
            (await _service.UpdateAsync(new Category { Id = 7, Name = "Books" })).ShouldBeFalse();

            await _categories.DidNotReceiveWithAnyArgs().UpdateAsync(default!);
        }

        // Tree used below: Books(1) → Novels(2) → Crime(3).
        private void GivenBooksNovelsCrime()
        {
            _categories.GetAsync(1).Returns(new Category { Id = 1, Name = "Books" });
            _categories.GetAsync(2).Returns(new Category { Id = 2, Name = "Novels", ParentCategoryId = 1 });
            _categories.GetAsync(3).Returns(new Category { Id = 3, Name = "Crime", ParentCategoryId = 2 });
        }

        [Fact]
        public async Task UpdateAsync_rejects_moving_category_under_its_own_descendant()
        {
            GivenBooksNovelsCrime();

            // Books → Novels → Crime → Books would be a cycle.
            await Should.ThrowAsync<ArgumentException>(
                () => _service.UpdateAsync(new Category { Id = 1, Name = "Books", ParentCategoryId = 3 }));
            await _categories.DidNotReceiveWithAnyArgs().UpdateAsync(default!);
        }

        [Fact]
        public async Task UpdateAsync_allows_moving_category_to_another_place_in_the_tree()
        {
            GivenBooksNovelsCrime();

            await _service.UpdateAsync(new Category { Id = 3, Name = "Crime", ParentCategoryId = 1 });

            await _categories.Received(1).UpdateAsync(Arg.Is<Category>(c => c.Id == 3 && c.ParentCategoryId == 1));
        }
    }

}
