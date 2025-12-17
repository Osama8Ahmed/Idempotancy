using App_Idempotency.CQRS.Commands;
using App_Idempotency.Entitiy;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace App_Idempotency.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _medi;
        public OrdersController(IMediator medi)
        {
            _medi = medi;
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrder(
            [FromHeader(Name = "Idempotent-key")] string GuidReq,
            [FromBody] Order newOrder)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!Guid.TryParse(GuidReq, out Guid GuidReqparesd))
                return BadRequest("Invalid Idempotent-key format. It should be a valid GUID.");


            object? result = await _medi.Send(new CreateOrder(GuidReqparesd, newOrder));
            //return CreatedAtAction(nameof(CreateOrder), result);
            return Ok(result);
        }
    }
}
