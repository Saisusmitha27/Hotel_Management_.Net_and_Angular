using Hotel_Webapi.Data;
using Hotel_Webapi.DTOs;
using Hotel_Webapi.Models;
using Hotel_Webapi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Webapi.Services
{
    public class RoomService : IRoomService
    {
        private readonly AppDbContext _context;

        public RoomService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<RoomDto>> GetAllAsync()
        {
            return await _context.Rooms
                .AsNoTracking()
                .Select(room => ToDto(room))
                .ToListAsync();
        }

        public async Task<RoomDto?> GetByIdAsync(int id)
        {
            var room = await _context.Rooms
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.RoomId == id);

            return room is null ? null : ToDto(room);
        }

        public async Task<RoomDto> CreateAsync(RoomDto dto)
        {
            var room = new Room
            {
                RoomNumber = dto.RoomNumber,
                HotelId = dto.HotelId,
                RoomTypeId = dto.RoomTypeId,
                PricePerNight = dto.PricePerNight,
                IsAvailable = dto.IsAvailable
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
            return ToDto(room);
        }

        public async Task<bool> UpdateAsync(int id, RoomDto dto)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room is null)
            {
                return false;
            }

            room.RoomNumber = dto.RoomNumber;
            room.HotelId = dto.HotelId;
            room.RoomTypeId = dto.RoomTypeId;
            room.PricePerNight = dto.PricePerNight;
            room.IsAvailable = dto.IsAvailable;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room is null)
            {
                return false;
            }

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
            return true;
        }

        private static RoomDto ToDto(Room room) => new()
        {
            RoomId = room.RoomId,
            RoomNumber = room.RoomNumber,
            HotelId = room.HotelId,
            RoomTypeId = room.RoomTypeId,
            PricePerNight = room.PricePerNight,
            IsAvailable = room.IsAvailable
        };
    }
}
