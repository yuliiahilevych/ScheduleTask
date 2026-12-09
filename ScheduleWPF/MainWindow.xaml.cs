using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Schedule_db.Models;
using Schedule_db.Repositories;

namespace ScheduleWPF
{
    public partial class MainWindow : Window
    {
        private readonly GroupRepository groups = new GroupRepository();
        private readonly StudentRepository students = new StudentRepository();
        private readonly TeacherRepository teachers = new TeacherRepository();    
        private readonly ScheduleRepository schedule = new ScheduleRepository();  
        private readonly DepartmentRepository departments = new DepartmentRepository();   
        private readonly SubjectRepository subjects = new SubjectRepository();           
        private readonly ClassroomRepository classrooms = new ClassroomRepository();     

        private static readonly string[] Days =
            { "Понеділок", "Вівторок", "Середа", "Четвер", "П'ятниця", "Субота" };

        private readonly StudentGroup allGroupsItem = new StudentGroup { GroupId = 0, GroupName = "Усі групи" };

        // пагінація
        private const int PageSize = 10;
        private int currentPage = 1;
        private int totalPages = 1;


        private string sortBy = "LastName";
        private bool sortDescending = false;

        // пагінація викладачів
        private int teacherPage = 1;
        private int teacherTotalPages = 1;
        private readonly Department allDepartmentsItem = new Department { DepartmentId = 0, Name = "Усі кафедри" };

        public MainWindow()
        {
            InitializeComponent();

            ScheduleDayBox.ItemsSource = new[] { "Усі дні" }.Concat(Days).ToList();
            ScheduleDayBox.SelectedIndex = 0;

            LessonDayBox.ItemsSource = Days;
            LessonDayBox.SelectedIndex = 0;
            LessonNumberBox.ItemsSource = Enumerable.Range(1, 8).ToList();
            LessonNumberBox.SelectedIndex = 0;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Run(() =>
            {
                LoadGroups();
                LoadStudents();
                LoadDepartments();
                LoadTeachers();
                LoadSubjects();
                LoadClassrooms();
                LoadSchedule();
            });
        }

 
        private void Run(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ErrorText(ex), "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static string ErrorText(Exception ex)
        {
            if (ex is DbUpdateException && ex.InnerException != null)
                ex = ex.InnerException;

            if (ex is PostgresException pe)
            {
                switch (pe.SqlState)
                {
                    case "23505": return $"Такий запис уже існує ({pe.ConstraintName}).";
                    case "23503": return "Запис пов'язаний з іншими даними, тому його не можна видалити.";
                    case "23514": return $"Неправильне значення ({pe.ConstraintName}).";
                    case "23502": return "Не заповнене обов'язкове поле.";
                    default: return pe.MessageText;
                }
            }

            if (ex is NpgsqlException)
                return "Немає з'єднання з базою даних.";

            return ex.Message;
        }

        private void Warn(string text) =>
            MessageBox.Show(text, "Увага", MessageBoxButton.OK, MessageBoxImage.Warning);

        private bool Confirm(string text) =>
            MessageBox.Show(text, "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question)
                == MessageBoxResult.Yes;

        private void SetStatus(string text) =>
            StatusText.Text = $"{DateTime.Now:HH:mm:ss}  {text}";


        private void LoadGroups()
        {
            var list = groups.GetAll();
            GroupsGrid.ItemsSource = list;

            int filterId = (FilterBox.SelectedItem as StudentGroup)?.GroupId ?? 0;
            var filterItems = new List<StudentGroup> { allGroupsItem };
            filterItems.AddRange(list);
            FilterBox.ItemsSource = filterItems;
            FilterBox.SelectedItem = filterItems.FirstOrDefault(g => g.GroupId == filterId) ?? allGroupsItem;

            StudentGroupBox.ItemsSource = list;
            LessonGroupBox.ItemsSource = list;

            string scheduleGroup = (ScheduleGroupBox.SelectedItem as StudentGroup)?.GroupName ?? "";
            var scheduleItems = new List<StudentGroup>(filterItems);
            ScheduleGroupBox.ItemsSource = scheduleItems;
            ScheduleGroupBox.SelectedItem = scheduleItems.FirstOrDefault(g => g.GroupName == scheduleGroup) ?? allGroupsItem;
        }

        private void GroupsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GroupsGrid.SelectedItem is StudentGroup g)
            {
                GroupNameBox.Text = g.GroupName;
                CourseBox.Text = g.CourseNumber.ToString();
                CountBox.Text = g.StudentsCount.ToString();
            }
        }

