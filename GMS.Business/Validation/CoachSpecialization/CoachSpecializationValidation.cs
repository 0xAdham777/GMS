using GMS.Business.Common;
using GMS.DataAccess.DTOs.CoachSpecialization;
using GMS.DataAccess.EntityData.CoachSpecialization;

namespace GMS.Business.Validation.CoachSpecialization
{
    public static class CoachSpecializationValidation
    {
        public static Result ValidateAddCoachSpecialization(CoachSpecializationDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.CoachSpecializationDataRequired);

            if (dto.CoachID <= 0)
                return Result.Fail(Messages.InvalidCoachID);

            if (dto.SpecializationTypeID <= 0)
                return Result.Fail(Messages.InvalidSpecializationTypeID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddCoachSpecializationAsync(CoachSpecializationDTO dto)
        {
            var basicValidation = ValidateAddCoachSpecialization(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await CoachSpecializationData.IsValidCoach(dto.CoachID))
                return Result.Fail(Messages.CoachNotFound);

            if (!await CoachSpecializationData.IsValidSpecializationType(dto.SpecializationTypeID))
                return Result.Fail(Messages.SpecializationTypeNotFound);

            if (await CoachSpecializationData.ExistsByCoachAndSpecialization(dto.CoachID, dto.SpecializationTypeID))
                return Result.Fail(Messages.CoachSpecializationAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateCoachSpecialization(CoachSpecializationDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.CoachSpecializationDataRequired);

            if (dto.CoachSpecializationID <= 0)
                return Result.Fail(Messages.InvalidCoachSpecializationID);

            if (dto.CoachID <= 0)
                return Result.Fail(Messages.InvalidCoachID);

            if (dto.SpecializationTypeID <= 0)
                return Result.Fail(Messages.InvalidSpecializationTypeID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateCoachSpecializationAsync(CoachSpecializationDTO dto)
        {
            var basicValidation = ValidateUpdateCoachSpecialization(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await CoachSpecializationData.Exists(dto.CoachSpecializationID))
                return Result.Fail(Messages.CoachSpecializationNotFound);

            if (!await CoachSpecializationData.IsValidCoach(dto.CoachID))
                return Result.Fail(Messages.CoachNotFound);

            if (!await CoachSpecializationData.IsValidSpecializationType(dto.SpecializationTypeID))
                return Result.Fail(Messages.SpecializationTypeNotFound);

            if (await CoachSpecializationData.ExistsByCoachAndSpecializationExcept(dto.CoachID, dto.SpecializationTypeID, dto.CoachSpecializationID))
                return Result.Fail(Messages.CoachSpecializationAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteCoachSpecializationAsync(int coachSpecializationId)
        {
            if (coachSpecializationId <= 0)
                return Result.Fail(Messages.InvalidCoachSpecializationID);

            if (!await CoachSpecializationData.Exists(coachSpecializationId))
                return Result.Fail(Messages.CoachSpecializationNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetCoachSpecializationAsync(int coachSpecializationId)
        {
            if (coachSpecializationId <= 0)
                return Result.Fail(Messages.InvalidCoachSpecializationID);

            if (!await CoachSpecializationData.Exists(coachSpecializationId))
                return Result.Fail(Messages.CoachSpecializationNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
