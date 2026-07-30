namespace GMS.DataAccess.Database
{
    public class Product
    {
        public int ProductID { get; set; }
        public int ProductCategoryID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int QuantityInStock { get; set; }
        public string? Description { get; set; }

        public ProductCategory ProductCategory { get; set; } = null!;
    }
}
