using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.EmployeeSalary;
using GMS.DataAccess.DTOs.EmployeeSalary;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/EmployeeSalaryAPI")]
    [ApiController]
    public class EmployeeSalaryController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllEmployeeSalaries")]
        [ProducesResponseType(typeof(List<EmployeeSalaryDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<EmployeeSalaryDTO>>> GetAllEmployeeSalaries()
        {
            var employeeSalaries = await EmployeeSalary.GetAllEmployeeSalaries();

            if (employeeSalaries.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(employeeSalaries);
        }

        [HttpGet("GetById/{id}", Name = "GetEmployeeSalaryById")]
        [ProducesResponseType(typeof(EmployeeSalaryDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EmployeeSalaryDTO>> GetEmployeeSalaryById(int id)
        {
            var validation = await EmployeeSalaryValidation.ValidateGetEmployeeSalaryAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var employeeSalary = await EmployeeSalary.Find(id);

            return Ok(employeeSalary!.ESDTO);
        }

        [HttpPost("Add", Name = "AddEmployeeSalary")]
        [ProducesResponseType(typeof(EmployeeSalaryDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<EmployeeSalaryDTO>> AddEmployeeSalary([FromBody] AddEmployeeSalaryDTO dto)
        {
            var employeeSalaryDTO = new EmployeeSalaryDTO(
                0, dto.EmployeeID, dto.Salary, dto.StartDate, dto.EndDate, dto.CreatedByUserID
            );

            var validation = await EmployeeSalaryValidation.ValidateAddEmployeeSalaryAsync(employeeSalaryDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var employeeSalary = new EmployeeSalary(employeeSalaryDTO);

            var result = await employeeSalary.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetEmployeeSalaryById", new { id = employeeSalary.EmployeeSalaryID }, employeeSalary.ESDTO);
        }

        [HttpPut("Update", Name = "UpdateEmployeeSalary")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EmployeeSalaryDTO>> UpdateEmployeeSalary([FromBody] EmployeeSalaryDTO dto)
        {
            var validation = await EmployeeSalaryValidation.ValidateUpdateEmployeeSalaryAsync(dto);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var employeeSalary = new EmployeeSalary(dto, enMode.Update);

            var result = await employeeSalary.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(employeeSalary.ESDTO);
        }

        [HttpDelete("Delete/{id}", Name = "DeleteEmployeeSalary")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteEmployeeSalary(int id)
        {
            var validation = await EmployeeSalaryValidation.ValidateDeleteEmployeeSalaryAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await EmployeeSalary.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpGet("GetPage", Name = "GetEmployeeSalariesPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetEmployeeSalariesPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await EmployeeSalary.GetEmployeeSalariesPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }
    }
}
