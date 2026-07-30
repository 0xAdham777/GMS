using GMS.DataAccess.Database;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.TrainingSessionMember;
using GMS.DataAccess.Global.Enums;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.TrainingSessionMember
{
    public static class TrainingSessionMemberData
    {
        public static async Task<TrainingSessionMemberDTO?> GetTrainingSessionMemberById(int trainingSessionMemberId)
        {
            using var context = new GymDbContext();

            var trainingSessionMember = await context.TrainingSessionMembers
                .Where(tsm => tsm.TrainingSessionMemberID == trainingSessionMemberId)
                .Select(tsm => new TrainingSessionMemberDTO(
                    tsm.TrainingSessionMemberID,
                    tsm.TrainingSessionID,
                    tsm.MemberID,
                    tsm.JoinDate,
                    tsm.Status
                ))
                .FirstOrDefaultAsync();

            return trainingSessionMember;
        }

        public static async Task<List<TrainingSessionMemberDTO>> GetAllTrainingSessionMembers()
        {
            using var context = new GymDbContext();

            return await context.TrainingSessionMembers
                .Select(tsm => new TrainingSessionMemberDTO(
                    tsm.TrainingSessionMemberID,
                    tsm.TrainingSessionID,
                    tsm.MemberID,
                    tsm.JoinDate,
                    tsm.Status
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewTrainingSessionMember(TrainingSessionMemberDTO dto)
        {
            using var context = new GymDbContext();

            var trainingSessionMember = new Database.TrainingSessionMember
            {
                TrainingSessionID = dto.TrainingSessionID,
                MemberID = dto.MemberID,
                JoinDate = dto.JoinDate,
                Status = dto.Status
            };

            await context.TrainingSessionMembers.AddAsync(trainingSessionMember);
            await context.SaveChangesAsync();

            return trainingSessionMember.TrainingSessionMemberID;
        }

        public static async Task<bool> UpdateTrainingSessionMember(TrainingSessionMemberDTO dto)
        {
            using var context = new GymDbContext();

            var trainingSessionMember = await context.TrainingSessionMembers.FindAsync(dto.TrainingSessionMemberID);

            if (trainingSessionMember == null)
                return false;

            trainingSessionMember.Status = dto.Status;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteTrainingSessionMember(int trainingSessionMemberId)
        {
            using var context = new GymDbContext();

            var trainingSessionMember = await context.TrainingSessionMembers.FirstOrDefaultAsync(tsm => tsm.TrainingSessionMemberID == trainingSessionMemberId);

            if (trainingSessionMember == null)
                return false;

            context.TrainingSessionMembers.Remove(trainingSessionMember);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int trainingSessionMemberId)
        {
            using var context = new GymDbContext();
            return await context.TrainingSessionMembers.AnyAsync(tsm => tsm.TrainingSessionMemberID == trainingSessionMemberId);
        }

        public static async Task<bool> ExistsBySessionAndMember(int trainingSessionId, int memberId)
        {
            using var context = new GymDbContext();
            return await context.TrainingSessionMembers.AnyAsync(tsm => tsm.TrainingSessionID == trainingSessionId && tsm.MemberID == memberId);
        }

        public static async Task<bool> ExistsBySessionAndMemberExcept(int trainingSessionId, int memberId, int trainingSessionMemberId)
        {
            using var context = new GymDbContext();
            return await context.TrainingSessionMembers.AnyAsync(tsm => tsm.TrainingSessionID == trainingSessionId && tsm.MemberID == memberId && tsm.TrainingSessionMemberID != trainingSessionMemberId);
        }

        public static async Task<List<TrainingSessionMemberDTO>> GetByTrainingSessionId(int trainingSessionId)
        {
            using var context = new GymDbContext();

            return await context.TrainingSessionMembers
                .Where(tsm => tsm.TrainingSessionID == trainingSessionId)
                .Select(tsm => new TrainingSessionMemberDTO(
                    tsm.TrainingSessionMemberID,
                    tsm.TrainingSessionID,
                    tsm.MemberID,
                    tsm.JoinDate,
                    tsm.Status
                ))
                .ToListAsync();
        }

        public static async Task<List<TrainingSessionMemberDTO>> GetByMemberId(int memberId)
        {
            using var context = new GymDbContext();

            return await context.TrainingSessionMembers
                .Where(tsm => tsm.MemberID == memberId)
                .Select(tsm => new TrainingSessionMemberDTO(
                    tsm.TrainingSessionMemberID,
                    tsm.TrainingSessionID,
                    tsm.MemberID,
                    tsm.JoinDate,
                    tsm.Status
                ))
                .ToListAsync();
        }

        public static async Task<(List<TrainingSessionMemberDTO> Items, int TotalCount)> GetTrainingSessionMembersPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.TrainingSessionMembers.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.TrainingSessionMemberID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new TrainingSessionMemberDTO(e.TrainingSessionMemberID, e.TrainingSessionID, e.MemberID, e.JoinDate, e.Status))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
