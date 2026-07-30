using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.Attendance;
using GMS.DataAccess.DTOs.Attendance;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/AttendanceAPI")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllAttendances")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<AttendanceDTO>>> GetAllAttendances()
        {
            var attendances = await Attendance.GetAllAttendances();

            if (attendances.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(attendances);
        }

        [HttpGet("GetById/{id}", Name = "GetAttendanceById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AttendanceDTO>> GetAttendanceById(int id)
        {
            var validation = await AttendanceValidation.ValidateGetAttendanceAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var attendance = await Attendance.Find(id);

            return Ok(attendance!.ADTO);
        }

        [HttpGet("GetByMemberId/{memberId}", Name = "GetAttendanceByMemberId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AttendanceDTO>>> GetAttendanceByMemberId(int memberId)
        {
            var attendances = await Attendance.GetByMemberId(memberId);
            return Ok(attendances);
        }

        [HttpPost("Add", Name = "AddAttendance")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AttendanceDTO>> AddAttendance([FromBody] AddAttendanceDTO dto)
        {
            var attendanceDTO = new AttendanceDTO(
                -1, dto.MemberID, dto.AttendanceDate, dto.AttendanceMethod
            );

            var validation = await AttendanceValidation.ValidateAddAttendanceAsync(attendanceDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var attendance = new Attendance(attendanceDTO);

            var result = await attendance.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetAttendanceById", new { id = attendance.AttendanceID }, attendance.ADTO);
        }

        [HttpPut("Update", Name = "UpdateAttendance")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AttendanceDTO>> UpdateAttendance([FromBody] UpdateAttendanceDTO dto)
        {
            var attendanceDTO = new AttendanceDTO(
                dto.AttendanceID, dto.MemberID, dto.AttendanceDate, dto.AttendanceMethod
            );

            var validation = await AttendanceValidation.ValidateUpdateAttendanceAsync(attendanceDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var attendance = new Attendance(attendanceDTO, enMode.Update);

            var result = await attendance.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(attendance.ADTO);
        }

        [HttpDelete("Delete/{id}", Name = "DeleteAttendance")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteAttendance(int id)
        {
            var validation = await AttendanceValidation.ValidateDeleteAttendanceAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await Attendance.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpGet("GetPage", Name = "GetAttendancesPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetAttendancesPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await Attendance.GetAttendancesPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }
    }
}
