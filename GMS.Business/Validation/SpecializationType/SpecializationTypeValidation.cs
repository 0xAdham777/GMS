using GMS.Business.Common;
using GMS.DataAccess.DTOs.SpecializationType;
using GMS.DataAccess.EntityData.SpecializationType;

namespace GMS.Business.Validation.SpecializationType
{
    public static class SpecializationTypeValidation
    {
        public static Result ValidateAddSpecializationType(SpecializationTypeDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.SpecializationTypeDataRequired);

            if (string.IsNullOrWhiteSpace(dto.SpecializationName))
                return Result.Fail(Messages.SpecializationNameRequired);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddSpecializationTypeAsync(SpecializationTypeDTO dto)
        {
            var basicValidation = ValidateAddSpecializationType(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (await SpecializationTypeData.ExistsByName(dto.SpecializationName))
                return Result.Fail(Messages.SpecializationNameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateSpecializationType(SpecializationTypeDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.SpecializationTypeDataRequired);

            if (dto.SpecializationTypeID <= 0)
                return Result.Fail(Messages.InvalidSpecializationTypeID);

            if (string.IsNullOrWhiteSpace(dto.SpecializationName))
                return Result.Fail(Messages.SpecializationNameRequired);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateSpecializationTypeAsync(SpecializationTypeDTO dto)
        {
            var basicValidation = ValidateUpdateSpecializationType(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await SpecializationTypeData.Exists(dto.SpecializationTypeID))
                return Result.Fail(Messages.SpecializationTypeNotFound);

            if (await SpecializationTypeData.ExistsByNameExcept(dto.SpecializationName, dto.SpecializationTypeID))
                return Result.Fail(Messages.SpecializationNameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteSpecializationTypeAsync(int specializationTypeId)
        {
            if (specializationTypeId <= 0)
                return Result.Fail(Messages.InvalidSpecializationTypeID);

            if (!await SpecializationTypeData.Exists(specializationTypeId))
                return Result.Fail(Messages.SpecializationTypeNotFound);

            if (await SpecializationTypeData.IsReferencedByCoachSpecializations(specializationTypeId))
                return Result.Fail(Messages.SpecializationTypeStillReferenced);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetSpecializationTypeAsync(int specializationTypeId)
        {
            if (specializationTypeId <= 0)
                return Result.Fail(Messages.InvalidSpecializationTypeID);

            if (!await SpecializationTypeData.Exists(specializationTypeId))
                return Result.Fail(Messages.SpecializationTypeNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
