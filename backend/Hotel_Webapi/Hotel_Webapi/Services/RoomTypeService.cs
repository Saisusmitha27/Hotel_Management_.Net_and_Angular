using Hotel_Webapi.Data;
using Hotel_Webapi.DTOs;
using Hotel_Webapi.Models;
using Hotel_Webapi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Webapi.Services
{
    public class RoomTypeService : IRoomTypeService
    {
        private readonly AppDbContext _context;

        public RoomTypeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<RoomTypeDto>> GetAllAsync()
        {
            return await _context.RoomTypes
                .AsNoTracking()
                .Select(roomType => ToDto(roomType))
                .ToListAsync();
        }

        public async Task<RoomTypeDto?> GetByIdAsync(int id)
        {
            var roomType = await _context.RoomTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.RoomTypeId == id);

            return roomType is null ? null : ToDto(roomType);
        }

        public async Task<RoomTypeDto> CreateAsync(RoomTypeDto dto)
        {
            var roomType = new RoomType
            {
                Name = dto.Name,
                Description = dto.Description,
                Capacity = dto.Capacity
            };

            _context.RoomTypes.Add(roomType);
            await _context.SaveChangesAsync();
            return ToDto(roomType);
        }

        public async Task<bool> UpdateAsync(int id, RoomTypeDto dto)
        {
            var roomType = await _context.RoomTypes.FindAsync(id);
            if (roomType is null)
            {
                return false;
            }

            roomType.Name = dto.Name;
            roomType.Description = dto.Description;
            roomType.Capacity = dto.Capacity;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var roomType = await _context.RoomTypes.FindAsync(id);
            if (roomType is null)
            {
                return false;
            }

            _context.RoomTypes.Remove(roomType);
            await _context.SaveChangesAsync();
            return true;
        }

        private static RoomTypeDto ToDto(RoomType roomType) => new()
        {
            RoomTypeId = roomType.RoomTypeId,
            Name = roomType.Name,
            Description = roomType.Description,
            Capacity = roomType.Capacity
        };
    }
}
