namespace GMS.DataAccess.DTOs.Payment
{
    public class UpdatePaymentDTO
    {
        public int PaymentID { get; set; }
        public int InvoiceID { get; set; }
        public decimal PaymentAmount { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
