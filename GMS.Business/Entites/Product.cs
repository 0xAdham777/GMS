using GMS.Business.Common;
using GMS.Business.Validation.Product;
using GMS.DataAccess.DTOs.Product;
using GMS.DataAccess.EntityData.Product;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class Product
    {
        public enMode Mode = enMode.AddNew;

        public int ProductID { get; set; }
        public int ProductCategoryID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int QuantityInStock { get; set; }
        public string? Description { get; set; }

        public ProductDTO PDTO
        {
            get { return new ProductDTO(ProductID, ProductCategoryID, ProductName, PurchasePrice, SellingPrice, QuantityInStock, Description); }
        }

        private readonly ProductDTO? _OldProductDTO;

        public Product(ProductDTO dto, enMode cMode = enMode.AddNew)
        {
            ProductID = dto.ProductID;
            ProductCategoryID = dto.ProductCategoryID;
            ProductName = dto.ProductName;
            PurchasePrice = dto.PurchasePrice;
            SellingPrice = dto.SellingPrice;
            QuantityInStock = dto.QuantityInStock;
            Description = dto.Description;

            if (cMode == enMode.Update)
            {
                _OldProductDTO = new ProductDTO(dto.ProductID, dto.ProductCategoryID, dto.ProductName,
                    dto.PurchasePrice, dto.SellingPrice, dto.QuantityInStock, dto.Description);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewProduct()
        {
            try
            {
                ProductID = await ProductData.AddNewProduct(PDTO);

                if (ProductID <= 0)
                    return Result.Fail(Messages.ExceptionError);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.ProductAdded, ProductID);
        }

        private async Task<Result> _UpdateProduct()
        {
            try
            {
                bool updated = await ProductData.UpdateProduct(PDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.ProductUpdated);
        }

        public static async Task<List<ProductDTO>> GetAllProducts()
        {
            return await ProductData.GetAllProducts();
        }

        public static async Task<Product?> Find(int productId)
        {
            var dto = await ProductData.GetProductById(productId);

            if (dto != null)
                return new Product(dto, enMode.Update);

            return null;
        }

        public static async Task<Result> Delete(int productId)
        {
            try
            {
                bool deleted = await ProductData.DeleteProduct(productId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.ProductDeleted);
        }

        public static async Task<bool> Exists(int productId)
        {
            return await ProductData.Exists(productId);
        }

        public static async Task<(List<ProductDTO> Items, int TotalCount)> GetProductsPage(int pageNumber, int pageSize)
        {
            return await ProductData.GetProductsPage(pageNumber, pageSize);
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewProduct();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateProduct();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }
    }
}
