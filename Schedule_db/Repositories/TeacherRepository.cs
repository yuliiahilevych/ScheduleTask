using Microsoft.EntityFrameworkCore;
using Schedule_db.Data;
using Schedule_db.Models;

namespace Schedule_db.Repositories
{
    // ORM
    public class TeacherRepository
    {
        public List<Teacher> GetAll()
        {
            using var db = new ScheduleContext();
            var list = db.Teachers
                         .Include(t => t.Department)   // JOIN з кафедрою
                         .OrderBy(t => t.LastName)
                         .ToList();
            FillLessonsCount(db, list);
            return list;
        }

        private static IQueryable<Teacher> Filter(ScheduleContext db, string search, int depId)
        {
            var query = db.Teachers.AsQueryable();
            if (search != "")
                query = query.Where(t => EF.Functions.ILike(t.LastName, search + "%"));
            if (depId != 0)
                query = query.Where(t => t.DepartmentId == depId);
            return query;
        }

        // одна сторінка викладачів (пагінація: Skip = OFFSET, Take = LIMIT)
        public List<Teacher> GetPage(string search, int depId, int page, int pageSize)
        {
            using var db = new ScheduleContext();
            var list = Filter(db, search, depId)
                       .Include(t => t.Department)
                       .OrderBy(t => t.LastName)
                       .ThenBy(t => t.TeacherId)
                       .Skip((page - 1) * pageSize)
                       .Take(pageSize)
                       .ToList();
            FillLessonsCount(db, list);
            return list;
        }

        // скільки всього викладачів підходить під пошук і фільтр (SELECT COUNT(*))
        public int Count(string search, int depId)
        {
            using var db = new ScheduleContext();
            return Filter(db, search, depId).Count();
        }

        // кількість пар беремо з представлення v_teacher_load
        private static void FillLessonsCount(ScheduleContext db, List<Teacher> list)
        {
            var loads = db.TeacherLoads.ToDictionary(l => l.TeacherId, l => l.LessonsCount);
            foreach (var t in list)
                t.LessonsCount = loads.GetValueOrDefault(t.TeacherId);
        }

        public List<Department> GetDepartments()
        {
            using var db = new ScheduleContext();
            return db.Departments.OrderBy(d => d.Name).ToList();
        }

        public void Add(Teacher teacher)
        {
            using var db = new ScheduleContext();
            teacher.Department = null;   // кафедру задаємо лише через DepartmentId
            db.Teachers.Add(teacher);
            db.SaveChanges();            // тут EF виконує INSERT
        }

        public void Update(Teacher teacher)
        {
            using var db = new ScheduleContext();
            var t = db.Teachers.Find(teacher.TeacherId);
            if (t == null) return;

            t.DepartmentId = teacher.DepartmentId;
            t.FirstName = teacher.FirstName;
            t.LastName = teacher.LastName;
            t.Email = teacher.Email;
            t.Position = teacher.Position;
            t.Phone = teacher.Phone;
            db.SaveChanges();            // тут EF виконує UPDATE лише змінених полів
        }

        public void Delete(int teacherId)
        {
            using var db = new ScheduleContext();
            var t = db.Teachers.Find(teacherId);
            if (t == null) return;

            db.Teachers.Remove(t);
            db.SaveChanges();            // тут EF виконує DELETE
        }
    }
}
