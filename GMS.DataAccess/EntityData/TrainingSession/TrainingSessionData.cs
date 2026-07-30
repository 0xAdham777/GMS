using GMS.DataAccess.Database;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.TrainingSession;
using GMS.DataAccess.Global.Enums;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.TrainingSession
{
    public static class TrainingSessionData
    {
        public static async Task<TrainingSessionDTO?> GetTrainingSessionById(int trainingSessionId)
        {
            using var context = new GymDbContext();

            var trainingSession = await context.TrainingSessions
                .Where(t => t.TrainingSessionID == trainingSessionId)
                .Select(t => new TrainingSessionDTO(
                    t.TrainingSessionID,
                    t.CoachID,
                    t.SessionType,
                    t.SessionName,
                    t.SessionDate,
                    t.StartTime,
                    t.EndTime,
                    t.Capacity,
                    t.Description
                ))
                .FirstOrDefaultAsync();

            return trainingSession;
        }

        public static async Task<List<TrainingSessionDTO>> GetAllTrainingSessions()
        {
            using var context = new GymDbContext();

            return await context.TrainingSessions
                .Select(t => new TrainingSessionDTO(
                    t.TrainingSessionID,
                    t.CoachID,
                    t.SessionType,
                    t.SessionName,
                    t.SessionDate,
                    t.StartTime,
                    t.EndTime,
                    t.Capacity,
                    t.Description
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewTrainingSession(TrainingSessionDTO dto)
        {
            using var context = new GymDbContext();

            var trainingSession = new Database.TrainingSession
            {
                CoachID = dto.CoachID,
                SessionType = dto.SessionType,
                SessionName = dto.SessionName,
                SessionDate = dto.SessionDate,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Capacity = dto.Capacity,
                Description = dto.Description
            };

            await context.TrainingSessions.AddAsync(trainingSession);
            await context.SaveChangesAsync();

            return trainingSession.TrainingSessionID;
        }

        public static async Task<bool> UpdateTrainingSession(TrainingSessionDTO dto)
        {
            using var context = new GymDbContext();

            var trainingSession = await context.TrainingSessions.FindAsync(dto.TrainingSessionID);

            if (trainingSession == null)
                return false;

            trainingSession.CoachID = dto.CoachID;
            trainingSession.SessionType = dto.SessionType;
            trainingSession.SessionName = dto.SessionName;
            trainingSession.SessionDate = dto.SessionDate;
            trainingSession.StartTime = dto.StartTime;
            trainingSession.EndTime = dto.EndTime;
            trainingSession.Capacity = dto.Capacity;
            trainingSession.Description = dto.Description;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteTrainingSession(int trainingSessionId)
        {
            using var context = new GymDbContext();

            var trainingSession = await context.TrainingSessions.FirstOrDefaultAsync(t => t.TrainingSessionID == trainingSessionId);

            if (trainingSession == null)
                return false;

            context.TrainingSessions.Remove(trainingSession);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int trainingSessionId)
        {
            using var context = new GymDbContext();
            return await context.TrainingSessions.AnyAsync(t => t.TrainingSessionID == trainingSessionId);
        }

        public static async Task<int> GetCurrentMemberCount(int trainingSessionId)
        {
            using var context = new GymDbContext();
            return await context.TrainingSessionMembers
                .CountAsync(tsm => tsm.TrainingSessionID == trainingSessionId && tsm.Status == SessionMemberStatus.Confirmed);
        }

        public static async Task<List<TrainingSessionDTO>> Search(string value)
        {
            using var context = new GymDbContext();

            var searchValue = value.Trim().ToLower();

            return await context.TrainingSessions
                .Where(t =>
                    t.SessionName.ToLower().Contains(searchValue) ||
                    (t.Description != null && t.Description.ToLower().Contains(searchValue))
                )
                .Select(t => new TrainingSessionDTO(
                    t.TrainingSessionID,
                    t.CoachID,
                    t.SessionType,
                    t.SessionName,
                    t.SessionDate,
                    t.StartTime,
                    t.EndTime,
                    t.Capacity,
                    t.Description
                ))
                .ToListAsync();
        }

        public static async Task<(List<TrainingSessionDTO> Items, int TotalCount)> GetTrainingSessionsPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.TrainingSessions.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.TrainingSessionID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new TrainingSessionDTO(e.TrainingSessionID, e.CoachID, e.SessionType, e.SessionName, e.SessionDate, e.StartTime, e.EndTime, e.Capacity, e.Description))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
