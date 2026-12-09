-- 1. Таблиці
SELECT table_name FROM information_schema.tables
WHERE table_schema = 'public' AND table_type = 'BASE TABLE';

-- 2. Обмеження
SELECT conname, contype FROM pg_constraint WHERE connamespace = 'public'::regnamespace;

-- 3. Ключі з 1000
SELECT MIN(student_id), MAX(student_id) FROM student;

-- 4. JOIN і групування  - скрипт

-- 5. Індекси
SELECT indexname FROM pg_indexes WHERE tablename = 'student';

-- 6. Представлення
SELECT * FROM v_schedule;

-- 7. Функція
SELECT weekday_name(3);

-- 8. Тригери
SELECT DISTINCT trigger_name FROM information_schema.triggers;

-- 9, 11, 12  програма

-- 10. Транзакції - скрипт

-- 13. Міграції
SELECT * FROM "__EFMigrationsHistory";