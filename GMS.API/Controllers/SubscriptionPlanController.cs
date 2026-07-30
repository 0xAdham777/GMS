using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.SubscriptionPlan;
using GMS.DataAccess.DTOs.SubscriptionPlan;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/SubscriptionPlanAPI")]
    [ApiController]
    public class SubscriptionPlanController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllSubscriptionPlans")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<SubscriptionPlanDTO>>> GetAllSubscriptionPlans()
        {
            var plans = await SubscriptionPlan.GetAllSubscriptionPlans();

            if (plans.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(plans);
        }

        [HttpGet("GetById/{id}", Name = "GetSubscriptionPlanById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SubscriptionPlanDTO>> GetSubscriptionPlanById(int id)
        {
            var validation = await SubscriptionPlanValidation.ValidateGetSubscriptionPlanAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var plan = await SubscriptionPlan.Find(id);

            return Ok(plan!.SPDTO);
        }

        [HttpGet("Search/{value}", Name = "SearchSubscriptionPlans")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<SubscriptionPlanDTO>>> SearchSubscriptionPlans(string value)
        {
            var plans = await SubscriptionPlan.Search(value);

            if (plans.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(plans);
        }

        [HttpPost("Add", Name = "AddSubscriptionPlan")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SubscriptionPlanDTO>> AddSubscriptionPlan([FromBody] AddSubscriptionPlanDTO dto)
        {
            var planDTO = new SubscriptionPlanDTO(
                0, dto.PlanName, dto.DurationDays, dto.NumberOfSessions, dto.Price, dto.Description
            );

            var validation = await SubscriptionPlanValidation.ValidateAddSubscriptionPlanAsync(planDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var plan = new SubscriptionPlan(planDTO);

            var result = await plan.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetSubscriptionPlanById", new { id = plan.SubscriptionPlanID }, plan.SPDTO);
        }

        [HttpPut("Update", Name = "UpdateSubscriptionPlan")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SubscriptionPlanDTO>> UpdateSubscriptionPlan([FromBody] UpdateSubscriptionPlanDTO dto)
        {
            var planDTO = new SubscriptionPlanDTO(
                dto.SubscriptionPlanID, dto.PlanName, dto.DurationDays, dto.NumberOfSessions, dto.Price, dto.Description
            );

            var validation = await SubscriptionPlanValidation.ValidateUpdateSubscriptionPlanAsync(planDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var plan = new SubscriptionPlan(planDTO, enMode.Update);

            var result = await plan.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(plan.SPDTO);
        }

        [HttpGet("GetPage", Name = "GetSubscriptionPlansPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetSubscriptionPlansPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await SubscriptionPlan.GetSubscriptionPlansPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }

        [HttpDelete("Delete/{id}", Name = "DeleteSubscriptionPlan")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteSubscriptionPlan(int id)
        {
            var validation = await SubscriptionPlanValidation.ValidateDeleteSubscriptionPlanAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await SubscriptionPlan.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
