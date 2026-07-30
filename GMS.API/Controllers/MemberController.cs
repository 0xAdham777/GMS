using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.Member;
using GMS.DataAccess.DTOs.Member;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/MemberAPI")]
    [ApiController]
    public class MemberController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllMembers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MemberDTO>>> GetAllMembers()
        {
            var members = await Member.GetAllMembers();

            if (members.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(members);
        }

        [HttpGet("GetById/{id}", Name = "GetMemberById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MemberDTO>> GetMemberById(int id)
        {
            var validation = await MemberValidation.ValidateGetMemberAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var member = await Member.Find(id);

            return Ok(member!.MDTO);
        }

        [HttpGet("Search/{value}", Name = "SearchMembers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MemberDTO>>> SearchMembers(string value)
        {
            var members = await Member.Search(value);

            if (members.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(members);
        }

        [HttpPost("Add", Name = "AddMember")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MemberDTO>> AddMember([FromBody] AddMemberDTO dto)
        {
            var memberDTO = new MemberDTO(
                0, dto.PersonID, dto.RFIDTagCode,
                dto.JoinDate ?? DateOnly.FromDateTime(DateTime.Today), dto.IsActive
            );

            var validation = await MemberValidation.ValidateAddMemberAsync(memberDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var member = new Member(memberDTO);

            var result = await member.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetMemberById", new { id = member.MemberID }, member.MDTO);
        }

        [HttpPost("Create", Name = "CreateMember")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MemberDTO>> CreateMember([FromBody] CreateMemberDTO dto)
        {
            var validation = await MemberValidation.ValidateCreateMemberAsync(dto);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var member = new Member(dto);

            var result = await member.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetMemberById", new { id = member.MemberID }, member.MDTO);
        }

        [HttpPut("Update", Name = "UpdateMember")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MemberDTO>> UpdateMember([FromBody] UpdateMemberDTO dto)
        {
            var memberDTO = new MemberDTO(
                dto.MemberID, dto.PersonID, dto.RFIDTagCode,
                dto.JoinDate, dto.IsActive
            );

            var validation = await MemberValidation.ValidateUpdateMemberAsync(memberDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var member = new Member(memberDTO, enMode.Update);

            var result = await member.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(member.MDTO);
        }

        [HttpGet("CanAccess/{id}", Name = "CanMemberAccess")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CanAccessDTO>> CanMemberAccess(int id)
        {
            var validation = await MemberValidation.ValidateCanAccessAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await Member.CanAccess(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }

        [HttpGet("GetPage", Name = "GetMembersPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetMembersPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await Member.GetMembersPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }

        [HttpDelete("Delete/{id}", Name = "DeleteMember")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteMember(int id)
        {
            var validation = await MemberValidation.ValidateDeleteMemberAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await Member.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
