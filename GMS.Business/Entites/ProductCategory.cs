using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.ProductCategory;
using GMS.DataAccess.EntityData.ProductCategory;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class ProductCategory
    {
        public enMode Mode = enMode.AddNew;

        public int ProductCategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }

        public ProductCategoryDTO PCDTO
        {
            get { return new ProductCategoryDTO(ProductCategoryID, CategoryName, Description); }
        }

        private readonly ProductCategoryDTO? _OldProductCategoryDTO;

        public ProductCategory(ProductCategoryDTO dto, enMode cMode = enMode.AddNew)
        {
            ProductCategoryID = dto.ProductCategoryID;
            CategoryName = dto.CategoryName;
            Description = dto.Description;

            if (cMode == enMode.Update)
            {
                _OldProductCategoryDTO = new ProductCategoryDTO(dto.ProductCategoryID, dto.CategoryName, dto.Description);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewProductCategory()
        {
            try
            {
                ProductCategoryID = await ProductCategoryData.AddNewProductCategory(PCDTO);

                if (ProductCategoryID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.ProductCategoryAdded, ProductCategoryID);
        }

        private async Task<Result> _UpdateProductCategory()
        {
            try
            {
                bool updated = await ProductCategoryData.UpdateProductCategory(PCDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.ProductCategoryUpdated);
        }

        public static async Task<List<ProductCategoryDTO>> GetAllProductCategories()
        {
            return await ProductCategoryData.GetAllProductCategories();
        }

        public static async Task<List<ProductCategoryDTO>> Search(string value)
        {
            return await ProductCategoryData.Search(value);
        }

        public static async Task<ProductCategory?> Find(int productCategoryId)
        {
            var dto = await ProductCategoryData.GetProductCategoryById(productCategoryId);

            if (dto != null)
                return new ProductCategory(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:

                    result = await _AddNewProductCategory();

                    if (result.Success)
                        Mode = enMode.Update;

                    return result;

                case enMode.Update:

                    result = await _UpdateProductCategory();

                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int productCategoryId)
        {
            try
            {
                bool deleted = await ProductCategoryData.DeleteProductCategory(productCategoryId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.ProductCategoryDeleted);
        }

        public static async Task<bool> Exists(int productCategoryId)
        {
            return await ProductCategoryData.Exists(productCategoryId);
        }

        public static async Task<(List<ProductCategoryDTO> Items, int TotalCount)> GetProductCategoriesPage(int pageNumber, int pageSize)
        {
            return await ProductCategoryData.GetProductCategoriesPage(pageNumber, pageSize);
        }
    }
}
