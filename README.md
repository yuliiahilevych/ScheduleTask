# Schedule
 
A university database project: a **PostgreSQL** database for the "Class Schedule" subject area and a **C# (WPF)** desktop application that works with it.
 
## Contents
 
- `SQL/` — SQL scripts for the database (tables, constraints, queries, indexes, views, functions, triggers, transactions);
- `Schedule_db/` — data access library: models, `DbContext` (Entity Framework Core), repositories, migrations;
- `ScheduleWPF/` — WPF application with tabs for viewing and editing data;
- `ScheduleConsole/` — console project used to run migration commands.
 
## Technologies
 
- PostgreSQL 18, pgAdmin
- C#, .NET 10, WPF
- Npgsql (raw SQL queries) and Entity Framework Core (ORM)
 
## Database structure
 
Eight tables:
 
| Table | Purpose |
|---|---|
| `department` | departments |
| `teacher` | teachers |
| `subject` | subjects |
| `classroom` | classrooms |
| `student_group` | student groups |
| `student` | students |
| `lesson` | scheduled lessons |
| `lesson_group` | link between lessons and groups (many-to-many) |
 
The database also contains:
 
- the view `v_schedule` (a ready-made schedule with group, subject, teacher and classroom names);
- the functions `weekday_name` and `count_group_students`;
- the procedure `add_lesson`;
- the triggers `trg_student_count` (keeps the number of students in a group up to date) and `trg_lower_email` (converts emails to lowercase);
- indexes on the `student` table (by last name and by group).
 
## SQL scripts
 
`create_schema.sql` creates the empty database structure (see "How to run"). The numbered scripts `01`–`12` demonstrate the queries and objects of the project (they were written for a database that already has data):
 
| File | Content |
|---|---|
| `create_schema.sql` | creates the whole database structure from scratch: tables, constraints, identity starting from 1000, indexes, functions, procedure, triggers, views (run first; no data) |
| `01_tables_and_relations.sql` | queries that show the tables and relationships |
| `02_constraints.sql` | constraints (PRIMARY KEY, FOREIGN KEY, UNIQUE, CHECK, NOT NULL) |
| `03_identity_start.sql` | auto-increment identifiers starting from 1000 |
| `04_join_subquery_group.sql` | JOINs, subqueries, grouping |
| `05_indexes_explain.sql` | indexes and query analysis with EXPLAIN |
| `06_views.sql` | views |
| `07_functions_procedures.sql` | functions and a procedure |
| `08_triggers.sql` | triggers |
| `09_search_pagination.sql` | search, filtering, pagination |
| `10_transactions.sql` | transactions (successful ones and ones with rollback) |
| `11_migrations.sql` | viewing the results of migrations |
| `12_view_lesson_id.sql` | updates `v_schedule` (adds `lesson_id` so lessons can be edited) |
 
## Application
 
The WPF application has seven tabs: Groups, Students, Teachers, Departments, Subjects, Classrooms, Schedule.
 
For each table it provides:
 
- adding, editing and deleting records;
- search and filtering;
- paged viewing (pagination);
- database error handling (duplicates, broken references, invalid values) with clear messages.
 
Both approaches to database access are used:
 
- **ORM (Entity Framework Core):** teachers, departments, classrooms, reading the schedule;
- **Raw SQL (Npgsql):** groups, students, subjects, adding, editing and deleting lessons (deletion runs inside a transaction).
 
## Migrations
 
Entity Framework Core migrations are in `Schedule_db/Migrations`:
 
- `Baseline` — the initial state of the database;
- `AddSubjectDescription` — adds the `description` column to the `subject` table.
 
Run the commands from the solution folder:
 
```
dotnet ef migrations add MigrationName --project Schedule_db --startup-project ScheduleConsole
dotnet ef database update --project Schedule_db --startup-project ScheduleConsole
```
 
## How to run
 
1. Create an empty database. In pgAdmin: right-click **Databases → Create → Database...**, enter `Schedule` as the name and click **Save**. (Or run `CREATE DATABASE "Schedule";` in a Query Tool connected to the `postgres` database.)
2. Create the structure. Select the new `Schedule` database, open **Tools → Query Tool**, click **Open File** and choose `SQL/create_schema.sql`, then run the whole script (**F5**, with nothing selected). It creates all tables, constraints, indexes, functions, the procedure, triggers and views. The database is empty after this step. The `description` column of `subject` is not part of this script: it is added by the `AddSubjectDescription` migration in step 5.
3. Open `Schedule_db.slnx` in Visual Studio.
4. In `Schedule_db/ConnectDb.cs`, set your own connection parameters (host, port, database name, user and password). In this repository the password is replaced with `PASSWORD`.
5. Apply the migrations from the solution folder (this also adds the `description` column to `subject`):
   `dotnet ef database update --project Schedule_db --startup-project ScheduleConsole`
6. Add some data through the application (the `ScheduleWPF` project) or with your own `INSERT` statements.
7. Run the `ScheduleWPF` project. Scripts `01`–`12` can be run after the database has some data.
 
