using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.Role;
using GMS.DataAccess.DTOs.Role;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/RoleAPI")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllRoles")]
        [ProducesResponseType(typeof(List<RoleDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<RoleDTO>>> GetAllRoles()
        {
            var roles = await Role.GetAllRoles();

            if (roles.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(roles);
        }

        [HttpGet("GetById/{id}", Name = "GetRoleById")]
        [ProducesResponseType(typeof(RoleDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RoleDTO>> GetRoleById(int id)
        {
            var validation = await RoleValidation.ValidateGetRoleAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var role = await Role.Find(id);

            return Ok(role!.RDTO);
        }

        [HttpPost("Add", Name = "AddRole")]
        [ProducesResponseType(typeof(RoleDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RoleDTO>> AddRole([FromBody] AddRoleDTO dto)
        {
            var roleDTO = new RoleDTO(0, dto.RoleName, dto.Description);

            var validation = await RoleValidation.ValidateAddRoleAsync(roleDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var role = new Role(roleDTO);

            var result = await role.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetRoleById", new { id = role.RoleID }, role.RDTO);
        }

        [HttpPut("Update", Name = "UpdateRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RoleDTO>> UpdateRole([FromBody] UpdateRoleDTO dto)
        {
            var roleDTO = new RoleDTO(dto.RoleID, dto.RoleName, dto.Description);

            var validation = await RoleValidation.ValidateUpdateRoleAsync(roleDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var role = new Role(roleDTO, enMode.Update);

            var result = await role.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(role.RDTO);
        }

        [HttpGet("GetPage", Name = "GetRolesPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetRolesPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await Role.GetRolesPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }

        [HttpDelete("Delete/{id}", Name = "DeleteRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteRole(int id)
        {
            var validation = await RoleValidation.ValidateDeleteRoleAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await Role.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
