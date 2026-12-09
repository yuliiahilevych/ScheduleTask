namespace Schedule_db.Models
{
    public class Classroom
    {
        public int ClassroomId { get; set; }
        public string Building { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public short Capacity { get; set; }

        public override string ToString() => $"{Building}, ауд. {RoomNumber} ({Capacity} місць)";
    }
}
