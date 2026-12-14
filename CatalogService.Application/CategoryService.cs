using CatalogService.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogService.Application
{
    public class CategoryService(ICategoryRepository categories)
    {
        public Task<Category?> GetAsync(int id) => categories.GetAsync(id);

        public Task<List<Category>> ListAsync() => categories.ListAsync();

        public async Task AddAsync(Category category)
        {
            await ValidateAsync(category);
            await categories.AddAsync(category);
        }

        // Returns false when the category does not exist.
        public async Task<bool> UpdateAsync(Category category)
        {
            if (await categories.GetAsync(category.Id) is null) return false;

            await ValidateAsync(category);
            await categories.UpdateAsync(category);
            return true;
        }

        // Products of the category are deleted by the database (cascade); subcategories become root categories.
        public Task<bool> DeleteAsync(int id) => categories.DeleteAsync(id);

        private async Task ValidateAsync(Category category)
        {
            Validate.Name(category.Name, nameof(category));
            Validate.OptionalAbsoluteUrl(category.ImageUrl, nameof(category));
            await ValidateParentAsync(category);
        }

        // The parent must exist, and must not be the category itself or one of its descendants:
        // walking up from the new parent must never reach the category (that would be a cycle A → B → C → A).
        private async Task ValidateParentAsync(Category category)
        {
            if (category.ParentCategoryId is not int parentId) return;

            var ancestor = await categories.GetAsync(parentId)
                ?? throw new ArgumentException("Parent category not found.", nameof(category));

            while (ancestor is not null)
            {
                if (ancestor.Id == category.Id)
                    throw new ArgumentException("A category cannot be its own parent or the parent of its ancestor.", nameof(category));

                ancestor = ancestor.ParentCategoryId is int nextId ? await categories.GetAsync(nextId) : null;
            }
        }
    }
}
