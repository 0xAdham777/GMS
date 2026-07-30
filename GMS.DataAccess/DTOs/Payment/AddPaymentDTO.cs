namespace GMS.DataAccess.DTOs.Payment
{
    public class AddPaymentDTO
    {
        public int InvoiceID { get; set; }
        public decimal PaymentAmount { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
