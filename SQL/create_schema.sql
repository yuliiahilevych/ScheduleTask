SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SET check_function_bodies = false;

CREATE PROCEDURE public.add_lesson(IN p_subject_id integer, IN p_teacher_id integer, IN p_classroom_id integer, IN p_weekday integer, IN p_lesson_number integer, IN p_lesson_type character varying, IN p_week_type character varying, IN p_group_id integer)
    LANGUAGE plpgsql
    AS $$
DECLARE
    new_lesson_id INTEGER;
BEGIN
    INSERT INTO lesson (subject_id, teacher_id, classroom_id, weekday, lesson_number, lesson_type, week_type)
    VALUES (p_subject_id, p_teacher_id, p_classroom_id, p_weekday, p_lesson_number, p_lesson_type, p_week_type)
    RETURNING lesson_id INTO new_lesson_id;

    INSERT INTO lesson_group (lesson_id, group_id)
    VALUES (new_lesson_id, p_group_id);
END;
$$;

CREATE FUNCTION public.count_group_students(p_group_id integer) RETURNS bigint
    LANGUAGE sql
    AS $$
    SELECT COUNT(*) FROM student WHERE group_id = p_group_id;
$$;

CREATE FUNCTION public.lower_student_email() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
    NEW.email := LOWER(NEW.email);
    RETURN NEW;
END;
$$;

CREATE FUNCTION public.update_students_count() RETURNS trigger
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

CREATE FUNCTION public.weekday_name(day_number integer) RETURNS text
    LANGUAGE sql
    AS $$
    SELECT CASE day_number
        WHEN 1 THEN 'Понеділок'
        WHEN 2 THEN 'Вівторок'
        WHEN 3 THEN 'Середа'
        WHEN 4 THEN 'Четвер'
        WHEN 5 THEN 'П''ятниця'
        ELSE 'Субота'
    END;
$$;

CREATE TABLE public.classroom (
    classroom_id integer NOT NULL,
    building character varying(20) NOT NULL,
    room_number character varying(10) NOT NULL,
    capacity smallint NOT NULL,
    CONSTRAINT chk_classroom_capacity CHECK ((capacity > 0))
);

ALTER TABLE public.classroom ALTER COLUMN classroom_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.classroom_classroom_id_seq
    START WITH 1000
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);

CREATE TABLE public.department (
    department_id integer NOT NULL,
    name character varying(100) NOT NULL,
    head_teacher_id integer
);

ALTER TABLE public.department ALTER COLUMN department_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.department_department_id_seq
    START WITH 1000
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);

CREATE TABLE public.lesson (
    lesson_id integer NOT NULL,
    subject_id integer NOT NULL,
    teacher_id integer NOT NULL,
    classroom_id integer NOT NULL,
    weekday smallint NOT NULL,
    lesson_number smallint NOT NULL,
    lesson_type character varying(20) NOT NULL,
    week_type character varying(10) DEFAULT 'both'::character varying NOT NULL,
    CONSTRAINT chk_lesson_number CHECK (((lesson_number >= 1) AND (lesson_number <= 8))),
    CONSTRAINT chk_lesson_type CHECK (((lesson_type)::text = ANY ((ARRAY['лекція'::character varying, 'практика'::character varying, 'лабораторна'::character varying])::text[]))),
    CONSTRAINT chk_lesson_week_type CHECK (((week_type)::text = ANY ((ARRAY['both'::character varying, 'odd'::character varying, 'even'::character varying])::text[]))),
    CONSTRAINT chk_lesson_weekday CHECK (((weekday >= 1) AND (weekday <= 6)))
);

CREATE TABLE public.lesson_group (
    lesson_id integer NOT NULL,
    group_id integer NOT NULL
);

ALTER TABLE public.lesson ALTER COLUMN lesson_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.lesson_lesson_id_seq
    START WITH 1000
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);

