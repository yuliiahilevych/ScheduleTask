namespace Schedule_db.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }

        // ці  поля читає лише native SQL
        public short Credits { get; set; }
        public short TotalHours { get; set; }

        public override string ToString() => Name;
    }
}
