using Hotel_Webapi.DTOs;

namespace Hotel_Webapi.Services.Interfaces
{
    public interface IRoomTypeService
    {
        Task<IReadOnlyList<RoomTypeDto>> GetAllAsync();
        Task<RoomTypeDto?> GetByIdAsync(int id);
        Task<RoomTypeDto> CreateAsync(RoomTypeDto dto);
        Task<bool> UpdateAsync(int id, RoomTypeDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
