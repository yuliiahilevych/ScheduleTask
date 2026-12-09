using Schedule_db.Data;
using Schedule_db.Models;

namespace Schedule_db.Repositories
{
    // ORM 
    public class DepartmentRepository
    {
        public List<Department> GetAll()
        {
            using var db = new ScheduleContext();
            return db.Departments.OrderBy(d => d.Name).ToList();
        }

        public void Add(Department department)
        {
            using var db = new ScheduleContext();
            db.Departments.Add(department);
            db.SaveChanges();            // INSERT
        }

        public void Update(Department department)
        {
            using var db = new ScheduleContext();
            var d = db.Departments.Find(department.DepartmentId);
            if (d == null) return;

            d.Name = department.Name;
            db.SaveChanges();            // UPDATE
        }

        public void Delete(int departmentId)
        {
            using var db = new ScheduleContext();
            var d = db.Departments.Find(departmentId);
            if (d == null) return;

            db.Departments.Remove(d);
            db.SaveChanges();            // DELETE
        }
    }
}
