using GMS.DataAccess.Database;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Product;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.Product
{
    public static class ProductData
    {
        public static async Task<ProductDTO?> GetProductById(int productId)
        {
            using var context = new GymDbContext();

            var product = await context.Products
                .Where(p => p.ProductID == productId)
                .Select(p => new ProductDTO(
                    p.ProductID,
                    p.ProductCategoryID,
                    p.ProductName,
                    p.PurchasePrice,
                    p.SellingPrice,
                    p.QuantityInStock,
                    p.Description
                ))
                .FirstOrDefaultAsync();

            return product;
        }

        public static async Task<List<ProductDTO>> GetAllProducts()
        {
            using var context = new GymDbContext();

            return await context.Products
                .Select(p => new ProductDTO(
                    p.ProductID,
                    p.ProductCategoryID,
                    p.ProductName,
                    p.PurchasePrice,
                    p.SellingPrice,
                    p.QuantityInStock,
                    p.Description
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewProduct(ProductDTO dto)
        {
            using var context = new GymDbContext();

            var product = new Database.Product
            {
                ProductCategoryID = dto.ProductCategoryID,
                ProductName = dto.ProductName,
                PurchasePrice = dto.PurchasePrice,
                SellingPrice = dto.SellingPrice,
                QuantityInStock = dto.QuantityInStock,
                Description = dto.Description
            };

            await context.Products.AddAsync(product);
            await context.SaveChangesAsync();

            return product.ProductID;
        }

        public static async Task<bool> UpdateProduct(ProductDTO dto)
        {
            using var context = new GymDbContext();

            var product = await context.Products.FindAsync(dto.ProductID);

            if (product == null)
                return false;

            product.ProductCategoryID = dto.ProductCategoryID;
            product.ProductName = dto.ProductName;
            product.PurchasePrice = dto.PurchasePrice;
            product.SellingPrice = dto.SellingPrice;
            product.QuantityInStock = dto.QuantityInStock;
            product.Description = dto.Description;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteProduct(int productId)
        {
            using var context = new GymDbContext();

            var product = await context.Products.FirstOrDefaultAsync(p => p.ProductID == productId);

            if (product == null)
                return false;

            context.Products.Remove(product);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int productId)
        {
            using var context = new GymDbContext();
            return await context.Products.AnyAsync(p => p.ProductID == productId);
        }

        public static async Task<bool> ExistsByName(string productName)
        {
            using var context = new GymDbContext();
            return await context.Products.AnyAsync(p => p.ProductName == productName);
        }

        public static async Task<bool> ExistsByNameExcept(string productName, int productId)
        {
            using var context = new GymDbContext();
            return await context.Products.AnyAsync(p => p.ProductName == productName && p.ProductID != productId);
        }

        public static async Task<bool> IsValidProductCategory(int productCategoryId)
        {
            using var context = new GymDbContext();
            return await context.ProductCategories.AnyAsync(c => c.ProductCategoryID == productCategoryId);
        }

        public static async Task<bool> IsReferencedByInvoiceItems(int productId)
        {
            using var context = new GymDbContext();
            return await context.InvoiceItems.AnyAsync(ii => ii.ProductID == productId);
        }

        public static async Task<(List<ProductDTO> Items, int TotalCount)> GetProductsPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.Products.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.ProductID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new ProductDTO(e.ProductID, e.ProductCategoryID, e.ProductName, e.PurchasePrice, e.SellingPrice, e.QuantityInStock, e.Description))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
