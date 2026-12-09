--Індекси та EXPLAIN

-- список усіх індексів
SELECT tablename, indexname, indexdef
FROM pg_indexes
WHERE schemaname = 'public'
ORDER BY tablename;


--  план запиту ДО створення індексу
EXPLAIN ANALYZE
SELECT * FROM student WHERE last_name = 'Мельник';

-- створення індексів
CREATE INDEX IF NOT EXISTS idx_student_last_name ON student(last_name);
CREATE INDEX IF NOT EXISTS idx_student_group ON student(group_id);

-- план запиту ПІСЛЯ створення індексу
SET enable_seqscan = off;

EXPLAIN ANALYZE
SELECT * FROM student WHERE last_name = 'Мельник';

EXPLAIN ANALYZE
SELECT g.group_name, COUNT(st.student_id)
FROM student_group g
LEFT JOIN student st ON st.group_id = g.group_id
GROUP BY g.group_name;

SET enable_seqscan = on;


