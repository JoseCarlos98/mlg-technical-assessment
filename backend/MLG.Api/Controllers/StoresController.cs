using Microsoft.AspNetCore.Mvc;
using MLG.Business.DTOs;
using MLG.Business.Services;

namespace MLG.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StoresController : ControllerBase
    {
        private readonly StoreService _storeService;

        public StoresController(StoreService storeService)
        {
            _storeService = storeService;
        }

        [HttpGet]
        public async Task<ActionResult<List<StoreDto>>> GetAll()
        {
            var stores = await _storeService.GetAllAsync();

            return Ok(stores);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<StoreDto>> GetById(int id)
        {
            var store = await _storeService.GetByIdAsync(id);

            if (store == null)
            {
                return NotFound();
            }

            return Ok(store);
        }

        [HttpPost]
        public async Task<ActionResult<StoreDto>> Create([FromBody] StoreRequestDto request)
        {
            var store = await _storeService.CreateAsync(request);

            return CreatedAtAction(nameof(GetById), new { id = store.Id }, store);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<StoreDto>> Update(int id, [FromBody] StoreRequestDto request)
        {
            var store = await _storeService.UpdateAsync(id, request);

            if (store == null)
            {
                return NotFound();
            }

            return Ok(store);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _storeService.DeleteAsync(id);

            return result switch
            {
                StoreDeleteResult.Deleted => NoContent(),
                StoreDeleteResult.NotFound => NotFound(),
                StoreDeleteResult.HasProducts => Conflict("The store has associated products."),
                _ => StatusCode(500)
            };
        }
    }
}