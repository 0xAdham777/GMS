using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.EmployeeRole;
using GMS.DataAccess.DTOs.EmployeeRole;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/EmployeeRoleAPI")]
    [ApiController]
    public class EmployeeRoleController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllEmployeeRoles")]
        [ProducesResponseType(typeof(List<EmployeeRoleDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<EmployeeRoleDTO>>> GetAllEmployeeRoles()
        {
            var roles = await EmployeeRole.GetAllEmployeeRoles();

            if (roles.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(roles);
        }

        [HttpGet("GetById/{id}", Name = "GetEmployeeRoleById")]
        [ProducesResponseType(typeof(EmployeeRoleDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EmployeeRoleDTO>> GetEmployeeRoleById(int id)
        {
            var validation = await EmployeeRoleValidation.ValidateGetEmployeeRoleAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var role = await EmployeeRole.Find(id);

            return Ok(role!.ERDTO);
        }

        [HttpPost("Add", Name = "AddEmployeeRole")]
        [ProducesResponseType(typeof(EmployeeRoleDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<EmployeeRoleDTO>> AddEmployeeRole([FromBody] AddEmployeeRoleDTO dto)
        {
            var roleDTO = new EmployeeRoleDTO(0, dto.RoleName, dto.Description);

            var validation = await EmployeeRoleValidation.ValidateAddEmployeeRoleAsync(roleDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var role = new EmployeeRole(roleDTO);

            var result = await role.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetEmployeeRoleById", new { id = role.EmployeeRoleID }, role.ERDTO);
        }

        [HttpPut("Update", Name = "UpdateEmployeeRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EmployeeRoleDTO>> UpdateEmployeeRole([FromBody] UpdateEmployeeRoleDTO dto)
        {
            var roleDTO = new EmployeeRoleDTO(dto.EmployeeRoleID, dto.RoleName, dto.Description);

            var validation = await EmployeeRoleValidation.ValidateUpdateEmployeeRoleAsync(roleDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var role = new EmployeeRole(roleDTO, enMode.Update);

            var result = await role.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(role.ERDTO);
        }

        [HttpDelete("Delete/{id}", Name = "DeleteEmployeeRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteEmployeeRole(int id)
        {
            var validation = await EmployeeRoleValidation.ValidateDeleteEmployeeRoleAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await EmployeeRole.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpGet("GetPage", Name = "GetEmployeeRolesPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetEmployeeRolesPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await EmployeeRole.GetEmployeeRolesPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }
    }
}
