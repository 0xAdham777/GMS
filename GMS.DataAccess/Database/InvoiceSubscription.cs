namespace GMS.DataAccess.Database
{
    public class InvoiceSubscription
    {
        public int InvoiceSubscriptionID { get; set; }
        public int InvoiceID { get; set; }
        public int SubscriptionPlanID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public Invoice Invoice { get; set; } = null!;
        public SubscriptionPlan SubscriptionPlan { get; set; } = null!;
    }
}
