using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.SpecializationType;
using GMS.DataAccess.DTOs.SpecializationType;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/SpecializationTypeAPI")]
    [ApiController]
    public class SpecializationTypeController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllSpecializationTypes")]
        [ProducesResponseType(typeof(List<SpecializationTypeDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<SpecializationTypeDTO>>> GetAllSpecializationTypes()
        {
            var specializationTypes = await SpecializationType.GetAllSpecializationTypes();
            if (specializationTypes.Count == 0)
                return NotFound(Messages.NotFound);
            return Ok(specializationTypes);
        }

        [HttpGet("GetById/{id}", Name = "GetSpecializationTypeById")]
        [ProducesResponseType(typeof(SpecializationTypeDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SpecializationTypeDTO>> GetSpecializationTypeById(int id)
        {
            var validation = await SpecializationTypeValidation.ValidateGetSpecializationTypeAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var specializationType = await SpecializationType.Find(id);

            return Ok(specializationType!.STDTO);
        }

        [HttpPost("Add", Name = "AddSpecializationType")]
        [ProducesResponseType(typeof(SpecializationTypeDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SpecializationTypeDTO>> AddSpecializationType([FromBody] AddSpecializationTypeDTO dto)
        {
            var specializationTypeDTO = new SpecializationTypeDTO(
                0, dto.SpecializationName, dto.Description
            );

            var validation = await SpecializationTypeValidation.ValidateAddSpecializationTypeAsync(specializationTypeDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var specializationType = new SpecializationType(specializationTypeDTO);

            var result = await specializationType.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetSpecializationTypeById", new { id = specializationType.SpecializationTypeID }, specializationType.STDTO);
        }

        [HttpPut("Update", Name = "UpdateSpecializationType")]
        [ProducesResponseType(typeof(SpecializationTypeDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SpecializationTypeDTO>> UpdateSpecializationType([FromBody] UpdateSpecializationTypeDTO dto)
        {
            var specializationTypeDTO = new SpecializationTypeDTO(dto.SpecializationTypeID, dto.SpecializationName, dto.Description);

            var validation = await SpecializationTypeValidation.ValidateUpdateSpecializationTypeAsync(specializationTypeDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var specializationType = new SpecializationType(specializationTypeDTO, enMode.Update);

            var result = await specializationType.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(specializationType.STDTO);
        }

        [HttpGet("GetPage", Name = "GetSpecializationTypesPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetSpecializationTypesPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await SpecializationType.GetSpecializationTypesPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }

        [HttpDelete("Delete/{id}", Name = "DeleteSpecializationType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteSpecializationType(int id)
        {
            var validation = await SpecializationTypeValidation.ValidateDeleteSpecializationTypeAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await SpecializationType.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
