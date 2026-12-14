using CatalogService.Application;
using CatalogService.Domain;
using NSubstitute;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogService.Tests.Unit
{
    public class ProductServiceTests
    {
        private readonly IProductRepository _products = Substitute.For<IProductRepository>();
        private readonly ICategoryRepository _categories = Substitute.For<ICategoryRepository>();
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _service = new ProductService(_products, _categories);
            _categories.GetAsync(1).Returns(new Category { Id = 1, Name = "Books" });
        }

        private static Product Product(int amount = 5, int categoryId = 1) =>
            new() { Name = "Clean Code", CategoryId = categoryId, Price = 10m, Amount = amount };

        [Fact]
        public async Task AddAsync_saves_valid_product()
        {
            var product = Product();

            await _service.AddAsync(product);

            await _products.Received(1).AddAsync(product);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task AddAsync_rejects_non_positive_amount(int amount)
        {
            await Should.ThrowAsync<ArgumentException>(() => _service.AddAsync(Product(amount: amount)));
        }

        [Fact]
        public async Task AddAsync_rejects_unknown_category()
        {
            await Should.ThrowAsync<ArgumentException>(() => _service.AddAsync(Product(categoryId: 99)));
            await _products.DidNotReceiveWithAnyArgs().AddAsync(default!);
        }

        [Fact]
        public async Task ListAsync_turns_page_number_into_skip_and_take()
        {
            _products.ListAsync(1, 20, 10).Returns([Product()]);
            _products.CountAsync(1).Returns(21);

            var page = await _service.ListAsync(categoryId: 1, page: 3, pageSize: 10);

            page.Items.ShouldHaveSingleItem();
            page.TotalPages.ShouldBe(3);
            page.HasPrevious.ShouldBeTrue();
            page.HasNext.ShouldBeFalse();
        }

        [Theory]
        [InlineData(0, 10)]
        [InlineData(1, 0)]
        [InlineData(1, 101)]
        public async Task ListAsync_rejects_page_out_of_range(int page, int pageSize)
        {
            await Should.ThrowAsync<ArgumentOutOfRangeException>(() => _service.ListAsync(null, page, pageSize));
        }
    }
}
