using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.Coach;
using GMS.DataAccess.DTOs.Coach;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/CoachAPI")]
    [ApiController]
    public class CoachController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllCoaches")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<CoachDTO>>> GetAllCoaches()
        {
            var coaches = await Coach.GetAllCoaches();

            if (coaches.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(coaches);
        }

        [HttpGet("GetById/{id}", Name = "GetCoachById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CoachDTO>> GetCoachById(int id)
        {
            var validation = await CoachValidation.ValidateGetCoachAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var coach = await Coach.Find(id);

            return Ok(coach!.CDTO);
        }

        [HttpGet("Search/{value}", Name = "SearchCoaches")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<CoachDTO>>> SearchCoaches(string value)
        {
            var coaches = await Coach.Search(value);

            if (coaches.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(coaches);
        }

        [HttpPost("Add", Name = "AddCoach")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CoachDTO>> AddCoach([FromBody] AddCoachDTO dto)
        {
            var coachDTO = new CoachDTO(
                -1, dto.EmployeeID, dto.Bio
            );

            var validation = await CoachValidation.ValidateAddCoachAsync(coachDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var coach = new Coach(coachDTO);

            var result = await coach.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetCoachById", new { id = coach.CoachID }, coach.CDTO);
        }

        [HttpPost("Create", Name = "CreateCoach")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CoachDTO>> CreateCoach([FromBody] CreateCoachDTO dto)
        {
            var validation = await CoachValidation.ValidateCreateCoachAsync(dto);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var coach = new Coach(dto);

            var result = await coach.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetCoachById", new { id = coach.CoachID }, coach.CDTO);
        }

        [HttpPut("Update", Name = "UpdateCoach")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CoachDTO>> UpdateCoach([FromBody] UpdateCoachDTO dto)
        {
            var coachDTO = new CoachDTO(
                dto.CoachID, dto.EmployeeID, dto.Bio
            );

            var validation = await CoachValidation.ValidateUpdateCoachAsync(coachDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var coach = new Coach(coachDTO, enMode.Update);

            var result = await coach.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(coach.CDTO);
        }

        [HttpDelete("Delete/{id}", Name = "DeleteCoach")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteCoach(int id)
        {
            var validation = await CoachValidation.ValidateDeleteCoachAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await Coach.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpGet("GetPage", Name = "GetCoachesPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetCoachesPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await Coach.GetCoachesPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }
    }
}
