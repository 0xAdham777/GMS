using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.UserRole;
using GMS.DataAccess.DTOs.UserRole;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/UserRoleAPI")]
    [ApiController]
    public class UserRoleController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllUserRoles")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<UserRoleDTO>>> GetAllUserRoles()
        {
            var userRoles = await UserRole.GetAllUserRoles();

            if (userRoles.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(userRoles);
        }

        [HttpGet("GetById/{id}", Name = "GetUserRoleById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserRoleDTO>> GetUserRoleById(int id)
        {
            var validation = await UserRoleValidation.ValidateGetUserRoleAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var userRole = await UserRole.Find(id);

            return Ok(userRole!.URDTO);
        }

        [HttpPost("Add", Name = "AddUserRole")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserRoleDTO>> AddUserRole([FromBody] AddUserRoleDTO dto)
        {
            var userRoleDTO = new UserRoleDTO(0, dto.UserID, dto.RoleID, DateTime.Now);

            var validation = await UserRoleValidation.ValidateAddUserRoleAsync(userRoleDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var userRole = new UserRole(userRoleDTO);

            var result = await userRole.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetUserRoleById", new { id = userRole.UserRoleID }, userRole.URDTO);
        }

        [HttpPut("Update", Name = "UpdateUserRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserRoleDTO>> UpdateUserRole([FromBody] UpdateUserRoleDTO dto)
        {
            var userRoleDTO = new UserRoleDTO(
                dto.UserRoleID, dto.UserID, dto.RoleID, DateTime.Now
            );

            var validation = await UserRoleValidation.ValidateUpdateUserRoleAsync(userRoleDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var userRole = new UserRole(userRoleDTO, enMode.Update);

            var result = await userRole.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(userRole.URDTO);
        }

        [HttpDelete("Delete/{id}", Name = "DeleteUserRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteUserRole(int id)
        {
            var validation = await UserRoleValidation.ValidateDeleteUserRoleAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await UserRole.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpGet("GetPage", Name = "GetUserRolesPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetUserRolesPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await UserRole.GetUserRolesPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }
    }
}
