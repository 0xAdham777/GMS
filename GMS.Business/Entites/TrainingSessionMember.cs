using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.TrainingSessionMember;
using GMS.DataAccess.EntityData.TrainingSessionMember;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class TrainingSessionMember
    {
        public enMode Mode = enMode.AddNew;

        public int TrainingSessionMemberID { get; set; }
        public int TrainingSessionID { get; set; }
        public int MemberID { get; set; }
        public DateTime JoinDate { get; set; }
        public SessionMemberStatus Status { get; set; }

        public TrainingSessionMemberDTO TSMDTO
        {
            get { return new TrainingSessionMemberDTO(TrainingSessionMemberID, TrainingSessionID, MemberID, JoinDate, Status); }
        }

        private readonly TrainingSessionMemberDTO? _OldTrainingSessionMemberDTO;

        public TrainingSessionMember(TrainingSessionMemberDTO dto, enMode cMode = enMode.AddNew)
        {
            TrainingSessionMemberID = dto.TrainingSessionMemberID;
            TrainingSessionID = dto.TrainingSessionID;
            MemberID = dto.MemberID;
            JoinDate = dto.JoinDate;
            Status = dto.Status;

            if (cMode == enMode.Update)
            {
                _OldTrainingSessionMemberDTO = new TrainingSessionMemberDTO(dto.TrainingSessionMemberID, dto.TrainingSessionID,
                    dto.MemberID, dto.JoinDate, dto.Status);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewTrainingSessionMember()
        {
            try
            {
                TrainingSessionMemberID = await TrainingSessionMemberData.AddNewTrainingSessionMember(TSMDTO);

                if (TrainingSessionMemberID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.TrainingSessionMemberAdded, TrainingSessionMemberID);
        }

        private async Task<Result> _UpdateTrainingSessionMember()
        {
            try
            {
                bool updated = await TrainingSessionMemberData.UpdateTrainingSessionMember(TSMDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.TrainingSessionMemberUpdated);
        }

        public static async Task<List<TrainingSessionMemberDTO>> GetAllTrainingSessionMembers()
        {
            return await TrainingSessionMemberData.GetAllTrainingSessionMembers();
        }

        public static async Task<List<TrainingSessionMemberDTO>> GetByTrainingSessionId(int trainingSessionId)
        {
            return await TrainingSessionMemberData.GetByTrainingSessionId(trainingSessionId);
        }

        public static async Task<List<TrainingSessionMemberDTO>> GetByMemberId(int memberId)
        {
            return await TrainingSessionMemberData.GetByMemberId(memberId);
        }

        public static async Task<TrainingSessionMember?> Find(int trainingSessionMemberId)
        {
            var dto = await TrainingSessionMemberData.GetTrainingSessionMemberById(trainingSessionMemberId);

            if (dto != null)
                return new TrainingSessionMember(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewTrainingSessionMember();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateTrainingSessionMember();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int trainingSessionMemberId)
        {
            try
            {
                bool deleted = await TrainingSessionMemberData.DeleteTrainingSessionMember(trainingSessionMemberId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.TrainingSessionMemberDeleted);
        }

        public static async Task<bool> Exists(int trainingSessionMemberId)
        {
            return await TrainingSessionMemberData.Exists(trainingSessionMemberId);
        }

        public static async Task<(List<TrainingSessionMemberDTO> Items, int TotalCount)> GetTrainingSessionMembersPage(int pageNumber, int pageSize)
        {
            return await TrainingSessionMemberData.GetTrainingSessionMembersPage(pageNumber, pageSize);
        }
    }
}
