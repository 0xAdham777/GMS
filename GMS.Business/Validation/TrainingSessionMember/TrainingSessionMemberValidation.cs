using GMS.Business.Common;
using GMS.DataAccess.DTOs.TrainingSessionMember;
using GMS.DataAccess.EntityData.TrainingSession;
using GMS.DataAccess.EntityData.TrainingSessionMember;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Validation.TrainingSessionMember
{
    public static class TrainingSessionMemberValidation
    {
        public static Result ValidateAddTrainingSessionMember(TrainingSessionMemberDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.TrainingSessionMemberDataRequired);

            if (dto.TrainingSessionID <= 0)
                return Result.Fail(Messages.InvalidTrainingSessionID);

            if (dto.MemberID <= 0)
                return Result.Fail(Messages.InvalidMemberID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddTrainingSessionMemberAsync(TrainingSessionMemberDTO dto)
        {
            var basicValidation = ValidateAddTrainingSessionMember(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await TrainingSessionData.Exists(dto.TrainingSessionID))
                return Result.Fail(Messages.TrainingSessionNotFound);

            if (await TrainingSessionMemberData.ExistsBySessionAndMember(dto.TrainingSessionID, dto.MemberID))
                return Result.Fail(Messages.TrainingSessionMemberAlreadyExists);

            var session = await TrainingSessionData.GetTrainingSessionById(dto.TrainingSessionID);
            if (session != null)
            {
                int currentCount = await TrainingSessionData.GetCurrentMemberCount(dto.TrainingSessionID);
                if (currentCount >= session.Capacity)
                    return Result.Fail(Messages.TrainingSessionFull);
            }

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateTrainingSessionMember(TrainingSessionMemberDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.TrainingSessionMemberDataRequired);

            if (dto.TrainingSessionMemberID <= 0)
                return Result.Fail(Messages.InvalidTrainingSessionMemberID);

            if (!Enum.IsDefined(typeof(SessionMemberStatus), dto.Status))
                return Result.Fail(Messages.InvalidSessionMemberStatus);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateTrainingSessionMemberAsync(TrainingSessionMemberDTO dto)
        {
            var basicValidation = ValidateUpdateTrainingSessionMember(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await TrainingSessionMemberData.Exists(dto.TrainingSessionMemberID))
                return Result.Fail(Messages.TrainingSessionMemberNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteTrainingSessionMemberAsync(int trainingSessionMemberId)
        {
            if (trainingSessionMemberId <= 0)
                return Result.Fail(Messages.InvalidTrainingSessionMemberID);

            if (!await TrainingSessionMemberData.Exists(trainingSessionMemberId))
                return Result.Fail(Messages.TrainingSessionMemberNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetTrainingSessionMemberAsync(int trainingSessionMemberId)
        {
            if (trainingSessionMemberId <= 0)
                return Result.Fail(Messages.InvalidTrainingSessionMemberID);

            if (!await TrainingSessionMemberData.Exists(trainingSessionMemberId))
                return Result.Fail(Messages.TrainingSessionMemberNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
