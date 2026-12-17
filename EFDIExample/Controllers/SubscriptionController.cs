using Azure.Core;
using BLL.DTO;
using BLL.Services;
using Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using System.Numerics;

namespace EFDIExample.Controllers
{
    [Route("api/Subscription")]
    [ApiController]
    [Authorize(Policy = "UserPolicy")]
    public class SubscriptionController(SubscriptionService _subscriptionService): ControllerBase
    {
        [HttpGet("plans")]
        [AllowAnonymous]
        public async Task<ActionResult<List<SubscriptionPlanDto>>> GetAllPlansAsync()
        {
            Log.Information($"User asked for plans");
            var plans = await _subscriptionService.GetAllPlansAsync();
            return Ok(plans);
        }

        [HttpGet("mySubscription")]
        public async Task<ActionResult<UserSubscriptionDto>> GetMySubscription()
        {
            var userId = User.FindFirst("sub")?.Value;

            Log.Information($"User {userId} has asked for their subscripton.");
            var userSub = await _subscriptionService.GetMySubscriptionAsync(userId);
            if (userSub == null)
            {
                return NoContent(); // they dont have subscription
            }
            return Ok(userSub);
        }

        [HttpPost("subscribe")]
        public async Task<ActionResult> Subscribe([FromBody] SubscribeRequestDto request)
        {
            var userId = User.FindFirst("sub")?.Value;

            var result = await _subscriptionService.SubscribeAsync(userId, request.SubscriptionPlanId);
            if (result == 404)
                return NotFound();

            if (result == 400)
                return BadRequest();

            if (result == 201)
                return StatusCode(StatusCodes.Status201Created);
            Log.Information($"User {userId} subscribed to plan {request.SubscriptionPlanId}.");
            return Ok();
        } 


    }
}
