using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.InventoryTransaction;
using GMS.DataAccess.DTOs.InventoryTransaction;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/InventoryTransactionAPI")]
    [ApiController]
    public class InventoryTransactionController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllInventoryTransactions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<InventoryTransactionDTO>>> GetAllInventoryTransactions()
        {
            var transactions = await InventoryTransaction.GetAllInventoryTransactions();

            if (transactions.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(transactions);
        }

        [HttpGet("GetById/{id}", Name = "GetInventoryTransactionById")]
        [ProducesResponseType(typeof(InventoryTransactionDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InventoryTransactionDTO>> GetInventoryTransactionById(int id)
        {
            var validation = await InventoryTransactionValidation.ValidateGetInventoryTransactionAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var transaction = await InventoryTransaction.Find(id);

            return Ok(transaction!.ITDTO);
        }

        [HttpGet("GetByProductId/{productId}", Name = "GetInventoryTransactionsByProductId")]
        [ProducesResponseType(typeof(List<InventoryTransactionDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<InventoryTransactionDTO>>> GetInventoryTransactionsByProductId(int productId)
        {
            var transactions = await InventoryTransaction.GetByProductId(productId);
            return Ok(transactions);
        }

        [HttpPost("Add", Name = "AddInventoryTransaction")]
        [ProducesResponseType(typeof(InventoryTransactionDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InventoryTransactionDTO>> AddInventoryTransaction([FromBody] AddInventoryTransactionDTO dto)
        {
            var transactionDTO = new InventoryTransactionDTO(
                0, dto.ProductID, dto.TransactionType, dto.Quantity,
                dto.TransactionDate, dto.CreatedByUserID, dto.Notes
            );

            var validation = InventoryTransactionValidation.ValidateAddInventoryTransaction(transactionDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var asyncValidation = await InventoryTransactionValidation.ValidateAddInventoryTransactionAsync(transactionDTO);

            if (!asyncValidation.Success)
                return BadRequest(asyncValidation.Message);

            var transaction = new InventoryTransaction(transactionDTO);

            var result = await transaction.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetInventoryTransactionById", new { id = transaction.InventoryTransactionID }, transaction.ITDTO);
        }

        [HttpPut("Update", Name = "UpdateInventoryTransaction")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InventoryTransactionDTO>> UpdateInventoryTransaction([FromBody] UpdateInventoryTransactionDTO dto)
        {
            var transactionDTO = new InventoryTransactionDTO(
                dto.InventoryTransactionID, dto.ProductID, dto.TransactionType, dto.Quantity,
                dto.TransactionDate, dto.CreatedByUserID, dto.Notes
            );

            var validation = await InventoryTransactionValidation.ValidateUpdateInventoryTransactionAsync(transactionDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var transaction = new InventoryTransaction(transactionDTO, enMode.Update);

            var result = await transaction.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(transaction.ITDTO);
        }

        [HttpGet("GetPage", Name = "GetInventoryTransactionsPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetInventoryTransactionsPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await InventoryTransaction.GetInventoryTransactionsPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }

        [HttpDelete("Delete/{id}", Name = "DeleteInventoryTransaction")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteInventoryTransaction(int id)
        {
            var validation = await InventoryTransactionValidation.ValidateDeleteInventoryTransactionAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await InventoryTransaction.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
