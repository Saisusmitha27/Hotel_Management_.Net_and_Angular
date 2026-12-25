using Hotel_Webapi.DTOs;
using Hotel_Webapi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Webapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HotelsController : ControllerBase
    {
        private readonly IHotelService _hotelService;

        public HotelsController(IHotelService hotelService)
        {
            _hotelService = hotelService;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<HotelDto>>> GetHotels()
        {
            return Ok(await _hotelService.GetAllAsync());
        }
    }
}