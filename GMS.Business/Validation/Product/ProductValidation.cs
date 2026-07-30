using GMS.Business.Common;
using GMS.DataAccess.DTOs.Product;
using GMS.DataAccess.EntityData.Product;

namespace GMS.Business.Validation.Product
{
    public static class ProductValidation
    {
        public static Result ValidateAddProduct(ProductDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.ProductDataRequired);

            if (dto.ProductCategoryID <= 0)
                return Result.Fail(Messages.InvalidProductID);

            if (string.IsNullOrWhiteSpace(dto.ProductName))
                return Result.Fail(Messages.ProductNameRequired);

            if (dto.PurchasePrice < 0 || dto.SellingPrice < 0)
                return Result.Fail(Messages.ProductPriceInvalid);

            if (dto.QuantityInStock < 0)
                return Result.Fail(Messages.ProductPriceInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddProductAsync(ProductDTO dto)
        {
            var basicValidation = ValidateAddProduct(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await ProductData.IsValidProductCategory(dto.ProductCategoryID))
                return Result.Fail(Messages.ProductCategoryNotFound);

            if (await ProductData.ExistsByName(dto.ProductName))
                return Result.Fail(Messages.ProductNameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateProduct(ProductDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.ProductDataRequired);

            if (dto.ProductID <= 0)
                return Result.Fail(Messages.InvalidProductID);

            if (dto.ProductCategoryID <= 0)
                return Result.Fail(Messages.InvalidProductID);

            if (string.IsNullOrWhiteSpace(dto.ProductName))
                return Result.Fail(Messages.ProductNameRequired);

            if (dto.PurchasePrice < 0 || dto.SellingPrice < 0)
                return Result.Fail(Messages.ProductPriceInvalid);

            if (dto.QuantityInStock < 0)
                return Result.Fail(Messages.ProductPriceInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateProductAsync(ProductDTO dto)
        {
            var basicValidation = ValidateUpdateProduct(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await ProductData.Exists(dto.ProductID))
                return Result.Fail(Messages.ProductNotFound);

            if (!await ProductData.IsValidProductCategory(dto.ProductCategoryID))
                return Result.Fail(Messages.ProductCategoryNotFound);

            if (await ProductData.ExistsByNameExcept(dto.ProductName, dto.ProductID))
                return Result.Fail(Messages.ProductNameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteProductAsync(int productId)
        {
            if (productId <= 0)
                return Result.Fail(Messages.InvalidProductID);

            if (!await ProductData.Exists(productId))
                return Result.Fail(Messages.ProductNotFound);

            if (await ProductData.IsReferencedByInvoiceItems(productId))
                return Result.Fail(Messages.ProductStillReferenced);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetProductAsync(int productId)
        {
            if (productId <= 0)
                return Result.Fail(Messages.InvalidProductID);

            if (!await ProductData.Exists(productId))
                return Result.Fail(Messages.ProductNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
