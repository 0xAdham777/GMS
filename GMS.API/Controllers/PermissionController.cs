using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.Permission;
using GMS.DataAccess.DTOs.Permission;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/PermissionAPI")]
    [ApiController]
    public class PermissionController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllPermissions")]
        [ProducesResponseType(typeof(List<PermissionDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<PermissionDTO>>> GetAllPermissions()
        {
            var permissions = await Permission.GetAllPermissions();

            if (permissions.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(permissions);
        }

        [HttpGet("GetById/{id}", Name = "GetPermissionById")]
        [ProducesResponseType(typeof(PermissionDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PermissionDTO>> GetPermissionById(int id)
        {
            var validation = await PermissionValidation.ValidateGetPermissionAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var permission = await Permission.Find(id);

            return Ok(permission!.PDTO);
        }

        [HttpPost("Add", Name = "AddPermission")]
        [ProducesResponseType(typeof(PermissionDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PermissionDTO>> AddPermission([FromBody] AddPermissionDTO dto)
        {
            var permissionDTO = new PermissionDTO(0, dto.PermissionName, dto.Description);

            var validation = await PermissionValidation.ValidateAddPermissionAsync(permissionDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var permission = new Permission(permissionDTO);

            var result = await permission.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetPermissionById", new { id = permission.PermissionID }, permission.PDTO);
        }

        [HttpPut("Update", Name = "UpdatePermission")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PermissionDTO>> UpdatePermission([FromBody] UpdatePermissionDTO dto)
        {
            var permissionDTO = new PermissionDTO(dto.PermissionID, dto.PermissionName, dto.Description);

            var validation = await PermissionValidation.ValidateUpdatePermissionAsync(permissionDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var permission = new Permission(permissionDTO, enMode.Update);

            var result = await permission.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(permission.PDTO);
        }

        [HttpGet("GetPage", Name = "GetPermissionsPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetPermissionsPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await Permission.GetPermissionsPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }

        [HttpDelete("Delete/{id}", Name = "DeletePermission")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeletePermission(int id)
        {
            var validation = await PermissionValidation.ValidateDeletePermissionAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await Permission.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
