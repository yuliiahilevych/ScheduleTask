--  міграцій

-- 1. Які міграції вже застосовані до бази
SELECT * FROM "__EFMigrationsHistory";

-- 2. Чи з'явився стовпець description у таблиці subject
SELECT column_name, data_type
FROM information_schema.columns
WHERE table_name = 'subject';

-- 3. Дані в таблиці
SELECT subject_id, name, description FROM subject;