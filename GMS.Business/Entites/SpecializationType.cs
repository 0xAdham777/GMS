using GMS.Business.Common;
using GMS.DataAccess.DTOs.SpecializationType;
using GMS.DataAccess.EntityData.SpecializationType;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class SpecializationType
    {
        public enMode Mode = enMode.AddNew;

        public int SpecializationTypeID { get; set; }
        public string SpecializationName { get; set; } = string.Empty;
        public string? Description { get; set; }

        public SpecializationTypeDTO STDTO
        {
            get { return new SpecializationTypeDTO(SpecializationTypeID, SpecializationName, Description); }
        }

        private readonly SpecializationTypeDTO? _OldSpecializationTypeDTO;

        public SpecializationType(SpecializationTypeDTO dto, enMode cMode = enMode.AddNew)
        {
            SpecializationTypeID = dto.SpecializationTypeID;
            SpecializationName = dto.SpecializationName;
            Description = dto.Description;

            if (cMode == enMode.Update)
            {
                _OldSpecializationTypeDTO = new SpecializationTypeDTO(dto.SpecializationTypeID, dto.SpecializationName, dto.Description);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewSpecializationType()
        {
            try
            {
                SpecializationTypeID = await SpecializationTypeData.AddNewSpecializationType(STDTO);

                if (SpecializationTypeID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.SpecializationTypeAdded, SpecializationTypeID);
        }

        private async Task<Result> _UpdateSpecializationType()
        {
            try
            {
                bool updated = await SpecializationTypeData.UpdateSpecializationType(STDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.SpecializationTypeUpdated);
        }

        public static async Task<List<SpecializationTypeDTO>> GetAllSpecializationTypes()
        {
            return await SpecializationTypeData.GetAllSpecializationTypes();
        }

        public static async Task<SpecializationType?> Find(int specializationTypeId)
        {
            var dto = await SpecializationTypeData.GetSpecializationTypeById(specializationTypeId);

            if (dto != null)
                return new SpecializationType(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewSpecializationType();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateSpecializationType();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int specializationTypeId)
        {
            try
            {
                bool deleted = await SpecializationTypeData.DeleteSpecializationType(specializationTypeId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.SpecializationTypeDeleted);
        }

        public static async Task<bool> Exists(int specializationTypeId)
        {
            return await SpecializationTypeData.Exists(specializationTypeId);
        }

        public static async Task<(List<SpecializationTypeDTO> Items, int TotalCount)> GetSpecializationTypesPage(int pageNumber, int pageSize)
        {
            return await SpecializationTypeData.GetSpecializationTypesPage(pageNumber, pageSize);
        }
    }
}
