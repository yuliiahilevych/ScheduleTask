-- VIEW

-- список представлень
SELECT table_name FROM information_schema.views WHERE table_schema = 'public';


-- 1. розклад груп
CREATE OR REPLACE VIEW v_schedule AS
SELECT g.group_name, l.weekday, l.lesson_number, s.name AS subject,
       t.last_name || ' ' || t.first_name AS teacher,
       c.building || ', ауд. ' || c.room_number AS classroom,
       l.lesson_type, l.week_type
FROM lesson l
JOIN lesson_group lg ON lg.lesson_id = l.lesson_id
JOIN student_group g ON g.group_id = lg.group_id
JOIN subject s ON s.subject_id = l.subject_id
JOIN teacher t ON t.teacher_id = l.teacher_id
JOIN classroom c ON c.classroom_id = l.classroom_id;

-- 2. навантаження викладачів
CREATE OR REPLACE VIEW v_teacher_load AS
SELECT t.teacher_id, t.last_name || ' ' || t.first_name AS teacher,
       d.name AS department, COUNT(l.lesson_id) AS lessons_count
FROM teacher t
LEFT JOIN department d ON d.department_id = t.department_id
LEFT JOIN lesson l ON l.teacher_id = t.teacher_id
GROUP BY t.teacher_id, t.last_name, t.first_name, d.name;


-- використання
SELECT * FROM v_schedule ORDER BY group_name, weekday, lesson_number;

SELECT * FROM v_schedule WHERE weekday = 1 ORDER BY lesson_number;

SELECT * FROM v_teacher_load ORDER BY lessons_count DESC;


