using GMS.Business.Common;
using GMS.DataAccess.DTOs.ProductCategory;
using GMS.DataAccess.EntityData.ProductCategory;

namespace GMS.Business.Validation.ProductCategory
{
    public static class ProductCategoryValidation
    {
        public static Result ValidateAddProductCategory(ProductCategoryDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.ProductCategoryDataRequired);

            if (string.IsNullOrWhiteSpace(dto.CategoryName))
                return Result.Fail(Messages.CategoryNameRequired);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddProductCategoryAsync(ProductCategoryDTO dto)
        {
            var basicValidation = ValidateAddProductCategory(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (await ProductCategoryData.ExistsByName(dto.CategoryName))
                return Result.Fail(Messages.CategoryNameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateProductCategory(ProductCategoryDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.ProductCategoryDataRequired);

            if (dto.ProductCategoryID <= 0)
                return Result.Fail(Messages.InvalidProductCategoryID);

            if (string.IsNullOrWhiteSpace(dto.CategoryName))
                return Result.Fail(Messages.CategoryNameRequired);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateProductCategoryAsync(ProductCategoryDTO dto)
        {
            var basicValidation = ValidateUpdateProductCategory(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await ProductCategoryData.Exists(dto.ProductCategoryID))
                return Result.Fail(Messages.ProductCategoryNotFound);

            if (await ProductCategoryData.ExistsByNameExcept(dto.CategoryName, dto.ProductCategoryID))
                return Result.Fail(Messages.CategoryNameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteProductCategoryAsync(int productCategoryId)
        {
            if (productCategoryId <= 0)
                return Result.Fail(Messages.InvalidProductCategoryID);

            if (!await ProductCategoryData.Exists(productCategoryId))
                return Result.Fail(Messages.ProductCategoryNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetProductCategoryAsync(int productCategoryId)
        {
            if (productCategoryId <= 0)
                return Result.Fail(Messages.InvalidProductCategoryID);

            if (!await ProductCategoryData.Exists(productCategoryId))
                return Result.Fail(Messages.ProductCategoryNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