        private StudentGroup? ReadGroupForm()
        {
            string name = GroupNameBox.Text.Trim();
            if (name == "")
            {
                Warn("Введіть назву групи.");
                return null;
            }
            if (!int.TryParse(CourseBox.Text, out int course) || course < 1 || course > 6)
            {
                Warn("Курс має бути числом від 1 до 6.");
                return null;
            }
            return new StudentGroup { GroupName = name, CourseNumber = course };
        }

        private void GroupClear_Click(object sender, RoutedEventArgs e)
        {
            GroupsGrid.SelectedItem = null;
            GroupNameBox.Clear();
            CourseBox.Clear();
            CountBox.Clear();
        }

        private void GroupAdd_Click(object sender, RoutedEventArgs e)
        {
            var g = ReadGroupForm();
            if (g == null) return;

            Run(() =>
            {
                groups.Add(g);
                LoadGroups();
                GroupClear_Click(sender, e);
                SetStatus($"Групу «{g.GroupName}» додано.");
            });
        }

        private void GroupUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (GroupsGrid.SelectedItem is not StudentGroup selected)
            {
                Warn("Виберіть групу в таблиці.");
                return;
            }
            var g = ReadGroupForm();
            if (g == null) return;
            g.GroupId = selected.GroupId;

            Run(() =>
            {
                groups.Update(g);
                LoadGroups();
                LoadStudents();
                SetStatus($"Групу «{g.GroupName}» оновлено.");
            });
        }

        private void GroupDelete_Click(object sender, RoutedEventArgs e)
        {
            if (GroupsGrid.SelectedItem is not StudentGroup g)
            {
                Warn("Виберіть групу в таблиці.");
                return;
            }

            Run(() =>
            {
                if (groups.HasStudents(g.GroupId))
                {
                    Warn("У цій групі є студенти. Спочатку видаліть їх.");
                    return;
                }
                if (!Confirm($"Видалити групу «{g.GroupName}»?")) return;

                groups.Delete(g.GroupId);
                LoadGroups();
                GroupClear_Click(sender, e);
                SetStatus($"Групу «{g.GroupName}» видалено.");
            });
        }


        private void LoadStudents()
        {
            int groupId = (FilterBox.SelectedItem as StudentGroup)?.GroupId ?? 0;
            string search = SearchBox.Text.Trim();

            int total = students.Count(groupId, search);
            totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            if (currentPage > totalPages) currentPage = totalPages;

            StudentsGrid.ItemsSource = students.GetPage(groupId, search, currentPage, PageSize,
                                                        sortBy, sortDescending);

            foreach (var column in StudentsGrid.Columns)
                column.SortDirection = column.SortMemberPath != sortBy ? null
                    : sortDescending ? ListSortDirection.Descending : ListSortDirection.Ascending;

            PageText.Text = $"Сторінка {currentPage} з {totalPages}  (знайдено: {total})";
            PrevButton.IsEnabled = currentPage > 1;
            NextButton.IsEnabled = currentPage < totalPages;
        }

        // кількість студентів у групах змінює тригер, тому оновлюємо таблицю груп
        private void RefreshGroupsGrid() => GroupsGrid.ItemsSource = groups.GetAll();

