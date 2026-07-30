using GMS.DataAccess.Database;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.ProductCategory;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.ProductCategory
{
    public static class ProductCategoryData
    {
        public static async Task<ProductCategoryDTO?> GetProductCategoryById(int productCategoryId)
        {
            using var context = new GymDbContext();

            var category = await context.ProductCategories
                .Where(c => c.ProductCategoryID == productCategoryId)
                .Select(c => new ProductCategoryDTO(
                    c.ProductCategoryID,
                    c.CategoryName,
                    c.Description
                ))
                .FirstOrDefaultAsync();

            return category;
        }

        public static async Task<List<ProductCategoryDTO>> GetAllProductCategories()
        {
            using var context = new GymDbContext();

            return await context.ProductCategories
                .Select(c => new ProductCategoryDTO(
                    c.ProductCategoryID,
                    c.CategoryName,
                    c.Description
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewProductCategory(ProductCategoryDTO dto)
        {
            using var context = new GymDbContext();

            var category = new Database.ProductCategory
            {
                CategoryName = dto.CategoryName,
                Description = dto.Description
            };

            await context.ProductCategories.AddAsync(category);
            await context.SaveChangesAsync();

            return category.ProductCategoryID;
        }

        public static async Task<bool> UpdateProductCategory(ProductCategoryDTO dto)
        {
            using var context = new GymDbContext();

            var category = await context.ProductCategories.FindAsync(dto.ProductCategoryID);

            if (category == null)
                return false;

            category.CategoryName = dto.CategoryName;
            category.Description = dto.Description;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteProductCategory(int productCategoryId)
        {
            using var context = new GymDbContext();

            var category = await context.ProductCategories.FirstOrDefaultAsync(c => c.ProductCategoryID == productCategoryId);

            if (category == null)
                return false;

            context.ProductCategories.Remove(category);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int productCategoryId)
        {
            using var context = new GymDbContext();
            return await context.ProductCategories.AnyAsync(c => c.ProductCategoryID == productCategoryId);
        }

        public static async Task<bool> ExistsByName(string categoryName)
        {
            using var context = new GymDbContext();
            return await context.ProductCategories.AnyAsync(c => c.CategoryName == categoryName);
        }

        public static async Task<bool> ExistsByNameExcept(string categoryName, int productCategoryId)
        {
            using var context = new GymDbContext();
            return await context.ProductCategories.AnyAsync(c => c.CategoryName == categoryName && c.ProductCategoryID != productCategoryId);
        }

        public static async Task<List<ProductCategoryDTO>> Search(string value)
        {
            using var context = new GymDbContext();

            var searchValue = value.Trim().ToLower();

            return await context.ProductCategories
                .Where(c =>
                    c.CategoryName.ToLower().Contains(searchValue) ||
                    (c.Description != null && c.Description.ToLower().Contains(searchValue))
                )
                .Select(c => new ProductCategoryDTO(
                    c.ProductCategoryID,
                    c.CategoryName,
                    c.Description
                ))
                .ToListAsync();
        }

        public static async Task<(List<ProductCategoryDTO> Items, int TotalCount)> GetProductCategoriesPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.ProductCategories.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.ProductCategoryID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new ProductCategoryDTO(e.ProductCategoryID, e.CategoryName, e.Description))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
