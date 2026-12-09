using Microsoft.EntityFrameworkCore;
using Schedule_db.Models;

namespace Schedule_db.Data
{
    public class ScheduleContext : DbContext
    {
        public DbSet<Teacher> Teachers => Set<Teacher>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<ScheduleRow> Schedule => Set<ScheduleRow>();
        public DbSet<TeacherLoad> TeacherLoads => Set<TeacherLoad>();
        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<Classroom> Classrooms => Set<Classroom>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseNpgsql(ConnectDb.ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder model)
        {
            model.Entity<Department>(e =>
            {
                e.ToTable("department");
                e.HasKey(d => d.DepartmentId);
                e.Property(d => d.DepartmentId).HasColumnName("department_id");
                e.Property(d => d.Name).HasColumnName("name");
                e.Property(d => d.HeadTeacherId).HasColumnName("head_teacher_id");
            });

            model.Entity<Teacher>(e =>
            {
                e.ToTable("teacher");
                e.HasKey(t => t.TeacherId);
                e.Property(t => t.TeacherId).HasColumnName("teacher_id");
                e.Property(t => t.DepartmentId).HasColumnName("department_id");
                e.Property(t => t.FirstName).HasColumnName("first_name");
                e.Property(t => t.LastName).HasColumnName("last_name");
                e.Property(t => t.Email).HasColumnName("email");
                e.Property(t => t.Position).HasColumnName("position");
                e.Property(t => t.Phone).HasColumnName("phone");
                e.Ignore(t => t.LessonsCount);   // береться з v_teacher_load

                e.HasOne(t => t.Department)
                 .WithMany()
                 .HasForeignKey(t => t.DepartmentId);
            });

            // представлення v_schedule
            model.Entity<ScheduleRow>(e =>
            {
                e.HasNoKey();
                e.ToView("v_schedule");
                e.Property(r => r.GroupName).HasColumnName("group_name");
                e.Property(r => r.Weekday).HasColumnName("weekday");
                e.Property(r => r.LessonNumber).HasColumnName("lesson_number");
                e.Property(r => r.Subject).HasColumnName("subject");
                e.Property(r => r.Teacher).HasColumnName("teacher");
                e.Property(r => r.Classroom).HasColumnName("classroom");
                e.Property(r => r.LessonType).HasColumnName("lesson_type");
                e.Property(r => r.WeekType).HasColumnName("week_type");
                e.Property(r => r.DayName).HasColumnName("day_name");
                e.Property(r => r.LessonId).HasColumnName("lesson_id");
            });

            // представлення v_teacher_load 
            model.Entity<TeacherLoad>(e =>
            {
                e.HasNoKey();
                e.ToView("v_teacher_load");
                e.Property(l => l.TeacherId).HasColumnName("teacher_id");
                e.Property(l => l.LessonsCount).HasColumnName("lessons_count");
            });

            model.Entity<Subject>(e =>
            {
                e.ToTable("subject");
                e.HasKey(s => s.SubjectId);
                e.Property(s => s.SubjectId).HasColumnName("subject_id");
                e.Property(s => s.Name).HasColumnName("name");  
                e.Property(s => s.Description).HasColumnName("description");
                e.Ignore(s => s.Credits);      // ці поля читає native SQL
                e.Ignore(s => s.TotalHours);
            });

            model.Entity<Classroom>(e =>
            {
                e.ToTable("classroom");
                e.HasKey(c => c.ClassroomId);
                e.Property(c => c.ClassroomId).HasColumnName("classroom_id");
                e.Property(c => c.Building).HasColumnName("building");
                e.Property(c => c.RoomNumber).HasColumnName("room_number");
                e.Property(c => c.Capacity).HasColumnName("capacity");
            });
        }
    }
}
