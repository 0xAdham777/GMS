using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.DTOs.Subscription
{
    public class SubscriptionDTO
    {
        public int SubscriptionID { get; set; }
        public int MemberID { get; set; }
        public int SubscriptionPlanID { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int RemainingSessions { get; set; }
        public SubscriptionStatus Status { get; set; }

        public SubscriptionDTO() { }

        public SubscriptionDTO(int subscriptionID, int memberID, int subscriptionPlanID,
            DateOnly startDate, DateOnly endDate, int remainingSessions, SubscriptionStatus status)
        {
            SubscriptionID = subscriptionID;
            MemberID = memberID;
            SubscriptionPlanID = subscriptionPlanID;
            StartDate = startDate;
            EndDate = endDate;
            RemainingSessions = remainingSessions;
            Status = status;
        }
    }
}
