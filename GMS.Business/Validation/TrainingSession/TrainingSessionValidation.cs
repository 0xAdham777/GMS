using GMS.Business.Common;
using GMS.DataAccess.DTOs.TrainingSession;
using GMS.DataAccess.EntityData.TrainingSession;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Validation.TrainingSession
{
    public static class TrainingSessionValidation
    {
        public static Result ValidateAddTrainingSession(TrainingSessionDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.TrainingSessionDataRequired);

            if (dto.CoachID <= 0)
                return Result.Fail(Messages.InvalidCoachID);

            if (string.IsNullOrWhiteSpace(dto.SessionName))
                return Result.Fail(Messages.SessionNameRequired);

            if (dto.Capacity <= 0)
                return Result.Fail(Messages.TrainingSessionCapacityInvalid);

            if (dto.EndTime <= dto.StartTime)
                return Result.Fail(Messages.TrainingSessionTimeInvalid);

            if (!Enum.IsDefined(typeof(SessionType), dto.SessionType))
                return Result.Fail(Messages.InvalidSessionType);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateTrainingSession(TrainingSessionDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.TrainingSessionDataRequired);

            if (dto.TrainingSessionID <= 0)
                return Result.Fail(Messages.InvalidTrainingSessionID);

            if (dto.CoachID <= 0)
                return Result.Fail(Messages.InvalidCoachID);

            if (string.IsNullOrWhiteSpace(dto.SessionName))
                return Result.Fail(Messages.SessionNameRequired);

            if (dto.Capacity <= 0)
                return Result.Fail(Messages.TrainingSessionCapacityInvalid);

            if (dto.EndTime <= dto.StartTime)
                return Result.Fail(Messages.TrainingSessionTimeInvalid);

            if (!Enum.IsDefined(typeof(SessionType), dto.SessionType))
                return Result.Fail(Messages.InvalidSessionType);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateTrainingSessionAsync(TrainingSessionDTO dto)
        {
            var basicValidation = ValidateUpdateTrainingSession(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await TrainingSessionData.Exists(dto.TrainingSessionID))
                return Result.Fail(Messages.TrainingSessionNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteTrainingSessionAsync(int trainingSessionId)
        {
            if (trainingSessionId <= 0)
                return Result.Fail(Messages.InvalidTrainingSessionID);

            if (!await TrainingSessionData.Exists(trainingSessionId))
                return Result.Fail(Messages.TrainingSessionNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetTrainingSessionAsync(int trainingSessionId)
        {
            if (trainingSessionId <= 0)
                return Result.Fail(Messages.InvalidTrainingSessionID);

            if (!await TrainingSessionData.Exists(trainingSessionId))
                return Result.Fail(Messages.TrainingSessionNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
