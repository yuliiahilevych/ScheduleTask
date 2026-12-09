-- 1. INNER JOIN: повний розклад
SELECT l.weekday, l.lesson_number, s.name AS subject,
       t.last_name AS teacher, c.building, c.room_number, l.lesson_type
FROM lesson l
JOIN subject s ON s.subject_id = l.subject_id
JOIN teacher t ON t.teacher_id = l.teacher_id
JOIN classroom c ON c.classroom_id = l.classroom_id
ORDER BY l.weekday, l.lesson_number;

-- 2. JOIN через проміжну таблицю: які групи на якій парі
SELECT g.group_name, l.weekday, l.lesson_number, s.name AS subject
FROM lesson_group lg
JOIN student_group g ON g.group_id = lg.group_id
JOIN lesson l ON l.lesson_id = lg.lesson_id
JOIN subject s ON s.subject_id = l.subject_id
ORDER BY g.group_name, l.weekday, l.lesson_number;

-- 3. LEFT JOIN + GROUP BY: кількість студентів у кожній групі (і в порожніх теж)
SELECT g.group_name, COUNT(st.student_id) AS students
FROM student_group g
LEFT JOIN student st ON st.group_id = g.group_id
GROUP BY g.group_name
ORDER BY students DESC;

-- 4. GROUP BY + HAVING: викладачі, які мають більше однієї пари
SELECT t.last_name, t.first_name, COUNT(*) AS lessons
FROM teacher t
JOIN lesson l ON l.teacher_id = t.teacher_id
GROUP BY t.teacher_id, t.last_name, t.first_name
HAVING COUNT(*) > 1
ORDER BY lessons DESC;

-- 5. Вкладений запит: аудиторії, більші за середню
SELECT building, room_number, capacity
FROM classroom
WHERE capacity > (SELECT AVG(capacity) FROM classroom);

-- 6. Вкладений запит з NOT IN: викладачі без жодної пари
SELECT last_name, first_name
FROM teacher
WHERE teacher_id NOT IN (SELECT teacher_id FROM lesson);
