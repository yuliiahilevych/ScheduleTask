-- Перевірка кількості записів у таблицях

SELECT 'department' AS table_name, COUNT(*) FROM department
UNION ALL
SELECT 'teacher', COUNT(*) FROM teacher
UNION ALL
SELECT 'subject', COUNT(*) FROM subject
UNION ALL
SELECT 'classroom', COUNT(*) FROM classroom
UNION ALL
SELECT 'student_group', COUNT(*) FROM student_group
UNION ALL
SELECT 'student', COUNT(*) FROM student
UNION ALL
SELECT 'lesson', COUNT(*) FROM lesson
UNION ALL
SELECT 'lesson_group', COUNT(*) FROM lesson_group;
