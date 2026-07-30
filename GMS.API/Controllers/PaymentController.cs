using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.Payment;
using GMS.DataAccess.DTOs.Payment;
using GMS.DataAccess.EntityData.Invoice;
using GMS.DataAccess.EntityData.Payment;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/PaymentAPI")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllPayments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<PaymentDTO>>> GetAllPayments()
        {
            var payments = await Payment.GetAllPayments();

            if (payments.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(payments);
        }

        [HttpGet("GetById/{id}", Name = "GetPaymentById")]
        [ProducesResponseType(typeof(PaymentDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PaymentDTO>> GetPaymentById(int id)
        {
            var validation = await PaymentValidation.ValidateGetPaymentAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var payment = await Payment.Find(id);

            return Ok(payment!.PDTO);
        }

        [HttpGet("GetByInvoiceId/{invoiceId}", Name = "GetPaymentsByInvoiceId")]
        [ProducesResponseType(typeof(List<PaymentDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PaymentDTO>>> GetPaymentsByInvoiceId(int invoiceId)
        {
            var payments = await Payment.GetByInvoiceId(invoiceId);
            return Ok(payments);
        }

        [HttpPost("Add", Name = "AddPayment")]
        [ProducesResponseType(typeof(PaymentDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PaymentDTO>> AddPayment([FromBody] AddPaymentDTO dto)
        {
            var paymentDTO = new PaymentDTO(
                0, dto.InvoiceID, dto.PaymentAmount, dto.PaymentDate
            );

            var validation = PaymentValidation.ValidateAddPayment(paymentDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var asyncValidation = await PaymentValidation.ValidateAddPaymentAsync(paymentDTO);

            if (!asyncValidation.Success)
                return BadRequest(asyncValidation.Message);

            var payment = new Payment(paymentDTO);

            var result = await payment.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetPaymentById", new { id = payment.PaymentID }, payment.PDTO);
        }

        [HttpPut("Update", Name = "UpdatePayment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PaymentDTO>> UpdatePayment([FromBody] UpdatePaymentDTO dto)
        {
            var paymentDTO = new PaymentDTO(
                dto.PaymentID, dto.InvoiceID, dto.PaymentAmount, dto.PaymentDate
            );

            var validation = await PaymentValidation.ValidateUpdatePaymentAsync(paymentDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var payment = new Payment(paymentDTO, enMode.Update);

            var result = await payment.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(payment.PDTO);
        }

        [HttpGet("GetPage", Name = "GetPaymentsPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetPaymentsPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await Payment.GetPaymentsPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }

        [HttpDelete("Delete/{id}", Name = "DeletePayment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeletePayment(int id)
        {
            var validation = await PaymentValidation.ValidateDeletePaymentAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await Payment.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
