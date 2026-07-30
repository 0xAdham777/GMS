using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.RolePermission;
using GMS.DataAccess.DTOs.RolePermission;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/RolePermissionAPI")]
    [ApiController]
    public class RolePermissionController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllRolePermissions")]
        [ProducesResponseType(typeof(List<RolePermissionDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<RolePermissionDTO>>> GetAllRolePermissions()
        {
            var rolePermissions = await RolePermission.GetAllRolePermissions();

            if (rolePermissions.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(rolePermissions);
        }

        [HttpGet("GetById/{id}", Name = "GetRolePermissionById")]
        [ProducesResponseType(typeof(RolePermissionDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RolePermissionDTO>> GetRolePermissionById(int id)
        {
            var validation = await RolePermissionValidation.ValidateGetRolePermissionAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var rolePermission = await RolePermission.Find(id);

            return Ok(rolePermission!.RPDTO);
        }

        [HttpPost("Add", Name = "AddRolePermission")]
        [ProducesResponseType(typeof(RolePermissionDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RolePermissionDTO>> AddRolePermission([FromBody] AddRolePermissionDTO dto)
        {
            var rpDTO = new RolePermissionDTO(0, dto.RoleID, dto.PermissionID, DateTime.Now);

            var validation = await RolePermissionValidation.ValidateAddRolePermissionAsync(rpDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var rolePermission = new RolePermission(rpDTO);

            var result = await rolePermission.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetRolePermissionById", new { id = rolePermission.RolePermissionID }, rolePermission.RPDTO);
        }

        [HttpPut("Update", Name = "UpdateRolePermission")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RolePermissionDTO>> UpdateRolePermission([FromBody] UpdateRolePermissionDTO dto)
        {
            var existingRP = await RolePermission.Find(dto.RolePermissionID);

            var rpDTO = new RolePermissionDTO(
                dto.RolePermissionID, dto.RoleID, dto.PermissionID,
                existingRP != null ? existingRP.AssignedDate : DateTime.Now
            );

            var validation = await RolePermissionValidation.ValidateUpdateRolePermissionAsync(rpDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var rolePermission = new RolePermission(rpDTO, enMode.Update);

            var result = await rolePermission.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(rolePermission.RPDTO);
        }

        [HttpGet("GetPage", Name = "GetRolePermissionsPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetRolePermissionsPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await RolePermission.GetRolePermissionsPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }

        [HttpDelete("Delete/{id}", Name = "DeleteRolePermission")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteRolePermission(int id)
        {
            var validation = await RolePermissionValidation.ValidateDeleteRolePermissionAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await RolePermission.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
