namespace GMS.DataAccess.DTOs.Product
{
    public class CreateProductDTO
    {
        public int ProductID { get; set; }
        public int ProductCategoryID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int QuantityInStock { get; set; }
        public string? Description { get; set; }
    }
}
