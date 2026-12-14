using CatalogService.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogService.Application
{
    public class ProductService(IProductRepository products, ICategoryRepository categories)
    {
        public const int MaxPageSize = 100;

        public Task<Product?> GetAsync(int id) => products.GetAsync(id);

        public async Task<PagedList<Product>> ListAsync(int? categoryId, int page, int pageSize)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(pageSize, MaxPageSize);

            var items = await products.ListAsync(categoryId, (page - 1) * pageSize, pageSize);
            var total = await products.CountAsync(categoryId);
            return new PagedList<Product>(items, page, pageSize, total);
        }

        public async Task AddAsync(Product product)
        {
            await ValidateAsync(product);
            await products.AddAsync(product);
        }

        // Returns false when the product does not exist.
        public async Task<bool> UpdateAsync(Product product)
        {
            if (await products.GetAsync(product.Id) is null) return false;

            await ValidateAsync(product);
            await products.UpdateAsync(product);
            return true;
        }

        public Task<bool> DeleteAsync(int id) => products.DeleteAsync(id);

        private async Task ValidateAsync(Product product)
        {
            Validate.Name(product.Name, nameof(product));
            Validate.OptionalAbsoluteUrl(product.ImageUrl, nameof(product));
            if (product.Price < 0) throw new ArgumentException("Price cannot be negative.", nameof(product));
            if (product.Amount <= 0) throw new ArgumentException("Amount must be positive.", nameof(product));
            if (await categories.GetAsync(product.CategoryId) is null)
                throw new ArgumentException("Category not found.", nameof(product));
        }
    }

}
