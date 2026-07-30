using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.UserPermission;
using GMS.DataAccess.DTOs.UserPermission;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/UserPermissionAPI")]
    [ApiController]
    public class UserPermissionController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllUserPermissions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<UserPermissionDTO>>> GetAllUserPermissions()
        {
            var userPermissions = await UserPermission.GetAllUserPermissions();

            if (userPermissions.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(userPermissions);
        }

        [HttpGet("GetById/{id}", Name = "GetUserPermissionById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserPermissionDTO>> GetUserPermissionById(int id)
        {
            var validation = await UserPermissionValidation.ValidateGetUserPermissionAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var userPermission = await UserPermission.Find(id);

            return Ok(userPermission!.UPDTO);
        }

        [HttpPost("Add", Name = "AddUserPermission")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserPermissionDTO>> AddUserPermission([FromBody] AddUserPermissionDTO dto)
        {
            var upDTO = new UserPermissionDTO(0, dto.UserID, dto.PermissionID, DateTime.Now);

            var validation = await UserPermissionValidation.ValidateAddUserPermissionAsync(upDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var userPermission = new UserPermission(upDTO);

            var result = await userPermission.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetUserPermissionById", new { id = userPermission.UserPermissionID }, userPermission.UPDTO);
        }

        [HttpPut("Update", Name = "UpdateUserPermission")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserPermissionDTO>> UpdateUserPermission([FromBody] UpdateUserPermissionDTO dto)
        {
            var upDTO = new UserPermissionDTO(
                dto.UserPermissionID, dto.UserID, dto.PermissionID, DateTime.Now
            );

            var validation = await UserPermissionValidation.ValidateUpdateUserPermissionAsync(upDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var userPermission = new UserPermission(upDTO, enMode.Update);

            var result = await userPermission.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(userPermission.UPDTO);
        }

        [HttpDelete("Delete/{id}", Name = "DeleteUserPermission")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteUserPermission(int id)
        {
            var validation = await UserPermissionValidation.ValidateDeleteUserPermissionAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await UserPermission.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpGet("GetPage", Name = "GetUserPermissionsPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetUserPermissionsPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await UserPermission.GetUserPermissionsPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }
    }
}
