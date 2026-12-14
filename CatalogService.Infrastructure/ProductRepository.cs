using CatalogService.Application;
using CatalogService.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogService.Infrastructure
{
    public class ProductRepository(CatalogDbContext db) : IProductRepository
    {
        public Task<Product?> GetAsync(int id) =>
            db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

        public Task<List<Product>> ListAsync(int? categoryId, int skip, int take) =>
            Filter(categoryId).OrderBy(p => p.Id).Skip(skip).Take(take).ToListAsync();

        public Task<int> CountAsync(int? categoryId) => Filter(categoryId).CountAsync();

        public async Task AddAsync(Product product)
        {
            db.Products.Add(product);
            await db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            db.Products.Update(product);
            await db.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id) =>
            await db.Products.Where(p => p.Id == id).ExecuteDeleteAsync() > 0;

        private IQueryable<Product> Filter(int? categoryId) =>
            categoryId is null
                ? db.Products.AsNoTracking()
                : db.Products.AsNoTracking().Where(p => p.CategoryId == categoryId);
    }
}
