-- Додаємо lesson_id у представлення v_schedule,
-- щоб програма могла редагувати й видаляти пари.
-- Новий стовпець додається в кінець, старі стовпці не змінюються.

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

-- перевірка
SELECT lesson_id, group_name, day_name, lesson_number, subject
FROM v_schedule
ORDER BY lesson_id;