        private void FilterBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            currentPage = 1;
            Run(LoadStudents);
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            currentPage = 1;
            Run(LoadStudents);
        }

        private void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) Search_Click(sender, e);
        }

        private void StudentsGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;
            string column = e.Column.SortMemberPath;

            sortDescending = sortBy == column && !sortDescending; 
            sortBy = column;
            currentPage = 1;
            Run(LoadStudents);
        }

        private void PrevPage_Click(object sender, RoutedEventArgs e)
        {
            currentPage--;
            Run(LoadStudents);
        }

        private void NextPage_Click(object sender, RoutedEventArgs e)
        {
            currentPage++;
            Run(LoadStudents);
        }

        private void StudentsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StudentsGrid.SelectedItem is Student s)
            {
                StudentGroupBox.SelectedItem = (StudentGroupBox.ItemsSource as List<StudentGroup>)?
                    .FirstOrDefault(g => g.GroupId == s.GroupId);
                LastNameBox.Text = s.LastName;
                FirstNameBox.Text = s.FirstName;
                EmailBox.Text = s.Email;
                BirthDatePicker.SelectedDate = s.BirthDate;
            }
        }

        private Student? ReadStudentForm()
        {
            if (StudentGroupBox.SelectedItem is not StudentGroup group)
            {
                Warn("Виберіть групу.");
                return null;
            }
            string last = LastNameBox.Text.Trim();
            string first = FirstNameBox.Text.Trim();
            if (last == "" || first == "")
            {
                Warn("Введіть прізвище та ім'я.");
                return null;
            }
            if (BirthDatePicker.SelectedDate == null)
            {
                Warn("Виберіть дату народження.");
                return null;
            }
            string email = EmailBox.Text.Trim();

            return new Student
            {
                GroupId = group.GroupId,
                LastName = last,
                FirstName = first,
                Email = email == "" ? null : email,
                BirthDate = BirthDatePicker.SelectedDate
            };
        }

        private void StudentClear_Click(object sender, RoutedEventArgs e)
        {
            StudentsGrid.SelectedItem = null;
            StudentGroupBox.SelectedItem = null;
            LastNameBox.Clear();
            FirstNameBox.Clear();
            EmailBox.Clear();
            BirthDatePicker.SelectedDate = null;
        }

        private void StudentAdd_Click(object sender, RoutedEventArgs e)
        {
            var s = ReadStudentForm();
            if (s == null) return;

            Run(() =>
            {
                students.Add(s);
                LoadStudents();
                RefreshGroupsGrid();
                StudentClear_Click(sender, e);
                SetStatus($"Студента {s.LastName} {s.FirstName} додано.");
            });
        }

        private void StudentUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsGrid.SelectedItem is not Student selected)
            {
                Warn("Виберіть студента в таблиці.");
                return;
            }
            var s = ReadStudentForm();
            if (s == null) return;
            s.StudentId = selected.StudentId;

            Run(() =>
            {
                students.Update(s);
                LoadStudents();
                RefreshGroupsGrid();
                SetStatus($"Студента {s.LastName} {s.FirstName} оновлено.");
            });
        }

        private void StudentDelete_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsGrid.SelectedItem is not Student s)
            {
                Warn("Виберіть студента в таблиці.");
                return;
            }
            if (!Confirm($"Видалити студента {s.LastName} {s.FirstName}?")) return;

            Run(() =>
            {
                students.Delete(s.StudentId);
                LoadStudents();
                RefreshGroupsGrid();
                StudentClear_Click(sender, e);
                SetStatus($"Студента {s.LastName} {s.FirstName} видалено.");
            });
        }



        private void LoadDepartments()
        {
            var deps = departments.GetAll();
            DepartmentsGrid.ItemsSource = deps;
            TeacherDepartmentBox.ItemsSource = deps;

            var filterItems = new List<Department> { allDepartmentsItem };
            filterItems.AddRange(deps);
            TeacherDepFilterBox.ItemsSource = filterItems;
            TeacherDepFilterBox.SelectedItem = allDepartmentsItem;
        }

        private void LoadTeachers()
        {
            string search = TeacherSearchBox.Text.Trim();
            int depId = (TeacherDepFilterBox.SelectedItem as Department)?.DepartmentId ?? 0;

            int total = teachers.Count(search, depId);
            teacherTotalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            if (teacherPage > teacherTotalPages) teacherPage = teacherTotalPages;

            TeachersGrid.ItemsSource = teachers.GetPage(search, depId, teacherPage, PageSize);

            TeacherPageText.Text = $"Сторінка {teacherPage} з {teacherTotalPages}  (знайдено: {total})";
            TeacherPrevButton.IsEnabled = teacherPage > 1;
            TeacherNextButton.IsEnabled = teacherPage < teacherTotalPages;

            LessonTeacherBox.ItemsSource = teachers.GetAll();   // для форми "Нова пара"
        }

        private void TeacherDepFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            teacherPage = 1;
            Run(LoadTeachers);
        }

        private void TeacherSearch_Click(object sender, RoutedEventArgs e)
        {
            teacherPage = 1;
            Run(LoadTeachers);
        }

        private void TeacherSearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) TeacherSearch_Click(sender, e);
        }

        private void TeacherPrev_Click(object sender, RoutedEventArgs e)
        {
            teacherPage--;
            Run(LoadTeachers);
        }

        private void TeacherNext_Click(object sender, RoutedEventArgs e)
        {
            teacherPage++;
            Run(LoadTeachers);
        }

        private void TeachersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TeachersGrid.SelectedItem is Teacher t)
            {
                TeacherDepartmentBox.SelectedItem = (TeacherDepartmentBox.ItemsSource as List<Department>)?
                    .FirstOrDefault(d => d.DepartmentId == t.DepartmentId);
                TeacherLastNameBox.Text = t.LastName;
                TeacherFirstNameBox.Text = t.FirstName;
                TeacherPositionBox.Text = t.Position;
                TeacherEmailBox.Text = t.Email;
                TeacherPhoneBox.Text = t.Phone;
            }
        }

        private Teacher? ReadTeacherForm()
        {
            if (TeacherDepartmentBox.SelectedItem is not Department dep)
            {
                Warn("Виберіть кафедру.");
                return null;
            }
            string last = TeacherLastNameBox.Text.Trim();
            string first = TeacherFirstNameBox.Text.Trim();
            if (last == "" || first == "")
            {
                Warn("Введіть прізвище та ім'я.");
                return null;
            }
            string position = TeacherPositionBox.Text.Trim();
            string email = TeacherEmailBox.Text.Trim();
            string phone = TeacherPhoneBox.Text.Trim();

            return new Teacher
            {
                DepartmentId = dep.DepartmentId,
                LastName = last,
                FirstName = first,
                Position = position == "" ? null : position,
                Email = email == "" ? null : email,
                Phone = phone == "" ? null : phone
            };
        }

        private void TeacherClear_Click(object sender, RoutedEventArgs e)
        {
            TeachersGrid.SelectedItem = null;
            TeacherDepartmentBox.SelectedItem = null;
            TeacherLastNameBox.Clear();
            TeacherFirstNameBox.Clear();
            TeacherPositionBox.Text = "";
            TeacherEmailBox.Clear();
            TeacherPhoneBox.Clear();
        }

        private void TeacherAdd_Click(object sender, RoutedEventArgs e)
        {
            var t = ReadTeacherForm();
            if (t == null) return;

            Run(() =>
            {
                teachers.Add(t);
                LoadTeachers();
                TeacherClear_Click(sender, e);
                SetStatus($"Викладача {t.LastName} {t.FirstName} додано.");
            });
        }

        private void TeacherUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (TeachersGrid.SelectedItem is not Teacher selected)
            {
                Warn("Виберіть викладача в таблиці.");
                return;
            }
            var t = ReadTeacherForm();
            if (t == null) return;
            t.TeacherId = selected.TeacherId;

            Run(() =>
            {
                teachers.Update(t);
                LoadTeachers();
                LoadSchedule();   // прізвище викладача є в розкладі
                SetStatus($"Викладача {t.LastName} {t.FirstName} оновлено.");
            });
        }

        private void TeacherDelete_Click(object sender, RoutedEventArgs e)
        {
            if (TeachersGrid.SelectedItem is not Teacher t)
            {
                Warn("Виберіть викладача в таблиці.");
                return;
            }
            if (!Confirm($"Видалити викладача {t.LastName} {t.FirstName}?")) return;

            Run(() =>
            {
                teachers.Delete(t.TeacherId);
                LoadTeachers();
                TeacherClear_Click(sender, e);
                SetStatus($"Викладача {t.LastName} {t.FirstName} видалено.");
            });
        }



        private void DepartmentsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DepartmentsGrid.SelectedItem is Department d)
                DepartmentNameBox.Text = d.Name;
        }

        private Department? ReadDepartmentForm()
        {
            string name = DepartmentNameBox.Text.Trim();
            if (name == "")
            {
                Warn("Введіть назву кафедри.");
                return null;
            }
            return new Department { Name = name };
        }

        private void DepartmentClear_Click(object sender, RoutedEventArgs e)
        {
            DepartmentsGrid.SelectedItem = null;
            DepartmentNameBox.Clear();
        }

        private void DepartmentAdd_Click(object sender, RoutedEventArgs e)
        {
            var d = ReadDepartmentForm();
            if (d == null) return;

            Run(() =>
            {
                departments.Add(d);
                LoadDepartments();
                DepartmentClear_Click(sender, e);
                SetStatus($"Кафедру «{d.Name}» додано.");
            });
        }

        private void DepartmentUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (DepartmentsGrid.SelectedItem is not Department selected)
            {
                Warn("Виберіть кафедру в таблиці.");
                return;
            }
            var d = ReadDepartmentForm();
            if (d == null) return;
            d.DepartmentId = selected.DepartmentId;

            Run(() =>
            {
                departments.Update(d);
                LoadDepartments();
                LoadTeachers();   // назва кафедри є в списку викладачів
                SetStatus($"Кафедру «{d.Name}» оновлено.");
            });
        }

        private void DepartmentDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DepartmentsGrid.SelectedItem is not Department d)
            {
                Warn("Виберіть кафедру в таблиці.");
                return;
            }
            if (!Confirm($"Видалити кафедру «{d.Name}»?")) return;

            Run(() =>
            {
                departments.Delete(d.DepartmentId);
                LoadDepartments();
                LoadTeachers();
                DepartmentClear_Click(sender, e);
                SetStatus($"Кафедру «{d.Name}» видалено.");
            });
        }



        private void LoadSubjects()
        {
            SubjectsGrid.ItemsSource = subjects.GetAll(SubjectSearchBox.Text.Trim());
            LoadLessonForm();
        }

        private void SubjectSearch_Click(object sender, RoutedEventArgs e) => Run(LoadSubjects);

        private void SubjectSearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) Run(LoadSubjects);
        }

        private void SubjectsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SubjectsGrid.SelectedItem is Subject s)
            {
                SubjectNameBox.Text = s.Name;
                SubjectCreditsBox.Text = s.Credits.ToString();
                SubjectHoursBox.Text = s.TotalHours.ToString();
            }
        }

        private Subject? ReadSubjectForm()
        {
            string name = SubjectNameBox.Text.Trim();
            if (name == "")
            {
                Warn("Введіть назву предмета.");
                return null;
            }
            if (!short.TryParse(SubjectCreditsBox.Text, out short credits) || credits <= 0)
            {
                Warn("Кредити мають бути числом більше 0.");
                return null;
            }
            if (!short.TryParse(SubjectHoursBox.Text, out short hours) || hours <= 0)
            {
                Warn("Кількість годин має бути числом більше 0.");
                return null;
            }
            return new Subject { Name = name, Credits = credits, TotalHours = hours };
        }

        private void SubjectClear_Click(object sender, RoutedEventArgs e)
        {
            SubjectsGrid.SelectedItem = null;
            SubjectNameBox.Clear();
            SubjectCreditsBox.Clear();
            SubjectHoursBox.Clear();
        }

        private void SubjectAdd_Click(object sender, RoutedEventArgs e)
        {
            var s = ReadSubjectForm();
            if (s == null) return;

            Run(() =>
            {
                subjects.Add(s);
                LoadSubjects();
                SubjectClear_Click(sender, e);
                SetStatus($"Предмет «{s.Name}» додано.");
            });
        }

        private void SubjectUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectsGrid.SelectedItem is not Subject selected)
            {
                Warn("Виберіть предмет в таблиці.");
                return;
            }
            var s = ReadSubjectForm();
            if (s == null) return;
            s.SubjectId = selected.SubjectId;

            Run(() =>
            {
                subjects.Update(s);
                LoadSubjects();
                LoadSchedule();   // назва предмета є в розкладі
                SetStatus($"Предмет «{s.Name}» оновлено.");
            });
        }

        private void SubjectDelete_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectsGrid.SelectedItem is not Subject s)
            {
                Warn("Виберіть предмет в таблиці.");
                return;
            }
            if (!Confirm($"Видалити предмет «{s.Name}»?")) return;

            Run(() =>
            {
                subjects.Delete(s.SubjectId);
                LoadSubjects();
                SubjectClear_Click(sender, e);
                SetStatus($"Предмет «{s.Name}» видалено.");
            });
        }



        private void LoadClassrooms()
        {
            ClassroomsGrid.ItemsSource = classrooms.GetAll();
            LoadLessonForm();
        }

        private void ClassroomsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ClassroomsGrid.SelectedItem is Classroom c)
            {
                ClassroomBuildingBox.Text = c.Building;
                ClassroomRoomBox.Text = c.RoomNumber;
                ClassroomCapacityBox.Text = c.Capacity.ToString();
            }
        }

        private Classroom? ReadClassroomForm()
        {
            string building = ClassroomBuildingBox.Text.Trim();
            string room = ClassroomRoomBox.Text.Trim();
            if (building == "" || room == "")
            {
                Warn("Введіть корпус і номер аудиторії.");
                return null;
            }
            if (!short.TryParse(ClassroomCapacityBox.Text, out short capacity) || capacity <= 0)
            {
                Warn("Кількість місць має бути числом більше 0.");
                return null;
            }
            return new Classroom { Building = building, RoomNumber = room, Capacity = capacity };
        }

        private void ClassroomClear_Click(object sender, RoutedEventArgs e)
        {
            ClassroomsGrid.SelectedItem = null;
            ClassroomBuildingBox.Clear();
            ClassroomRoomBox.Clear();
            ClassroomCapacityBox.Clear();
        }

        private void ClassroomAdd_Click(object sender, RoutedEventArgs e)
        {
            var c = ReadClassroomForm();
            if (c == null) return;

            Run(() =>
            {
                classrooms.Add(c);
                LoadClassrooms();
                ClassroomClear_Click(sender, e);
                SetStatus($"Аудиторію {c.Building}, {c.RoomNumber} додано.");
            });
        }

        private void ClassroomUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (ClassroomsGrid.SelectedItem is not Classroom selected)
            {
                Warn("Виберіть аудиторію в таблиці.");
                return;
            }
            var c = ReadClassroomForm();
            if (c == null) return;
            c.ClassroomId = selected.ClassroomId;

            Run(() =>
            {
                classrooms.Update(c);
                LoadClassrooms();
                LoadSchedule();   // аудиторія є в розкладі
                SetStatus($"Аудиторію {c.Building}, {c.RoomNumber} оновлено.");
            });
        }

        private void ClassroomDelete_Click(object sender, RoutedEventArgs e)
        {
            if (ClassroomsGrid.SelectedItem is not Classroom c)
            {
                Warn("Виберіть аудиторію в таблиці.");
                return;
            }
            if (!Confirm($"Видалити аудиторію {c.Building}, {c.RoomNumber}?")) return;

            Run(() =>
            {
                classrooms.Delete(c.ClassroomId);
                LoadClassrooms();
                ClassroomClear_Click(sender, e);
                SetStatus($"Аудиторію {c.Building}, {c.RoomNumber} видалено.");
            });
        }


        // ==================== РОЗКЛАД ====================

        // ORM: читаємо представлення v_schedule
        private void LoadSchedule()
        {
            string groupName = (ScheduleGroupBox.SelectedItem as StudentGroup) is StudentGroup g && g.GroupId != 0
                ? g.GroupName : "";
            int weekday = ScheduleDayBox.SelectedIndex < 0 ? 0 : ScheduleDayBox.SelectedIndex;

            ScheduleGrid.ItemsSource = schedule.Get(groupName, weekday);
        }

        private void LoadLessonForm()
        {
            LessonSubjectBox.ItemsSource = schedule.GetSubjects();
            LessonClassroomBox.ItemsSource = schedule.GetClassrooms();
        }

        private void ScheduleFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            Run(LoadSchedule);
        }

        // native SQL: CALL add_lesson(...) - збережена процедура з пункту 7
        private void LessonAdd_Click(object sender, RoutedEventArgs e)
        {
            if (LessonGroupBox.SelectedItem is not StudentGroup group ||
                LessonSubjectBox.SelectedItem is not Subject subject ||
                LessonTeacherBox.SelectedItem is not Teacher teacher ||
                LessonClassroomBox.SelectedItem is not Classroom classroom)
            {
                Warn("Виберіть групу, предмет, викладача та аудиторію.");
                return;
            }
            int weekday = LessonDayBox.SelectedIndex + 1;
            int number = (int)LessonNumberBox.SelectedItem;
            string type = (string)((ComboBoxItem)LessonTypeBox.SelectedItem).Content;
            string week = (string)((ComboBoxItem)LessonWeekBox.SelectedItem).Tag;

            Run(() =>
            {
                schedule.AddLesson(subject.SubjectId, teacher.TeacherId, classroom.ClassroomId,
                                   weekday, number, type, week, group.GroupId);
                LoadSchedule();
                LoadTeachers();   // змінилась кількість пар викладача
                SetStatus($"Пару «{subject.Name}» для {group.GroupName} додано ({Days[weekday - 1]}, {number} пара).");
            });
        }

        // вибрали пару в таблиці: native SQL дістає її поля, і ми заповнюємо форму
        private void ScheduleGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ScheduleGrid.SelectedItem is not ScheduleRow row) return;

            Run(() =>
            {
                var l = schedule.GetLesson(row.LessonId);
                if (l == null) return;

                LessonGroupBox.SelectedItem = LessonGroupBox.Items.Cast<StudentGroup>()
                    .FirstOrDefault(g => g.GroupName == row.GroupName);
                LessonSubjectBox.SelectedItem = LessonSubjectBox.Items.Cast<Subject>()
                    .FirstOrDefault(x => x.SubjectId == l.SubjectId);
                LessonTeacherBox.SelectedItem = LessonTeacherBox.Items.Cast<Teacher>()
                    .FirstOrDefault(x => x.TeacherId == l.TeacherId);
                LessonClassroomBox.SelectedItem = LessonClassroomBox.Items.Cast<Classroom>()
                    .FirstOrDefault(x => x.ClassroomId == l.ClassroomId);
                LessonDayBox.SelectedIndex = l.Weekday - 1;
                LessonNumberBox.SelectedItem = l.LessonNumber;
                LessonTypeBox.SelectedItem = LessonTypeBox.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(i => (string)i.Content == l.LessonType);
                LessonWeekBox.SelectedItem = LessonWeekBox.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(i => (string)i.Tag == l.WeekType);
            });
        }

        private void LessonClear_Click(object sender, RoutedEventArgs e)
        {
            ScheduleGrid.SelectedItem = null;
            LessonGroupBox.SelectedItem = null;
            LessonSubjectBox.SelectedItem = null;
            LessonTeacherBox.SelectedItem = null;
            LessonClassroomBox.SelectedItem = null;
            LessonDayBox.SelectedIndex = 0;
            LessonNumberBox.SelectedIndex = 0;
            LessonTypeBox.SelectedIndex = 0;
            LessonWeekBox.SelectedIndex = 0;
        }

        private void LessonUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (ScheduleGrid.SelectedItem is not ScheduleRow row)
            {
                Warn("Виберіть пару в таблиці.");
                return;
            }
            if (LessonSubjectBox.SelectedItem is not Subject subject ||
                LessonTeacherBox.SelectedItem is not Teacher teacher ||
                LessonClassroomBox.SelectedItem is not Classroom classroom)
            {
                Warn("Виберіть предмет, викладача та аудиторію.");
                return;
            }

            var lesson = new LessonInfo
            {
                LessonId = row.LessonId,
                SubjectId = subject.SubjectId,
                TeacherId = teacher.TeacherId,
                ClassroomId = classroom.ClassroomId,
                Weekday = LessonDayBox.SelectedIndex + 1,
                LessonNumber = (int)LessonNumberBox.SelectedItem,
                LessonType = (string)((ComboBoxItem)LessonTypeBox.SelectedItem).Content,
                WeekType = (string)((ComboBoxItem)LessonWeekBox.SelectedItem).Tag
            };

            Run(() =>
            {
                schedule.UpdateLesson(lesson);
                LoadSchedule();
                LoadTeachers();   // кількість пар викладача могла змінитись
                SetStatus("Пару оновлено.");
            });
        }

        private void LessonDelete_Click(object sender, RoutedEventArgs e)
        {
            if (ScheduleGrid.SelectedItem is not ScheduleRow row)
            {
                Warn("Виберіть пару в таблиці.");
                return;
            }
            if (!Confirm($"Видалити пару «{row.Subject}» (для всіх її груп)?")) return;

            Run(() =>
            {
                schedule.DeleteLesson(row.LessonId);
                LoadSchedule();
                LoadTeachers();
                LessonClear_Click(sender, e);
                SetStatus($"Пару «{row.Subject}» видалено.");
            });
        }
    }
}
