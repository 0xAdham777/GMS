using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Member;
using GMS.DataAccess.EntityData.Member;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class Member
    {
        public enMode Mode = enMode.AddNew;

        public int MemberID { get; set; }
        public int PersonID { get; set; }
        public string? RFIDTagCode { get; set; }
        public DateOnly JoinDate { get; set; }
        public bool IsActive { get; set; }

        public MemberDTO MDTO
        {
            get { return new MemberDTO(MemberID, PersonID, RFIDTagCode, JoinDate, IsActive); }
        }

        private readonly MemberDTO? _OldMemberDTO;
        private readonly CreateMemberDTO? _CreateMemberDTO;

        public Member(MemberDTO dto, enMode cMode = enMode.AddNew)
        {
            MemberID = dto.MemberID;
            PersonID = dto.PersonID;
            RFIDTagCode = dto.RFIDTagCode;
            JoinDate = dto.JoinDate;
            IsActive = dto.IsActive;

            if (cMode == enMode.Update)
            {
                _OldMemberDTO = new MemberDTO(dto.MemberID, dto.PersonID, dto.RFIDTagCode, dto.JoinDate, dto.IsActive);
            }

            Mode = cMode;
        }

        public Member(CreateMemberDTO dto)
        {
            _CreateMemberDTO = dto;
            PersonID = 0;
            RFIDTagCode = dto.RFIDTagCode;
            JoinDate = dto.JoinDate ?? DateOnly.FromDateTime(DateTime.Today);
            IsActive = dto.IsActive;
            Mode = enMode.AddNew;
        }

        private async Task<Result> _AddNewMember()
        {
            try
            {
                if (_CreateMemberDTO != null)
                {
                    using var context = new GymDbContext();
                    using var transaction = await context.Database.BeginTransactionAsync();
                    try
                    {
                        var person = new DataAccess.Database.Person
                        {
                            FirstName = _CreateMemberDTO.FirstName,
                            LastName = _CreateMemberDTO.LastName,
                            PhoneNumber = _CreateMemberDTO.PhoneNumber,
                            Email = _CreateMemberDTO.Email,
                            NationalID = _CreateMemberDTO.NationalID,
                            DateOfBirth = _CreateMemberDTO.DateOfBirth,
                            Gender = _CreateMemberDTO.Gender,
                            PicturePath = _CreateMemberDTO.PicturePath
                        };

                        await context.Persons.AddAsync(person);
                        await context.SaveChangesAsync();

                        var dbMember = new DataAccess.Database.Member
                        {
                            PersonID = person.PersonID,
                            RFIDTagCode = _CreateMemberDTO.RFIDTagCode,
                            JoinDate = _CreateMemberDTO.JoinDate ?? DateOnly.FromDateTime(DateTime.Today),
                            IsActive = _CreateMemberDTO.IsActive
                        };

                        await context.Members.AddAsync(dbMember);
                        await context.SaveChangesAsync();

                        var dbSubscription = new DataAccess.Database.Subscription
                        {
                            MemberID = dbMember.MemberID,
                            SubscriptionPlanID = _CreateMemberDTO.SubscriptionPlanID,
                            StartDate = _CreateMemberDTO.StartDate,
                            EndDate = _CreateMemberDTO.EndDate,
                            RemainingSessions = _CreateMemberDTO.RemainingSessions,
                            Status = _CreateMemberDTO.Status
                        };

                        await context.Subscriptions.AddAsync(dbSubscription);
                        await context.SaveChangesAsync();

                        var dbInvoice = new DataAccess.Database.Invoice
                        {
                            PersonID = person.PersonID,
                            CreatedByUserID = _CreateMemberDTO.CreatedByUserID,
                            InvoiceDate = _CreateMemberDTO.InvoiceDate,
                            TotalAmount = _CreateMemberDTO.TotalAmount,
                            DiscountAmount = _CreateMemberDTO.DiscountAmount
                        };

                        await context.Invoices.AddAsync(dbInvoice);
                        await context.SaveChangesAsync();

                        var dbInvoiceSubscription = new DataAccess.Database.InvoiceSubscription
                        {
                            InvoiceID = dbInvoice.InvoiceID,
                            SubscriptionPlanID = _CreateMemberDTO.SubscriptionPlanID,
                            Quantity = _CreateMemberDTO.Quantity,
                            UnitPrice = _CreateMemberDTO.UnitPrice
                        };

                        await context.InvoiceSubscriptions.AddAsync(dbInvoiceSubscription);
                        await context.SaveChangesAsync();

                        var dbPayment = new DataAccess.Database.Payment
                        {
                            InvoiceID = dbInvoice.InvoiceID,
                            PaymentAmount = _CreateMemberDTO.PaymentAmount,
                            PaymentDate = _CreateMemberDTO.PaymentDate
                        };

                        await context.Payments.AddAsync(dbPayment);
                        await context.SaveChangesAsync();

                        await transaction.CommitAsync();

                        MemberID = dbMember.MemberID;
                        PersonID = person.PersonID;
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        return Result.Fail(Messages.ExceptionError);
                    }
                }
                else
                {
                    MemberID = await MemberData.AddNewMember(MDTO);

                    if (MemberID <= 0)
                        return Result.Fail(Messages.OperationFailed);
                }
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.MemberAdded, MemberID);
        }

        private async Task<Result> _UpdateMember()
        {
            try
            {
                bool updated = await MemberData.UpdateMember(MDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.MemberUpdated);
        }

        public static async Task<List<MemberDTO>> GetAllMembers()
        {
            return await MemberData.GetAllMembers();
        }

        public static async Task<List<MemberDTO>> Search(string value)
        {
            return await MemberData.Search(value);
        }

        public static async Task<Member?> Find(int memberId)
        {
            var dto = await MemberData.GetMemberById(memberId);

            if (dto != null)
                return new Member(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:

                    result = await _AddNewMember();

                    if (result.Success)
                        Mode = enMode.Update;

                    return result;

                case enMode.Update:

                    result = await _UpdateMember();

                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int memberId)
        {
            try
            {
                bool deleted = await MemberData.DeleteMember(memberId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.MemberDeleted);
        }

        public static async Task<bool> Exists(int memberId)
        {
            return await MemberData.Exists(memberId);
        }

        public static async Task<Result<CanAccessDTO>> CanAccess(int memberId)
        {
            try
            {
                var (isActive, hasActiveSub, hasRemaining) = await MemberData.CanMemberAccessData(memberId);

                var deniedReasons = new List<string>();
                if (!isActive)
                    deniedReasons.Add(Messages.MemberAccountDeactivated);
                if (!hasActiveSub)
                    deniedReasons.Add(Messages.NoActiveSubscription);
                if (!hasRemaining)
                    deniedReasons.Add(Messages.NoRemainingSessions);

                var canAccess = isActive && hasActiveSub && hasRemaining;

                return Result<CanAccessDTO>.Ok(Messages.OperationSucceeded, new CanAccessDTO
                {
                    MemberID = memberId,
                    CanAccess = canAccess,
                    Reason = canAccess ? null : string.Join(" ", deniedReasons)
                });
            }
            catch
            {
                return Result<CanAccessDTO>.Fail(Messages.ExceptionError);
            }
        }

        public static async Task<(List<MemberDTO> Items, int TotalCount)> GetMembersPage(int pageNumber, int pageSize)
        {
            return await MemberData.GetMembersPage(pageNumber, pageSize);
        }
    }
}
