using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.AuditLog;
using GMS.DataAccess.DTOs.AuditLog;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/AuditLogAPI")]
    [ApiController]
    public class AuditLogController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllAuditLogs")]
        [ProducesResponseType(typeof(List<AuditLogDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<AuditLogDTO>>> GetAllAuditLogs()
        {
            var auditLogs = await AuditLog.GetAllAuditLogs();

            if (auditLogs.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(auditLogs);
        }

        [HttpGet("GetById/{id}", Name = "GetAuditLogById")]
        [ProducesResponseType(typeof(AuditLogDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AuditLogDTO>> GetAuditLogById(int id)
        {
            var validation = await AuditLogValidation.ValidateGetAuditLogAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var auditLog = await AuditLog.Find(id);

            return Ok(auditLog!.ALDTO);
        }

        [HttpPost("Add", Name = "AddAuditLog")]
        [ProducesResponseType(typeof(AuditLogDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AuditLogDTO>> AddAuditLog([FromBody] AddAuditLogDTO dto)
        {
            var auditLogDTO = new AuditLogDTO(
                0, dto.UserID, dto.ActionType, dto.TableName,
                dto.RecordID, DateTime.Now, dto.Description
            );

            var validation = await AuditLogValidation.ValidateAddAuditLogAsync(auditLogDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var auditLog = new AuditLog(auditLogDTO);

            var result = await auditLog.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetAuditLogById", new { id = auditLog.AuditLogID }, auditLog.ALDTO);
        }

        [HttpPut("Update", Name = "UpdateAuditLog")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AuditLogDTO>> UpdateAuditLog([FromBody] UpdateAuditLogDTO dto)
        {
            var auditLogDTO = new AuditLogDTO(
                dto.AuditLogID, dto.UserID, dto.ActionType, dto.TableName,
                dto.RecordID, DateTime.Now, dto.Description
            );

            var validation = await AuditLogValidation.ValidateUpdateAuditLogAsync(auditLogDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var auditLog = new AuditLog(auditLogDTO, enMode.Update);

            var result = await auditLog.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(auditLog.ALDTO);
        }

        [HttpDelete("Delete/{id}", Name = "DeleteAuditLog")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteAuditLog(int id)
        {
            var validation = await AuditLogValidation.ValidateGetAuditLogAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await AuditLog.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpGet("GetPage", Name = "GetAuditLogsPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetAuditLogsPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await AuditLog.GetAuditLogsPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }
    }
}
