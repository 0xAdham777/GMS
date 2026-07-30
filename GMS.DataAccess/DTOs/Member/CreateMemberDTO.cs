using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.DTOs.Member
{
    public class CreateMemberDTO
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? NationalID { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? PicturePath { get; set; }
        public string? RFIDTagCode { get; set; }
        public DateOnly? JoinDate { get; set; }
        public bool IsActive { get; set; } = true;

        public int SubscriptionPlanID { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int RemainingSessions { get; set; }
        public SubscriptionStatus Status { get; set; }

        public int CreatedByUserID { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal PaymentAmount { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
