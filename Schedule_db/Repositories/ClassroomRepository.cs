using Schedule_db.Data;
using Schedule_db.Models;

namespace Schedule_db.Repositories
{
    //  ORM 
    public class ClassroomRepository
    {
        public List<Classroom> GetAll()
        {
            using var db = new ScheduleContext();
            return db.Classrooms.OrderBy(c => c.Building).ThenBy(c => c.RoomNumber).ToList();
        }

        public void Add(Classroom classroom)
        {
            using var db = new ScheduleContext();
            db.Classrooms.Add(classroom);
            db.SaveChanges();
        }

        public void Update(Classroom classroom)
        {
            using var db = new ScheduleContext();
            var c = db.Classrooms.Find(classroom.ClassroomId);
            if (c == null) return;

            c.Building = classroom.Building;
            c.RoomNumber = classroom.RoomNumber;
            c.Capacity = classroom.Capacity;
            db.SaveChanges();
        }

        public void Delete(int classroomId)
        {
            using var db = new ScheduleContext();
            var c = db.Classrooms.Find(classroomId);
            if (c == null) return;

            db.Classrooms.Remove(c);
            db.SaveChanges();
        }
    }
}
