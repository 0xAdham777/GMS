using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.TrainingSessionMember;
using GMS.DataAccess.DTOs.TrainingSessionMember;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/TrainingSessionMemberAPI")]
    [ApiController]
    public class TrainingSessionMemberController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllTrainingSessionMembers")]
        [ProducesResponseType(typeof(List<TrainingSessionMemberDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<TrainingSessionMemberDTO>>> GetAllTrainingSessionMembers()
        {
            var trainingSessionMembers = await TrainingSessionMember.GetAllTrainingSessionMembers();
         
            if (trainingSessionMembers.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(trainingSessionMembers);
        }

        [HttpGet("GetById/{id}", Name = "GetTrainingSessionMemberById")]
        [ProducesResponseType(typeof(TrainingSessionMemberDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TrainingSessionMemberDTO>> GetTrainingSessionMemberById(int id)
        {
            var validation = await TrainingSessionMemberValidation.ValidateGetTrainingSessionMemberAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var trainingSessionMember = await TrainingSessionMember.Find(id);

            return Ok(trainingSessionMember!.TSMDTO);
        }

        [HttpGet("GetByTrainingSessionId/{trainingSessionId}", Name = "GetTrainingSessionMembersBySessionId")]
        [ProducesResponseType(typeof(List<TrainingSessionMemberDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<TrainingSessionMemberDTO>>> GetTrainingSessionMembersBySessionId(int trainingSessionId)
        {
            var trainingSessionMembers = await TrainingSessionMember.GetByTrainingSessionId(trainingSessionId);

            if (trainingSessionMembers.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(trainingSessionMembers);
        }

        [HttpGet("GetByMemberId/{memberId}", Name = "GetTrainingSessionMembersByMemberId")]
        [ProducesResponseType(typeof(List<TrainingSessionMemberDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<TrainingSessionMemberDTO>>> GetTrainingSessionMembersByMemberId(int memberId)
        {
            var trainingSessionMembers = await TrainingSessionMember.GetByMemberId(memberId);
            return Ok(trainingSessionMembers);
        }

        [HttpPost("Add", Name = "AddTrainingSessionMember")]
        [ProducesResponseType(typeof(TrainingSessionMemberDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TrainingSessionMemberDTO>> AddTrainingSessionMember([FromBody] AddTrainingSessionMemberDTO dto)
        {
            var trainingSessionMemberDTO = new TrainingSessionMemberDTO(
                0, dto.TrainingSessionID, dto.MemberID, DateTime.Now, SessionMemberStatus.Confirmed
            );

            var validation = TrainingSessionMemberValidation.ValidateAddTrainingSessionMember(trainingSessionMemberDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var asyncValidation = await TrainingSessionMemberValidation.ValidateAddTrainingSessionMemberAsync(trainingSessionMemberDTO);

            if (!asyncValidation.Success)
                return BadRequest(asyncValidation.Message);

            var trainingSessionMember = new TrainingSessionMember(trainingSessionMemberDTO);

            var result = await trainingSessionMember.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetTrainingSessionMemberById", new { id = trainingSessionMember.TrainingSessionMemberID }, trainingSessionMember.TSMDTO);
        }

        [HttpPut("Update", Name = "UpdateTrainingSessionMember")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TrainingSessionMemberDTO>> UpdateTrainingSessionMember([FromBody] TrainingSessionMemberDTO dto)
        {
            var validation = await TrainingSessionMemberValidation.ValidateUpdateTrainingSessionMemberAsync(dto);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var trainingSessionMember = new TrainingSessionMember(new TrainingSessionMemberDTO(
                dto.TrainingSessionMemberID, dto.TrainingSessionID, dto.MemberID, dto.JoinDate, dto.Status
            ), enMode.Update);

            var result = await trainingSessionMember.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(trainingSessionMember.TSMDTO);
        }

        [HttpDelete("Delete/{id}", Name = "DeleteTrainingSessionMember")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteTrainingSessionMember(int id)
        {
            var validation = await TrainingSessionMemberValidation.ValidateDeleteTrainingSessionMemberAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await TrainingSessionMember.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpGet("GetPage", Name = "GetTrainingSessionMembersPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetTrainingSessionMembersPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await TrainingSessionMember.GetTrainingSessionMembersPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }
    }
}
