using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.Database
{
    public class Subscription
    {
        public int SubscriptionID { get; set; }
        public int MemberID { get; set; }
        public int SubscriptionPlanID { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int RemainingSessions { get; set; }
        public SubscriptionStatus Status { get; set; }

        public Member Member { get; set; } = null!;
        public SubscriptionPlan SubscriptionPlan { get; set; } = null!;
    }
}