CREATE TABLE public.student (
    student_id integer NOT NULL,
    group_id integer NOT NULL,
    first_name character varying(50) NOT NULL,
    last_name character varying(50) NOT NULL,
    email character varying(100),
    birth_date date,
    CONSTRAINT chk_student_birth_date CHECK ((birth_date < CURRENT_DATE)),
    CONSTRAINT chk_student_email CHECK (((email)::text ~~ '%_@_%._%'::text))
);

CREATE TABLE public.student_group (
    group_id integer NOT NULL,
    group_name character varying(20) NOT NULL,
    course_number smallint,
    students_count smallint DEFAULT 0,
    CONSTRAINT chk_group_course CHECK (((course_number >= 1) AND (course_number <= 6))),
    CONSTRAINT chk_group_students_count CHECK ((students_count >= 0))
);

ALTER TABLE public.student_group ALTER COLUMN group_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.student_group_group_id_seq
    START WITH 1000
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);

ALTER TABLE public.student ALTER COLUMN student_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.student_student_id_seq
    START WITH 1000
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);

CREATE TABLE public.subject (
    subject_id integer NOT NULL,
    name character varying(100) NOT NULL,
    credits smallint,
    total_hours smallint,
    CONSTRAINT chk_subject_credits CHECK (((credits > 0) AND (total_hours > 0)))
);

ALTER TABLE public.subject ALTER COLUMN subject_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.subject_subject_id_seq
    START WITH 1000
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);

CREATE TABLE public.teacher (
    teacher_id integer NOT NULL,
    department_id integer NOT NULL,
    first_name character varying(50) NOT NULL,
    last_name character varying(50) NOT NULL,
    email character varying(100),
    "position" character varying(50),
    phone character varying(20),
    CONSTRAINT chk_teacher_email CHECK (((email)::text ~~ '%_@_%._%'::text)),
    CONSTRAINT chk_teacher_position CHECK ((("position")::text = ANY ((ARRAY['асистент'::character varying, 'викладач'::character varying, 'старший викладач'::character varying, 'доцент'::character varying, 'професор'::character varying])::text[])))
);

ALTER TABLE public.teacher ALTER COLUMN teacher_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.teacher_teacher_id_seq
    START WITH 1000
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);

CREATE VIEW public.v_schedule AS
 SELECT g.group_name,
    l.weekday,
    l.lesson_number,
    s.name AS subject,
    (((t.last_name)::text || ' '::text) || (t.first_name)::text) AS teacher,
    (((c.building)::text || ', ауд. '::text) || (c.room_number)::text) AS classroom,
    l.lesson_type,
    l.week_type,
    public.weekday_name((l.weekday)::integer) AS day_name,
    l.lesson_id
   FROM (((((public.lesson l
     JOIN public.lesson_group lg ON ((lg.lesson_id = l.lesson_id)))
     JOIN public.student_group g ON ((g.group_id = lg.group_id)))
     JOIN public.subject s ON ((s.subject_id = l.subject_id)))
     JOIN public.teacher t ON ((t.teacher_id = l.teacher_id)))
     JOIN public.classroom c ON ((c.classroom_id = l.classroom_id)));

CREATE VIEW public.v_teacher_load AS
 SELECT t.teacher_id,
    (((t.last_name)::text || ' '::text) || (t.first_name)::text) AS teacher,
    d.name AS department,
    count(l.lesson_id) AS lessons_count
   FROM ((public.teacher t
     LEFT JOIN public.department d ON ((d.department_id = t.department_id)))
     LEFT JOIN public.lesson l ON ((l.teacher_id = t.teacher_id)))
  GROUP BY t.teacher_id, t.last_name, t.first_name, d.name;

ALTER TABLE ONLY public.classroom
    ADD CONSTRAINT pk_classroom PRIMARY KEY (classroom_id);

ALTER TABLE ONLY public.department
    ADD CONSTRAINT pk_department PRIMARY KEY (department_id);

ALTER TABLE ONLY public.lesson
    ADD CONSTRAINT pk_lesson PRIMARY KEY (lesson_id);

