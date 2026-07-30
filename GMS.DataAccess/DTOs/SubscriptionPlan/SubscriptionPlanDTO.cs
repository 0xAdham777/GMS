namespace GMS.DataAccess.DTOs.SubscriptionPlan
{
    public class SubscriptionPlanDTO
    {
        public int SubscriptionPlanID { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public int DurationDays { get; set; }
        public int NumberOfSessions { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }

        public SubscriptionPlanDTO() { }

        public SubscriptionPlanDTO(int subscriptionPlanID, string planName, int durationDays,
            int numberOfSessions, decimal price, string? description)
        {
            SubscriptionPlanID = subscriptionPlanID;
            PlanName = planName;
            DurationDays = durationDays;
            NumberOfSessions = numberOfSessions;
            Price = price;
            Description = description;
        }
    }
}
