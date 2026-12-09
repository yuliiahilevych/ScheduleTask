--  Функції та процедури

-- використання
SELECT group_name, students_count, count_group_students(group_id) AS real_count
FROM student_group;

CALL add_lesson(1001, 1001, 1001, 6, 1, 'лекція', 'both', 1001);

SELECT group_name, day_name, lesson_number, subject, teacher
FROM v_schedule
WHERE weekday = 6;


-- 1. функція: номер дня -> назва дня
CREATE OR REPLACE FUNCTION weekday_name(day_number INTEGER)
RETURNS TEXT
LANGUAGE sql
AS $$
    SELECT CASE day_number
        WHEN 1 THEN 'Понеділок'
        WHEN 2 THEN 'Вівторок'
        WHEN 3 THEN 'Середа'
        WHEN 4 THEN 'Четвер'
        WHEN 5 THEN 'П''ятниця'
        ELSE 'Субота'
    END;
$$;

-- 2. функція: кількість студентів у групі
CREATE OR REPLACE FUNCTION count_group_students(p_group_id INTEGER)
RETURNS BIGINT
LANGUAGE sql
AS $$
    SELECT COUNT(*) FROM student WHERE group_id = p_group_id;
$$;

-- 3. процедура: додати пару для групи (lesson + lesson_group)
CREATE OR REPLACE PROCEDURE add_lesson(p_subject_id INTEGER, p_teacher_id INTEGER, p_classroom_id INTEGER,
                                       p_weekday INTEGER, p_lesson_number INTEGER,
                                       p_lesson_type VARCHAR, p_week_type VARCHAR, p_group_id INTEGER)
LANGUAGE plpgsql
AS $$
DECLARE
    new_lesson_id INTEGER;
BEGIN
    INSERT INTO lesson (subject_id, teacher_id, classroom_id, weekday, lesson_number, lesson_type, week_type)
    VALUES (p_subject_id, p_teacher_id, p_classroom_id, p_weekday, p_lesson_number, p_lesson_type, p_week_type)
    RETURNING lesson_id INTO new_lesson_id;

    INSERT INTO lesson_group (lesson_id, group_id)
    VALUES (new_lesson_id, p_group_id);
END;
$$;

-- функція у представленні
CREATE OR REPLACE VIEW v_schedule AS
SELECT g.group_name, l.weekday, l.lesson_number, s.name AS subject,
       t.last_name || ' ' || t.first_name AS teacher,
       c.building || ', ауд. ' || c.room_number AS classroom,
       l.lesson_type, l.week_type,
       weekday_name(l.weekday) AS day_name,
       l.lesson_id
FROM lesson l
JOIN lesson_group lg ON lg.lesson_id = l.lesson_id
JOIN student_group g ON g.group_id = lg.group_id
JOIN subject s ON s.subject_id = l.subject_id
JOIN teacher t ON t.teacher_id = l.teacher_id
JOIN classroom c ON c.classroom_id = l.classroom_id;



