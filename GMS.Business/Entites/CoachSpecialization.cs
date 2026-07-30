using GMS.Business.Common;
using GMS.DataAccess.DTOs.CoachSpecialization;
using GMS.DataAccess.EntityData.CoachSpecialization;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class CoachSpecialization
    {
        public enMode Mode = enMode.AddNew;

        public int CoachSpecializationID { get; set; }
        public int CoachID { get; set; }
        public int SpecializationTypeID { get; set; }

        public CoachSpecializationDTO CSDTO
        {
            get { return new CoachSpecializationDTO(CoachSpecializationID, CoachID, SpecializationTypeID); }
        }

        private readonly CoachSpecializationDTO? _OldCoachSpecializationDTO;

        public CoachSpecialization(CoachSpecializationDTO dto, enMode cMode = enMode.AddNew)
        {
            CoachSpecializationID = dto.CoachSpecializationID;
            CoachID = dto.CoachID;
            SpecializationTypeID = dto.SpecializationTypeID;

            if (cMode == enMode.Update)
            {
                _OldCoachSpecializationDTO = new CoachSpecializationDTO(dto.CoachSpecializationID, dto.CoachID, dto.SpecializationTypeID);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewCoachSpecialization()
        {
            try
            {
                CoachSpecializationID = await CoachSpecializationData.AddNewCoachSpecialization(CSDTO);

                if (CoachSpecializationID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.CoachSpecializationAdded, CoachSpecializationID);
        }

        private async Task<Result> _UpdateCoachSpecialization()
        {
            try
            {
                bool updated = await CoachSpecializationData.UpdateCoachSpecialization(CSDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.CoachSpecializationUpdated);
        }

        public static async Task<List<CoachSpecializationDTO>> GetAllCoachSpecializations()
        {
            return await CoachSpecializationData.GetAllCoachSpecializations();
        }

        public static async Task<CoachSpecialization?> Find(int coachSpecializationId)
        {
            var dto = await CoachSpecializationData.GetCoachSpecializationById(coachSpecializationId);

            if (dto != null)
                return new CoachSpecialization(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewCoachSpecialization();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateCoachSpecialization();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int coachSpecializationId)
        {
            try
            {
                bool deleted = await CoachSpecializationData.DeleteCoachSpecialization(coachSpecializationId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.CoachSpecializationDeleted);
        }

        public static async Task<(List<CoachSpecializationDTO> Items, int TotalCount)> GetCoachSpecializationsPage(int pageNumber, int pageSize)
        {
            return await CoachSpecializationData.GetCoachSpecializationsPage(pageNumber, pageSize);
        }

        public static async Task<bool> Exists(int coachSpecializationId)
        {
            return await CoachSpecializationData.Exists(coachSpecializationId);
        }
    }
}
