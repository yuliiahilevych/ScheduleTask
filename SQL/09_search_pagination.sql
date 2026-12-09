-- Пошук, фільтрація, пагінація (ці запити виконує програма)

-- пошук за прізвищем: всі, чиє прізвище починається на 'Бон'
SELECT student_id, last_name, first_name FROM student
WHERE last_name ILIKE 'Бон' || '%';

-- фільтр за групою
SELECT student_id, last_name, first_name FROM student
WHERE group_id = 1001;

-- пагінація: сторінка 2, по 5 записів
SELECT student_id, last_name, first_name FROM student
ORDER BY last_name, first_name
LIMIT 5 OFFSET 5;

-- скільки всього записів (щоб порахувати кількість сторінок)
SELECT COUNT(*) FROM student;
