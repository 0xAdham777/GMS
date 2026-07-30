using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.TrainingSession;
using GMS.DataAccess.EntityData.TrainingSession;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class TrainingSession
    {
        public enMode Mode = enMode.AddNew;

        public int TrainingSessionID { get; set; }
        public int CoachID { get; set; }
        public SessionType SessionType { get; set; }
        public string SessionName { get; set; } = string.Empty;
        public DateOnly SessionDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int Capacity { get; set; }
        public string? Description { get; set; }

        public TrainingSessionDTO TSDTO
        {
            get { return new TrainingSessionDTO(TrainingSessionID, CoachID, SessionType, SessionName, SessionDate, StartTime, EndTime, Capacity, Description); }
        }

        private readonly TrainingSessionDTO? _OldTrainingSessionDTO;

        public TrainingSession(TrainingSessionDTO dto, enMode cMode = enMode.AddNew)
        {
            TrainingSessionID = dto.TrainingSessionID;
            CoachID = dto.CoachID;
            SessionType = dto.SessionType;
            SessionName = dto.SessionName;
            SessionDate = dto.SessionDate;
            StartTime = dto.StartTime;
            EndTime = dto.EndTime;
            Capacity = dto.Capacity;
            Description = dto.Description;

            if (cMode == enMode.Update)
            {
                _OldTrainingSessionDTO = new TrainingSessionDTO(dto.TrainingSessionID, dto.CoachID, dto.SessionType,
                    dto.SessionName, dto.SessionDate, dto.StartTime, dto.EndTime, dto.Capacity, dto.Description);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewTrainingSession()
        {
            try
            {
                TrainingSessionID = await TrainingSessionData.AddNewTrainingSession(TSDTO);

                if (TrainingSessionID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.TrainingSessionAdded, TrainingSessionID);
        }

        private async Task<Result> _UpdateTrainingSession()
        {
            try
            {
                bool updated = await TrainingSessionData.UpdateTrainingSession(TSDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.TrainingSessionUpdated);
        }

        public static async Task<List<TrainingSessionDTO>> GetAllTrainingSessions()
        {
            return await TrainingSessionData.GetAllTrainingSessions();
        }

        public static async Task<List<TrainingSessionDTO>> Search(string value)
        {
            return await TrainingSessionData.Search(value);
        }

        public static async Task<TrainingSession?> Find(int trainingSessionId)
        {
            var dto = await TrainingSessionData.GetTrainingSessionById(trainingSessionId);

            if (dto != null)
                return new TrainingSession(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewTrainingSession();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateTrainingSession();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int trainingSessionId)
        {
            try
            {
                bool deleted = await TrainingSessionData.DeleteTrainingSession(trainingSessionId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.TrainingSessionDeleted);
        }

        public static async Task<bool> Exists(int trainingSessionId)
        {
            return await TrainingSessionData.Exists(trainingSessionId);
        }

        public static async Task<(List<TrainingSessionDTO> Items, int TotalCount)> GetTrainingSessionsPage(int pageNumber, int pageSize)
        {
            return await TrainingSessionData.GetTrainingSessionsPage(pageNumber, pageSize);
        }
    }
}
