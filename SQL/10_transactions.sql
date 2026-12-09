-- Заповнення БД з використанням транзакцій

-- УСПІШНА транзакція 1: нова кафедра, аудиторія, предмет і викладач
BEGIN;

INSERT INTO department (name)
VALUES ('Кафедра обчислювальної математики');

INSERT INTO classroom (building, room_number, capacity)
VALUES ('Головний', '216', 40);

INSERT INTO subject (name, credits, total_hours)
VALUES ('Хмарні обчислення', 4, 120);

INSERT INTO teacher (department_id, first_name, last_name, email, position, phone)
VALUES ((SELECT department_id FROM department WHERE name = 'Кафедра обчислювальної математики'),
        'Андрій', 'Коваленко', 'kovalenko@lnu.edu.ua', 'викладач', '+380671112233');

COMMIT;

-- перевірка
SELECT t.last_name, t.first_name, d.name
FROM teacher t
JOIN department d ON d.department_id = t.department_id
WHERE t.last_name = 'Коваленко';



ROLLBACK;


-- УСПІШНА транзакція 2: нова група і два студенти в ній
BEGIN;

INSERT INTO student_group (group_name, course_number, students_count)
VALUES ('ПМО-24', 2, 0);

INSERT INTO student (first_name, last_name, email, birth_date, group_id)
VALUES ('Олег', 'Савчук', 'savchuk@lnu.edu.ua', '2006-05-12',
        (SELECT group_id FROM student_group WHERE group_name = 'ПМО-24'));

INSERT INTO student (first_name, last_name, email, birth_date, group_id)
VALUES ('Ірина', 'Мороз', 'moroz@lnu.edu.ua', '2006-09-03',
        (SELECT group_id FROM student_group WHERE group_name = 'ПМО-24'));

COMMIT;

-- перевірка: тригер сам порахував студентів (має бути 2)
SELECT group_name, students_count FROM student_group WHERE group_name = 'ПМО-24';


-- УСПІШНА транзакція 3: пара для нової групи (lesson + lesson_group)
BEGIN;

INSERT INTO lesson (subject_id, teacher_id, classroom_id, weekday, lesson_number, lesson_type, week_type)
VALUES ((SELECT subject_id FROM subject WHERE name = 'Хмарні обчислення'),
        (SELECT teacher_id FROM teacher WHERE email = 'kovalenko@lnu.edu.ua'),
        (SELECT classroom_id FROM classroom WHERE building = 'Головний' AND room_number = '216'),
        2, 3, 'практика', 'both');

INSERT INTO lesson_group (lesson_id, group_id)
VALUES ((SELECT lesson_id FROM lesson
         WHERE teacher_id = (SELECT teacher_id FROM teacher WHERE email = 'kovalenko@lnu.edu.ua')
           AND weekday = 2 AND lesson_number = 3 AND week_type = 'both'),
        (SELECT group_id FROM student_group WHERE group_name = 'ПМО-24'));

COMMIT;

-- перевірка: нова пара в розкладі
SELECT group_name, day_name, lesson_number, subject, teacher, classroom
FROM v_schedule
WHERE group_name = 'ПМО-24';


-- НЕУСПІШНА 1: дубль аудиторії (UNIQUE)
-- перша аудиторія додається, друга - помилка, тому скасовуються обидві
BEGIN;
INSERT INTO classroom (building, room_number, capacity) VALUES ('Головний', '300', 30);
INSERT INTO classroom (building, room_number, capacity) VALUES ('Головний', '300', 50);
ROLLBACK;

SELECT * FROM classroom WHERE room_number = '300';   -- порожньо


-- НЕУСПІШНА 2: неправильний email (CHECK)
BEGIN;
INSERT INTO subject (name, credits, total_hours) VALUES ('Тестовий предмет', 3, 90);
INSERT INTO student (first_name, last_name, email) VALUES ('Іван', 'Тестовий', 'bez_sobaky');
ROLLBACK;

SELECT * FROM subject WHERE name = 'Тестовий предмет';   -- порожньо


-- НЕУСПІШНА 3: студент у неіснуючій групі (FOREIGN KEY)
BEGIN;
INSERT INTO student (first_name, last_name, email, group_id)
VALUES ('Петро', 'Тестовий', 'petro@lnu.edu.ua', 999999);
ROLLBACK;

SELECT * FROM student WHERE last_name = 'Тестовий';   -- порожньо