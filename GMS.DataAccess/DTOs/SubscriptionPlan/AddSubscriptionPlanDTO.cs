namespace GMS.DataAccess.DTOs.SubscriptionPlan
{
    public class AddSubscriptionPlanDTO
    {
        public string PlanName { get; set; } = string.Empty;
        public int DurationDays { get; set; }
        public int NumberOfSessions { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
    }
}
