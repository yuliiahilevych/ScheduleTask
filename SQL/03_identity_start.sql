--  з якого числа починається кожен ключ
SELECT table_name, column_name, identity_generation, identity_start
FROM information_schema.columns
WHERE table_schema = 'public'
  AND is_identity = 'YES';

SELECT MIN(student_id), MAX(student_id) FROM student;
