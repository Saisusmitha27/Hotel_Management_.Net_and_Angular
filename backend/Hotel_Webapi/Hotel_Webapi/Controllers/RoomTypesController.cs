using Hotel_Webapi.DTOs;
using Hotel_Webapi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Webapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomTypesController : ControllerBase
    {
        private readonly IRoomTypeService _service;

        public RoomTypesController(IRoomTypeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomTypeDto>>> GetRoomTypes()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoomTypeDto>> GetRoomType(int id)
        {
            var roomType = await _service.GetByIdAsync(id);

            return roomType is null ? NotFound() : Ok(roomType);
        }

        [HttpPost]
        public async Task<ActionResult<RoomTypeDto>> CreateRoomType(RoomTypeDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetRoomType), new { id = result.RoomTypeId }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRoomType(int id, RoomTypeDto dto)
        {
            return await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRoomType(int id)
        {
            return await _service.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }
}
