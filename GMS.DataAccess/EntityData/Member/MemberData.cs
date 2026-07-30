using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Member;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.Member
{
    public static class MemberData
    {
        public static async Task<MemberDTO?> GetMemberById(int memberId)
        {
            using var context = new GymDbContext();

            return await context.Members
                .Where(m => m.MemberID == memberId)
                .Select(m => new MemberDTO(m.MemberID, m.PersonID, m.RFIDTagCode, m.JoinDate, m.IsActive))
                .FirstOrDefaultAsync();
        }

        public static async Task<List<MemberDTO>> GetAllMembers()
        {
            using var context = new GymDbContext();

            return await context.Members
                .Select(m => new MemberDTO(m.MemberID, m.PersonID, m.RFIDTagCode, m.JoinDate, m.IsActive))
                .ToListAsync();
        }

        public static async Task<int> AddNewMember(MemberDTO dto)
        {
            using var context = new GymDbContext();

            var member = new Database.Member
            {
                PersonID = dto.PersonID,
                RFIDTagCode = dto.RFIDTagCode,
                JoinDate = dto.JoinDate,
                IsActive = dto.IsActive
            };

            await context.Members.AddAsync(member);
            await context.SaveChangesAsync();

            return member.MemberID;
        }

        public static async Task<bool> UpdateMember(MemberDTO dto)
        {
            using var context = new GymDbContext();

            var member = await context.Members.FindAsync(dto.MemberID);

            if (member == null)
                return false;

            member.PersonID = dto.PersonID;
            member.RFIDTagCode = dto.RFIDTagCode;
            member.JoinDate = dto.JoinDate;
            member.IsActive = dto.IsActive;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteMember(int memberId)
        {
            using var context = new GymDbContext();

            var member = await context.Members.FirstOrDefaultAsync(m => m.MemberID == memberId);

            if (member == null)
                return false;

            context.Members.Remove(member);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int memberId)
        {
            using var context = new GymDbContext();
            return await context.Members.AnyAsync(m => m.MemberID == memberId);
        }

        public static async Task<bool> ExistsByPersonId(int personId)
        {
            using var context = new GymDbContext();
            return await context.Members.AnyAsync(m => m.PersonID == personId);
        }

        public static async Task<bool> ExistsByPersonIdExcept(int personId, int memberId)
        {
            using var context = new GymDbContext();
            return await context.Members.AnyAsync(m => m.PersonID == personId && m.MemberID != memberId);
        }

        public static async Task<bool> ExistsByRFIDTagCode(string rfidTagCode)
        {
            using var context = new GymDbContext();
            return await context.Members.AnyAsync(m => m.RFIDTagCode == rfidTagCode);
        }

        public static async Task<bool> ExistsByRFIDTagCodeExcept(string rfidTagCode, int memberId)
        {
            using var context = new GymDbContext();
            return await context.Members.AnyAsync(m => m.RFIDTagCode == rfidTagCode && m.MemberID != memberId);
        }

        public static async Task<bool> IsValidPerson(int personId)
        {
            using var context = new GymDbContext();
            return await context.Persons.AnyAsync(p => p.PersonID == personId);
        }

        public static async Task<(bool IsActive, bool HasActiveSubscription, bool HasRemainingSessions)> CanMemberAccessData(int memberId)
        {
            using var context = new GymDbContext();

            var member = await context.Members
                .Where(m => m.MemberID == memberId)
                .Select(m => m.IsActive)
                .FirstOrDefaultAsync();

            if (member == default)
                return (false, false, false);

            var today = DateOnly.FromDateTime(DateTime.Today);

            var subData = await context.Subscriptions
                .Where(s => s.MemberID == memberId
                         && s.Status == Global.Enums.SubscriptionStatus.Active
                         && s.EndDate >= today)
                .OrderByDescending(s => s.EndDate)
                .Select(s => new
                {
                    s.RemainingSessions,
                    IsSessionBased = s.SubscriptionPlan.NumberOfSessions > 0
                })
                .FirstOrDefaultAsync();

            if (subData == null)
                return (member, false, false);

            bool hasRemaining = !subData.IsSessionBased || subData.RemainingSessions > 0;

            return (member, true, hasRemaining);
        }

        public static async Task<List<MemberDTO>> Search(string value)
        {
            using var context = new GymDbContext();

            var searchValue = value.Trim().ToLower();

            return await context.Members
                .Where(m =>
                    (m.RFIDTagCode != null && m.RFIDTagCode.ToLower().Contains(searchValue))
                )
                .Select(m => new MemberDTO(m.MemberID, m.PersonID, m.RFIDTagCode, m.JoinDate, m.IsActive))
                .ToListAsync();
        }

        public static async Task<(List<MemberDTO> Items, int TotalCount)> GetMembersPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.Members.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.MemberID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new MemberDTO(e.MemberID, e.PersonID, e.RFIDTagCode, e.JoinDate, e.IsActive))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
