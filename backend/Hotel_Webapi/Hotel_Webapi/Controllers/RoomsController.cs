using Hotel_Webapi.DTOs;
using Hotel_Webapi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Webapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _service;

        public RoomsController(IRoomService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomDto>>> GetRooms()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoomDto>> GetRoom(int id)
        {
            var room = await _service.GetByIdAsync(id);

            return room is null ? NotFound() : Ok(room);
        }

        [HttpPost]
        public async Task<ActionResult<RoomDto>> CreateRoom(RoomDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetRoom), new { id = result.RoomId }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRoom(int id, RoomDto dto)
        {
            return await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            return await _service.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }
}
