namespace GMS.DataAccess.Database
{
    public class Payment
    {
        public int PaymentID { get; set; }
        public int InvoiceID { get; set; }
        public decimal PaymentAmount { get; set; }
        public DateTime PaymentDate { get; set; }

        public Invoice Invoice { get; set; } = null!;
    }
}
