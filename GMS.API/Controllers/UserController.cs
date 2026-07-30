using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.User;
using GMS.DataAccess.DTOs.User;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/UserAPI")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllUsers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<UserDTO>>> GetAllUsers()
        {
            var users = await Business.Entites.User.GetAllUsers();

            if (users.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(users);
        }

        [HttpGet("GetById/{id}", Name = "GetUserById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserDTO>> GetUserById(int id)
        {
            var validation = await UserValidation.ValidateGetUserAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var user = await Business.Entites.User.Find(id);

            return Ok(user!.UDTO);
        }

        [HttpGet("GetByUsername/{username}", Name = "GetUserByUsername")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserDTO>> GetUserByUsername(string username)
        {
            var user = await Business.Entites.User.GetByUsername(username);

            if (user == null)
                return NotFound(Messages.NotFound);

            return Ok(user.UDTO);
        }

        [HttpPost("Add", Name = "AddUser")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserDTO>> AddUser([FromBody] AddUserDTO dto)
        {
            var userDTO = new UserDTO(0, dto.EmployeeID, dto.Username, dto.PasswordHash, dto.IsActive);

            var validation = await UserValidation.ValidateAddUserAsync(userDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var user = new GMS.Business.Entites.User(userDTO);

            var result = await user.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetUserById", new { id = user.UserID }, user.UDTO);
        }

        [HttpPost("Create", Name = "CreateUser")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<UserDTO>> CreateUser([FromBody] CreateUserDTO dto)
        {
            var validation = await UserValidation.ValidateCreateUserAsync(dto);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var user = new GMS.Business.Entites.User(dto);

            var result = await user.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetUserById", new { id = user.UserID }, user.UDTO);
        }

        [HttpPut("Update", Name = "UpdateUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserDTO>> UpdateUser([FromBody] UpdateUserDTO dto)
        {
            var userDTO = new UserDTO(
                dto.UserID, dto.EmployeeID, dto.Username,
                dto.PasswordHash ?? string.Empty, dto.IsActive
            );

            var validation = await UserValidation.ValidateUpdateUserAsync(userDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var user = new GMS.Business.Entites.User(userDTO, enMode.Update);

            var result = await user.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(user.UDTO);
        }

        [HttpDelete("Delete/{id}", Name = "DeleteUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteUser(int id)
        {
            var validation = await UserValidation.ValidateDeleteUserAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await Business.Entites.User.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpGet("GetPage", Name = "GetUsersPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetUsersPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await Business.Entites.User.GetUsersPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }
    }
}
