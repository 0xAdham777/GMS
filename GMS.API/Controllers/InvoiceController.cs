using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.Invoice;
using GMS.DataAccess.DTOs.Invoice;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/InvoiceAPI")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllInvoices")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<InvoiceDTO>>> GetAllInvoices()
        {
            var invoices = await Invoice.GetAllInvoices();

            if (invoices.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(invoices);
        }

        [HttpGet("GetById/{id}", Name = "GetInvoiceById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InvoiceDTO>> GetInvoiceById(int id)
        {
            var validation = await InvoiceValidation.ValidateGetInvoiceAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var invoice = await Invoice.Find(id);

            return Ok(invoice!.IDTO);
        }

        [HttpPost("Add", Name = "AddInvoice")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InvoiceDTO>> AddInvoice([FromBody] AddInvoiceDTO dto)
        {
            var invoiceDTO = new InvoiceDTO(
                0, dto.PersonID, dto.CreatedByUserID, dto.InvoiceDate, dto.TotalAmount, dto.DiscountAmount
            );

            var validation = InvoiceValidation.ValidateAddInvoice(invoiceDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var invoice = new Invoice(invoiceDTO);

            var result = await invoice.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetInvoiceById", new { id = invoice.InvoiceID }, invoice.IDTO);
        }

        [HttpPost("CreateWithSubscription", Name = "CreateInvoiceWithSubscription")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InvoiceDTO>> CreateInvoiceWithSubscription([FromBody] CreateInvoiceWithSubscriptionDTO dto)
        {
            var validation = await InvoiceValidation.ValidateCreateInvoiceWithSubscriptionAsync(dto);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var invoice = new Invoice(dto);

            var result = await invoice.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetInvoiceById", new { id = invoice.InvoiceID }, invoice.IDTO);
        }

        [HttpPost("CreateWithItem", Name = "CreateInvoiceWithItem")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InvoiceDTO>> CreateInvoiceWithItem([FromBody] CreateInvoiceWithItemDTO dto)
        {
            var validation = await InvoiceValidation.ValidateCreateInvoiceWithItemAsync(dto);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var invoice = new Invoice(dto);

            var result = await invoice.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetInvoiceById", new { id = invoice.InvoiceID }, invoice.IDTO);
        }

        [HttpPut("Update", Name = "UpdateInvoice")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InvoiceDTO>> UpdateInvoice([FromBody] UpdateInvoiceDTO dto)
        {
            var invoiceDTO = new InvoiceDTO(
                dto.InvoiceID, dto.PersonID, dto.CreatedByUserID, dto.InvoiceDate, dto.TotalAmount, dto.DiscountAmount
            );

            var validation = await InvoiceValidation.ValidateUpdateInvoiceAsync(invoiceDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var invoice = new Invoice(invoiceDTO, enMode.Update);

            var result = await invoice.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(invoice.IDTO);
        }

        [HttpGet("AllDebts/{personId}", Name = "AllDebts")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<DebtDTO>>> AllDebts(int personId)
        {
            var validation = await InvoiceValidation.ValidateAllDebtsAsync(personId);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await Invoice.AllDebts(personId);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Data);
        }

        [HttpGet("GetPage", Name = "GetInvoicesPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetInvoicesPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await Invoice.GetInvoicesPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }

        [HttpDelete("Delete/{id}", Name = "DeleteInvoice")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteInvoice(int id)
        {
            var validation = await InvoiceValidation.ValidateDeleteInvoiceAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await Invoice.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
