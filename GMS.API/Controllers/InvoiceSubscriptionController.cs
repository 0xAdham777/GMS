using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.InvoiceSubscription;
using GMS.DataAccess.DTOs.InvoiceSubscription;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/InvoiceSubscriptionAPI")]
    [ApiController]
    public class InvoiceSubscriptionController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllInvoiceSubscriptions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<InvoiceSubscriptionDTO>>> GetAllInvoiceSubscriptions()
        {
            var invoiceSubscriptions = await InvoiceSubscription.GetAllInvoiceSubscriptions();

            if (invoiceSubscriptions.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(invoiceSubscriptions);
        }

        [HttpGet("GetById/{id}", Name = "GetInvoiceSubscriptionById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InvoiceSubscriptionDTO>> GetInvoiceSubscriptionById(int id)
        {
            var validation = await InvoiceSubscriptionValidation.ValidateGetInvoiceSubscriptionAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var invoiceSubscription = await InvoiceSubscription.Find(id);

            return Ok(invoiceSubscription!.ISDTO);
        }

        [HttpGet("GetByInvoiceId/{invoiceId}", Name = "GetInvoiceSubscriptionsByInvoiceId")]
        [ProducesResponseType(typeof(List<InvoiceSubscriptionDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInvoiceSubscriptionsByInvoiceId(int invoiceId)
        {
            var invoiceSubscriptions = await InvoiceSubscription.GetByInvoiceId(invoiceId);
            return Ok(invoiceSubscriptions);
        }

        [HttpPost("Add", Name = "AddInvoiceSubscription")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InvoiceSubscriptionDTO>> AddInvoiceSubscription([FromBody] AddInvoiceSubscriptionDTO dto)
        {
            var invoiceSubscriptionDTO = new InvoiceSubscriptionDTO(
                0, dto.InvoiceID, dto.SubscriptionPlanID, dto.Quantity, dto.UnitPrice
            );

            var validation = InvoiceSubscriptionValidation.ValidateAddInvoiceSubscription(invoiceSubscriptionDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var invoiceSubscription = new InvoiceSubscription(invoiceSubscriptionDTO);

            var result = await invoiceSubscription.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetInvoiceSubscriptionById", new { id = invoiceSubscription.InvoiceSubscriptionID }, invoiceSubscription.ISDTO);
        }

        [HttpPut("Update", Name = "UpdateInvoiceSubscription")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InvoiceSubscriptionDTO>> UpdateInvoiceSubscription([FromBody] UpdateInvoiceSubscriptionDTO dto)
        {
            var invoiceSubscriptionDTO = new InvoiceSubscriptionDTO(
                dto.InvoiceSubscriptionID, dto.InvoiceID, dto.SubscriptionPlanID, dto.Quantity, dto.UnitPrice
            );

            var validation = await InvoiceSubscriptionValidation.ValidateUpdateInvoiceSubscriptionAsync(invoiceSubscriptionDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var invoiceSubscription = new InvoiceSubscription(invoiceSubscriptionDTO, enMode.Update);

            var result = await invoiceSubscription.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(invoiceSubscription.ISDTO);
        }

        [HttpGet("GetPage", Name = "GetInvoiceSubscriptionsPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetInvoiceSubscriptionsPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await InvoiceSubscription.GetInvoiceSubscriptionsPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }

        [HttpDelete("Delete/{id}", Name = "DeleteInvoiceSubscription")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteInvoiceSubscription(int id)
        {
            var validation = await InvoiceSubscriptionValidation.ValidateDeleteInvoiceSubscriptionAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await InvoiceSubscription.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
