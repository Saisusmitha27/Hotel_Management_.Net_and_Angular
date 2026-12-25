using Hotel_Webapi.Data;
using Hotel_Webapi.DTOs;
using Hotel_Webapi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Hotel_Webapi.Models;

namespace Hotel_Webapi.Services
{
    public class HotelService : IHotelService
    {
        private readonly AppDbContext _context;

        public HotelService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<HotelDto>> GetAllAsync()
        {
            return await _context.Hotels
                .AsNoTracking()
                .Select(hotel => new HotelDto
                {
                    HotelId = hotel.HotelId,
                    Name = hotel.Name,
                    Description = hotel.Description,
                    Address = hotel.Address,
                    City = hotel.City
                })
                .ToListAsync();
        }
    }
}
