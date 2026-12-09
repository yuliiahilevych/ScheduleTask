-- Тригери

-- список тригерів
SELECT trigger_name, event_manipulation, event_object_table, action_timing
FROM information_schema.triggers
WHERE trigger_schema = 'public';

-- 1. тригер: автоматично оновлює students_count у групі
CREATE OR REPLACE FUNCTION update_students_count()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
BEGIN
    IF TG_OP IN ('INSERT', 'UPDATE') THEN
        UPDATE student_group
        SET students_count = count_group_students(NEW.group_id)
        WHERE group_id = NEW.group_id;
    END IF;

    IF TG_OP IN ('UPDATE', 'DELETE') THEN
        UPDATE student_group
        SET students_count = count_group_students(OLD.group_id)
        WHERE group_id = OLD.group_id;
    END IF;

    RETURN NULL;
END;
$$;

CREATE OR REPLACE TRIGGER trg_student_count
AFTER INSERT OR UPDATE OR DELETE ON student
FOR EACH ROW
EXECUTE FUNCTION update_students_count();

-- 2. тригер: email студента завжди малими літерами
CREATE OR REPLACE FUNCTION lower_student_email()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
BEGIN
    NEW.email := LOWER(NEW.email);
    RETURN NEW;
END;
$$;

CREATE OR REPLACE TRIGGER trg_lower_email
BEFORE INSERT OR UPDATE ON student
FOR EACH ROW
EXECUTE FUNCTION lower_student_email();

-- один раз вирівнюємо students_count для наявних даних
UPDATE student_group SET students_count = count_group_students(group_id);

-- перевірка тригера 1
SELECT group_id, group_name, students_count FROM student_group;
INSERT INTO student (first_name, last_name, email, group_id)
VALUES ('Тарас', 'Бондар', 'Bondar@LNU.edu.ua', 1001);
SELECT group_id, group_name, students_count FROM student_group WHERE group_id = 1001;

-- перевірка тригера 2: email записався малими літерами
SELECT first_name, last_name, email FROM student WHERE last_name = 'Бондар';

DELETE FROM student WHERE email = 'bondar@lnu.edu.ua';

