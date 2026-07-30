using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.CoachSpecialization;
using GMS.DataAccess.DTOs.CoachSpecialization;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/CoachSpecializationAPI")]
    [ApiController]
    public class CoachSpecializationController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllCoachSpecializations")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<CoachSpecializationDTO>>> GetAllCoachSpecializations()
        {
            var coachSpecializations = await CoachSpecialization.GetAllCoachSpecializations();

            if (coachSpecializations.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(coachSpecializations);
        }

        [HttpGet("GetById/{id}", Name = "GetCoachSpecializationById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CoachSpecializationDTO>> GetCoachSpecializationById(int id)
        {
            var validation = await CoachSpecializationValidation.ValidateGetCoachSpecializationAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var coachSpecialization = await CoachSpecialization.Find(id);

            return Ok(coachSpecialization!.CSDTO);
        }

        [HttpPost("Add", Name = "AddCoachSpecialization")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CoachSpecializationDTO>> AddCoachSpecialization([FromBody] AddCoachSpecializationDTO dto)
        {
            var coachSpecializationDTO = new CoachSpecializationDTO(
                0, dto.CoachID, dto.SpecializationTypeID
            );

            var validation = await CoachSpecializationValidation.ValidateAddCoachSpecializationAsync(coachSpecializationDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var coachSpecialization = new CoachSpecialization(coachSpecializationDTO);

            var result = await coachSpecialization.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetCoachSpecializationById", new { id = coachSpecialization.CoachSpecializationID }, coachSpecialization.CSDTO);
        }

        [HttpPut("Update", Name = "UpdateCoachSpecialization")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CoachSpecializationDTO>> UpdateCoachSpecialization([FromBody] UpdateCoachSpecializationDTO dto)
        {
            var coachSpecializationDTO = new CoachSpecializationDTO(
                dto.CoachSpecializationID, dto.CoachID, dto.SpecializationTypeID
            );

            var validation = await CoachSpecializationValidation.ValidateUpdateCoachSpecializationAsync(coachSpecializationDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var coachSpecialization = new CoachSpecialization(coachSpecializationDTO, enMode.Update);

            var result = await coachSpecialization.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(coachSpecialization.CSDTO);
        }

        [HttpDelete("Delete/{id}", Name = "DeleteCoachSpecialization")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteCoachSpecialization(int id)
        {
            var validation = await CoachSpecializationValidation.ValidateDeleteCoachSpecializationAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await CoachSpecialization.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpGet("GetPage", Name = "GetCoachSpecializationsPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetCoachSpecializationsPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await CoachSpecialization.GetCoachSpecializationsPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }
    }
}
