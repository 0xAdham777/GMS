namespace GMS.DataAccess.DTOs.Payment
{
    public class PaymentDTO
    {
        public int PaymentID { get; set; }
        public int InvoiceID { get; set; }
        public decimal PaymentAmount { get; set; }
        public DateTime PaymentDate { get; set; }

        public PaymentDTO() { }

        public PaymentDTO(int paymentID, int invoiceID, decimal paymentAmount, DateTime paymentDate)
        {
            PaymentID = paymentID;
            InvoiceID = invoiceID;
            PaymentAmount = paymentAmount;
            PaymentDate = paymentDate;
        }
    }
}
