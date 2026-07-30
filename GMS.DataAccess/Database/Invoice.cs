namespace GMS.DataAccess.Database
{
    public class Invoice
    {
        public int InvoiceID { get; set; }
        public int? PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }

        public Person? Person { get; set; }
        public User CreatedByUser { get; set; } = null!;
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
