using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.DTOs.Subscription
{
    public class CreateSubscriptionDTO
    {
        public int MemberID { get; set; }
        public int SubscriptionPlanID { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int RemainingSessions { get; set; }
        public SubscriptionStatus Status { get; set; }

        public int? PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
