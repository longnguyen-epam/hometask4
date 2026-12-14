using CatalogService.Application;
using CatalogService.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogService.Infrastructure
{
    public class CategoryRepository(CatalogDbContext db) : ICategoryRepository
    {
        public Task<Category?> GetAsync(int id) =>
            db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

        public Task<List<Category>> ListAsync() =>
            db.Categories.AsNoTracking().OrderBy(c => c.Id).ToListAsync();

        public async Task AddAsync(Category category)
        {
            db.Categories.Add(category);
            await db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            db.Categories.Update(category);
            await db.SaveChangesAsync();
        }

        // Two statements in one transaction: either the subcategories are re-parented AND the category is deleted, or nothing changes.
        public async Task<bool> DeleteAsync(int id)
        {
            await using var transaction = await db.Database.BeginTransactionAsync();

            await db.Categories
                .Where(c => c.ParentCategoryId == id)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.ParentCategoryId, (int?)null));
            var deleted = await db.Categories.Where(c => c.Id == id).ExecuteDeleteAsync() > 0;

            await transaction.CommitAsync();
            return deleted;
        }
    }
}
