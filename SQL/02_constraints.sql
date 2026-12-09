-- список усіх обмежень
SELECT conrelid::regclass AS table_name, conname, contype, pg_get_constraintdef(oid)
FROM pg_constraint
WHERE connamespace = 'public'::regnamespace
  AND contype IN ('p', 'f', 'u', 'c')
ORDER BY table_name, contype;


BEGIN;
-- видалення старих дублікатів
ALTER TABLE lesson DROP CONSTRAINT IF EXISTS chk_lesson_week;
ALTER TABLE student_group DROP CONSTRAINT IF EXISTS chk_group_count;
ALTER TABLE subject DROP CONSTRAINT IF EXISTS chk_subject_hours;
ALTER TABLE student DROP CONSTRAINT IF EXISTS chk_student_birthdate;

-- lesson
ALTER TABLE lesson DROP CONSTRAINT IF EXISTS chk_lesson_weekday;
ALTER TABLE lesson ADD CONSTRAINT chk_lesson_weekday
    CHECK (weekday BETWEEN 1 AND 6);

ALTER TABLE lesson DROP CONSTRAINT IF EXISTS chk_lesson_number;
ALTER TABLE lesson ADD CONSTRAINT chk_lesson_number
    CHECK (lesson_number BETWEEN 1 AND 8);

ALTER TABLE lesson DROP CONSTRAINT IF EXISTS chk_lesson_type;
ALTER TABLE lesson ADD CONSTRAINT chk_lesson_type
    CHECK (lesson_type IN ('лекція', 'практика', 'лабораторна'));

ALTER TABLE lesson DROP CONSTRAINT IF EXISTS chk_lesson_week_type;
ALTER TABLE lesson ADD CONSTRAINT chk_lesson_week_type
    CHECK (week_type IN ('both', 'odd', 'even'));

-- викладач не може мати дві пари одночасно
ALTER TABLE lesson DROP CONSTRAINT IF EXISTS uq_lesson_teacher_slot;
ALTER TABLE lesson ADD CONSTRAINT uq_lesson_teacher_slot
    UNIQUE (teacher_id, weekday, lesson_number, week_type);

-- в аудиторії не може бути дві пари одночасно
ALTER TABLE lesson DROP CONSTRAINT IF EXISTS uq_lesson_classroom_slot;
ALTER TABLE lesson ADD CONSTRAINT uq_lesson_classroom_slot
    UNIQUE (classroom_id, weekday, lesson_number, week_type);

-- classroom
ALTER TABLE classroom DROP CONSTRAINT IF EXISTS chk_classroom_capacity;
ALTER TABLE classroom ADD CONSTRAINT chk_classroom_capacity
    CHECK (capacity > 0);

ALTER TABLE classroom DROP CONSTRAINT IF EXISTS uq_classroom_room;
ALTER TABLE classroom ADD CONSTRAINT uq_classroom_room
    UNIQUE (building, room_number);

-- subject
ALTER TABLE subject DROP CONSTRAINT IF EXISTS chk_subject_credits;
ALTER TABLE subject ADD CONSTRAINT chk_subject_credits
    CHECK (credits > 0 AND total_hours > 0);

-- student_group
ALTER TABLE student_group DROP CONSTRAINT IF EXISTS chk_group_course;
ALTER TABLE student_group ADD CONSTRAINT chk_group_course
    CHECK (course_number BETWEEN 1 AND 6);

ALTER TABLE student_group DROP CONSTRAINT IF EXISTS chk_group_students_count;
ALTER TABLE student_group ADD CONSTRAINT chk_group_students_count
    CHECK (students_count >= 0);

-- student
ALTER TABLE student DROP CONSTRAINT IF EXISTS chk_student_email;
ALTER TABLE student ADD CONSTRAINT chk_student_email
    CHECK (email LIKE '%_@_%._%');

ALTER TABLE student DROP CONSTRAINT IF EXISTS chk_student_birth_date;
ALTER TABLE student ADD CONSTRAINT chk_student_birth_date
    CHECK (birth_date < CURRENT_DATE);

-- teacher
ALTER TABLE teacher DROP CONSTRAINT IF EXISTS chk_teacher_email;
ALTER TABLE teacher ADD CONSTRAINT chk_teacher_email
    CHECK (email LIKE '%_@_%._%');

COMMIT;




-- кожен запит має видати помилку |

-- місткість аудиторії менша за 0
-- INSERT INTO classroom (building, room_number, capacity) VALUES ('Головний', '999', -10);

-- кредити = 0
-- INSERT INTO subject (name, credits, total_hours) VALUES ('Тестовий предмет', 0, 30);

-- неправильний email
-- INSERT INTO student (first_name, last_name, email) VALUES ('Тест', 'Тест', 'bez_sobaky');
