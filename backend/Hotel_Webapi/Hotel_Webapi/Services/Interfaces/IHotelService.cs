using Hotel_Webapi.DTOs;

namespace Hotel_Webapi.Services.Interfaces
{
    public interface IHotelService
    {
        Task<IReadOnlyList<HotelDto>> GetAllAsync();
    }
}
