using Hotel_Webapi.DTOs;

namespace Hotel_Webapi.Services.Interfaces
{
    public interface IRoomService
    {
        Task<IReadOnlyList<RoomDto>> GetAllAsync();
        Task<RoomDto?> GetByIdAsync(int id);
        Task<RoomDto> CreateAsync(RoomDto dto);
        Task<bool> UpdateAsync(int id, RoomDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
