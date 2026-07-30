using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.Employee;
using GMS.DataAccess.DTOs.Employee;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/EmployeeAPI")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllEmployees")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<EmployeeDTO>>> GetAllEmployees()
        {
            var employees = await Employee.GetAllEmployees();

            if (employees.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(employees);
        }

        [HttpGet("GetById/{id}", Name = "GetEmployeeById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EmployeeDTO>> GetEmployeeById(int id)
        {
            var validation = await EmployeeValidation.ValidateGetEmployeeAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var employee = await Employee.Find(id);

            return Ok(employee!.EDTO);
        }

        [HttpPost("Add", Name = "AddEmployee")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<EmployeeDTO>> AddEmployee([FromBody] AddEmployeeDTO dto)
        {
            var employeeDTO = new EmployeeDTO(
                0, dto.PersonID, dto.EmployeeRoleID, dto.HireDate, dto.IsActive
            );

            var validation = await EmployeeValidation.ValidateAddEmployeeAsync(employeeDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var employee = new Employee(employeeDTO);

            var result = await employee.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetEmployeeById", new { id = employee.EmployeeID }, employee.EDTO);
        }

        [HttpPost("Create", Name = "CreateEmployee")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<EmployeeDTO>> CreateEmployee([FromBody] CreateEmployeeDTO dto)
        {
            var validation = await EmployeeValidation.ValidateCreateEmployeeAsync(dto);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var employee = new Employee(dto);

            var result = await employee.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetEmployeeById", new { id = employee.EmployeeID }, employee.EDTO);
        }

        [HttpPut("Update", Name = "UpdateEmployee")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EmployeeDTO>> UpdateEmployee([FromBody] UpdateEmployeeDTO dto)
        {
            var employeeDTO = new EmployeeDTO(
                dto.EmployeeID, dto.PersonID, dto.EmployeeRoleID, dto.HireDate, dto.IsActive
            );

            var validation = await EmployeeValidation.ValidateUpdateEmployeeAsync(employeeDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var employee = new Employee(employeeDTO, enMode.Update);

            var result = await employee.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(employee.EDTO);
        }

        [HttpDelete("Delete/{id}", Name = "DeleteEmployee")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteEmployee(int id)
        {
            var validation = await EmployeeValidation.ValidateDeleteEmployeeAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await Employee.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpGet("GetPage", Name = "GetEmployeesPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetEmployeesPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await Employee.GetEmployeesPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }
    }
}
