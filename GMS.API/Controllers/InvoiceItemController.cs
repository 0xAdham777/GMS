using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.InvoiceItem;
using GMS.DataAccess.DTOs.InvoiceItem;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/InvoiceItemAPI")]
    [ApiController]
    public class InvoiceItemController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllInvoiceItems")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<InvoiceItemDTO>>> GetAllInvoiceItems()
        {
            var invoiceItems = await InvoiceItem.GetAllInvoiceItems();

            if (invoiceItems.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(invoiceItems);
        }

        [HttpGet("GetById/{id}", Name = "GetInvoiceItemById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InvoiceItemDTO>> GetInvoiceItemById(int id)
        {
            var validation = await InvoiceItemValidation.ValidateGetInvoiceItemAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var invoiceItem = await InvoiceItem.Find(id);

            return Ok(invoiceItem!.IIDTO);
        }

        [HttpGet("GetByInvoiceId/{invoiceId}", Name = "GetInvoiceItemsByInvoiceId")]
        [ProducesResponseType(typeof(List<InvoiceItemDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInvoiceItemsByInvoiceId(int invoiceId)
        {
            var invoiceItems = await InvoiceItem.GetByInvoiceId(invoiceId);
            return Ok(invoiceItems);
        }

        [HttpPost("Add", Name = "AddInvoiceItem")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InvoiceItemDTO>> AddInvoiceItem([FromBody] AddInvoiceItemDTO dto)
        {
            var invoiceItemDTO = new InvoiceItemDTO(
                0, dto.InvoiceID, dto.ProductID, dto.Quantity, dto.UnitPrice
            );

            var validation = InvoiceItemValidation.ValidateAddInvoiceItem(invoiceItemDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var invoiceItem = new InvoiceItem(invoiceItemDTO);

            var result = await invoiceItem.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetInvoiceItemById", new { id = invoiceItem.InvoiceItemID }, invoiceItem.IIDTO);
        }

        [HttpPut("Update", Name = "UpdateInvoiceItem")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InvoiceItemDTO>> UpdateInvoiceItem([FromBody] UpdateInvoiceItemDTO dto)
        {
            var invoiceItemDTO = new InvoiceItemDTO(
                dto.InvoiceItemID, dto.InvoiceID, dto.ProductID, dto.Quantity, dto.UnitPrice
            );

            var validation = await InvoiceItemValidation.ValidateUpdateInvoiceItemAsync(invoiceItemDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var invoiceItem = new InvoiceItem(invoiceItemDTO, enMode.Update);

            var result = await invoiceItem.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(invoiceItem.IIDTO);
        }

        [HttpGet("GetPage", Name = "GetInvoiceItemsPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetInvoiceItemsPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await InvoiceItem.GetInvoiceItemsPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }

        [HttpDelete("Delete/{id}", Name = "DeleteInvoiceItem")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteInvoiceItem(int id)
        {
            var validation = await InvoiceItemValidation.ValidateDeleteInvoiceItemAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await InvoiceItem.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
