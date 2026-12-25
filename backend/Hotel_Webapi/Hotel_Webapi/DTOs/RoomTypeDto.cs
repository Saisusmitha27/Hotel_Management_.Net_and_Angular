namespace Hotel_Webapi.DTOs
{
    public class RoomTypeDto
    {
        public int RoomTypeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Capacity { get; set; }
    }
}
