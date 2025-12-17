using App_Idempotency.CQRS.Commands;
using App_Idempotency.CQRS.Queries;
using App_Idempotency.Entitiy;
using App_Idempotency.Implements;
using App_Idempotency.Interface;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace App_Idempotency.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly IRepo<item> _repo;
        private readonly IMediator _mediatR;
        public ItemsController(IRepo<item> repo, IMediator mediatR)
        {
            _repo = repo;
            _mediatR = mediatR;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllItems()
        {
            //var items = await _repo.GetAllAsync();
            var result = await _mediatR.Send(new GetAllItems());
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetItemById(int id)
        {
            //var item = await _repo.GetByIdAsync(id);
            //if (item == null)
            //    return NotFound();
            var item = await _mediatR.Send(new GetItemById(id));
            if (item == null)
                return NotFound();
            return Ok(item);
        }
        [HttpPost]
        public async Task<IActionResult> CreateItem([FromBody] item newItem)
        {
            //var createdItem = await _repo.Create(newItem);
            //if (createdItem == null)
            //    return BadRequest("Item could not be created.
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _mediatR.Send(new AddNewItem(newItem));
            return CreatedAtAction(nameof(GetItemById), new { id = result.Id }, result);
        }
    }
}
