namespace Hotel_Webapi.Models
{
    public class RoomType
    {
        public int RoomTypeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Capacity { get; set; }

        public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
