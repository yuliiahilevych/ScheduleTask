--  таблиці
SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public';

--  fk
SELECT conrelid::regclass AS table_name, conname, pg_get_constraintdef(oid)
FROM pg_constraint
WHERE contype = 'f';
