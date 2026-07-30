namespace GMS.DataAccess.DTOs.ProductCategory
{
    public class CreateProductCategoryDTO
    {
        public int ProductCategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