ALTER TABLE ONLY public.lesson_group
    ADD CONSTRAINT pk_lesson_group PRIMARY KEY (lesson_id, group_id);

ALTER TABLE ONLY public.student
    ADD CONSTRAINT pk_student PRIMARY KEY (student_id);

ALTER TABLE ONLY public.student_group
    ADD CONSTRAINT pk_student_group PRIMARY KEY (group_id);

ALTER TABLE ONLY public.subject
    ADD CONSTRAINT pk_subject PRIMARY KEY (subject_id);

ALTER TABLE ONLY public.teacher
    ADD CONSTRAINT pk_teacher PRIMARY KEY (teacher_id);

ALTER TABLE ONLY public.classroom
    ADD CONSTRAINT uq_classroom_room UNIQUE (building, room_number);

ALTER TABLE ONLY public.department
    ADD CONSTRAINT uq_department_head UNIQUE (head_teacher_id);

ALTER TABLE ONLY public.department
    ADD CONSTRAINT uq_department_name UNIQUE (name);

ALTER TABLE ONLY public.student_group
    ADD CONSTRAINT uq_group_name UNIQUE (group_name);

ALTER TABLE ONLY public.lesson
    ADD CONSTRAINT uq_lesson_classroom_slot UNIQUE (classroom_id, weekday, lesson_number, week_type);

ALTER TABLE ONLY public.lesson
    ADD CONSTRAINT uq_lesson_teacher_slot UNIQUE (teacher_id, weekday, lesson_number, week_type);

ALTER TABLE ONLY public.student
    ADD CONSTRAINT uq_student_email UNIQUE (email);

ALTER TABLE ONLY public.subject
    ADD CONSTRAINT uq_subject_name UNIQUE (name);

ALTER TABLE ONLY public.teacher
    ADD CONSTRAINT uq_teacher_email UNIQUE (email);

CREATE INDEX idx_student_group ON public.student USING btree (group_id);

CREATE INDEX idx_student_last_name ON public.student USING btree (last_name);

CREATE TRIGGER trg_lower_email BEFORE INSERT OR UPDATE ON public.student FOR EACH ROW EXECUTE FUNCTION public.lower_student_email();

CREATE TRIGGER trg_student_count AFTER INSERT OR DELETE OR UPDATE ON public.student FOR EACH ROW EXECUTE FUNCTION public.update_students_count();

ALTER TABLE ONLY public.department
    ADD CONSTRAINT fk_department_head FOREIGN KEY (head_teacher_id) REFERENCES public.teacher(teacher_id) ON DELETE SET NULL;

ALTER TABLE ONLY public.lesson
    ADD CONSTRAINT fk_lesson_classroom FOREIGN KEY (classroom_id) REFERENCES public.classroom(classroom_id);

ALTER TABLE ONLY public.lesson_group
    ADD CONSTRAINT fk_lesson_group_group FOREIGN KEY (group_id) REFERENCES public.student_group(group_id) ON DELETE CASCADE;

ALTER TABLE ONLY public.lesson_group
    ADD CONSTRAINT fk_lesson_group_lesson FOREIGN KEY (lesson_id) REFERENCES public.lesson(lesson_id) ON DELETE CASCADE;

ALTER TABLE ONLY public.lesson
    ADD CONSTRAINT fk_lesson_subject FOREIGN KEY (subject_id) REFERENCES public.subject(subject_id);

ALTER TABLE ONLY public.lesson
    ADD CONSTRAINT fk_lesson_teacher FOREIGN KEY (teacher_id) REFERENCES public.teacher(teacher_id);

ALTER TABLE ONLY public.student
    ADD CONSTRAINT fk_student_group FOREIGN KEY (group_id) REFERENCES public.student_group(group_id);

ALTER TABLE ONLY public.teacher
    ADD CONSTRAINT fk_teacher_department FOREIGN KEY (department_id) REFERENCES public.department(department_id);
