namespace GMS.DataAccess.DTOs.ProductCategory
{
    public class ProductCategoryDTO
    {
        public int ProductCategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }

        public ProductCategoryDTO() { }

        public ProductCategoryDTO(int productCategoryID, string categoryName, string? description)
        {
            ProductCategoryID = productCategoryID;
            CategoryName = categoryName;
            Description = description;
        }
    }
}
