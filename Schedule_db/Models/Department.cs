namespace Schedule_db.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; } = "";
        public int? HeadTeacherId { get; set; }

        public override string ToString() => Name;
    }
}
