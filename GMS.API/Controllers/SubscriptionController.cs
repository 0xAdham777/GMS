using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.Subscription;
using GMS.DataAccess.DTOs.Subscription;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/SubscriptionAPI")]
    [ApiController]
    public class SubscriptionController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllSubscriptions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<SubscriptionDTO>>> GetAllSubscriptions()
        {
            var subscriptions = await Subscription.GetAllSubscriptions();

            if (subscriptions.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(subscriptions);
        }

        [HttpGet("GetById/{id}", Name = "GetSubscriptionById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SubscriptionDTO>> GetSubscriptionById(int id)
        {
            var validation = await SubscriptionValidation.ValidateGetSubscriptionAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var subscription = await Subscription.Find(id);

            return Ok(subscription!.SDTO);
        }

        [HttpPost("Add", Name = "AddSubscription")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SubscriptionDTO>> AddSubscription([FromBody] AddSubscriptionDTO dto)
        {
            var subscriptionDTO = new SubscriptionDTO(
                0, dto.MemberID, dto.SubscriptionPlanID, dto.StartDate, dto.EndDate,
                dto.RemainingSessions, dto.Status
            );

            var validation = SubscriptionValidation.ValidateAddSubscription(subscriptionDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var subscription = new Subscription(subscriptionDTO);

            var result = await subscription.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetSubscriptionById", new { id = subscription.SubscriptionID }, subscription.SDTO);
        }

        [HttpPost("Create", Name = "CreateSubscription")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SubscriptionDTO>> CreateSubscription([FromBody] CreateSubscriptionDTO dto)
        {
            var validation = await SubscriptionValidation.ValidateCreateSubscriptionAsync(dto);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var subscription = new Subscription(dto);

            var result = await subscription.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetSubscriptionById", new { id = subscription.SubscriptionID }, subscription.SDTO);
        }

        [HttpPut("Update", Name = "UpdateSubscription")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SubscriptionDTO>> UpdateSubscription([FromBody] UpdateSubscriptionDTO dto)
        {
            var subscriptionDTO = new SubscriptionDTO(
                dto.SubscriptionID, dto.MemberID, dto.SubscriptionPlanID, dto.StartDate, dto.EndDate,
                dto.RemainingSessions, dto.Status
            );

            var validation = await SubscriptionValidation.ValidateUpdateSubscriptionAsync(subscriptionDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var subscription = new Subscription(subscriptionDTO, enMode.Update);

            var result = await subscription.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(subscription.SDTO);
        }

        [HttpGet("GetPage", Name = "GetSubscriptionsPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetSubscriptionsPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await Subscription.GetSubscriptionsPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }

        [HttpDelete("Delete/{id}", Name = "DeleteSubscription")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteSubscription(int id)
        {
            var validation = await SubscriptionValidation.ValidateDeleteSubscriptionAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await Subscription.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
