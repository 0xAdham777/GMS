using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.TrainingSession;
using GMS.DataAccess.DTOs.TrainingSession;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/TrainingSessionAPI")]
    [ApiController]
    public class TrainingSessionController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllTrainingSessions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<TrainingSessionDTO>>> GetAllTrainingSessions()
        {
            var trainingSessions = await TrainingSession.GetAllTrainingSessions();

            if (trainingSessions.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(trainingSessions);
        }

        [HttpGet("GetById/{id}", Name = "GetTrainingSessionById")]
        [ProducesResponseType(typeof(TrainingSessionDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TrainingSessionDTO>> GetTrainingSessionById(int id)
        {
            var validation = await TrainingSessionValidation.ValidateGetTrainingSessionAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var trainingSession = await TrainingSession.Find(id);

            return Ok(trainingSession!.TSDTO);
        }

        [HttpGet("Search/{value}", Name = "SearchTrainingSessions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<TrainingSessionDTO>>> SearchTrainingSessions(string value)
        {
            var trainingSessions = await TrainingSession.Search(value);

            if (trainingSessions.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(trainingSessions);
        }

        [HttpPost("Add", Name = "AddTrainingSession")]
        [ProducesResponseType(typeof(TrainingSessionDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TrainingSessionDTO>> AddTrainingSession([FromBody] AddTrainingSessionDTO dto)
        {
            var trainingSessionDTO = new TrainingSessionDTO(
                0, dto.CoachID, dto.SessionType, dto.SessionName,
                dto.SessionDate, dto.StartTime, dto.EndTime, dto.Capacity, dto.Description
            );

            var validation = TrainingSessionValidation.ValidateAddTrainingSession(trainingSessionDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var trainingSession = new TrainingSession(trainingSessionDTO);

            var result = await trainingSession.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetTrainingSessionById", new { id = trainingSession.TrainingSessionID }, trainingSession.TSDTO);
        }

        [HttpPut("Update", Name = "UpdateTrainingSession")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TrainingSessionDTO>> UpdateTrainingSession([FromBody] UpdateTrainingSessionDTO dto)
        {
            var trainingSessionDTO = new TrainingSessionDTO(
                dto.TrainingSessionID, dto.CoachID, dto.SessionType, dto.SessionName,
                dto.SessionDate, dto.StartTime, dto.EndTime, dto.Capacity, dto.Description
            );

            var validation = await TrainingSessionValidation.ValidateUpdateTrainingSessionAsync(trainingSessionDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var trainingSession = new TrainingSession(trainingSessionDTO, enMode.Update);

            var result = await trainingSession.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(trainingSession.TSDTO);
        }

        [HttpDelete("Delete/{id}", Name = "DeleteTrainingSession")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteTrainingSession(int id)
        {
            var validation = await TrainingSessionValidation.ValidateDeleteTrainingSessionAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await TrainingSession.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpGet("GetPage", Name = "GetTrainingSessionsPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetTrainingSessionsPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await TrainingSession.GetTrainingSessionsPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }
    }
}
