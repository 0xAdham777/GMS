namespace GMS.DataAccess.DTOs.Product
{
    public class ProductDTO
    {
        public int ProductID { get; set; }
        public int ProductCategoryID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int QuantityInStock { get; set; }
        public string? Description { get; set; }

        public ProductDTO() { }

        public ProductDTO(int productID, int productCategoryID, string productName,
            decimal purchasePrice, decimal sellingPrice, int quantityInStock, string? description)
        {
            ProductID = productID;
            ProductCategoryID = productCategoryID;
            ProductName = productName;
            PurchasePrice = purchasePrice;
            SellingPrice = sellingPrice;
            QuantityInStock = quantityInStock;
            Description = description;
        }
    }
}
