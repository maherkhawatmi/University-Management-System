# University Management System

A Windows desktop application for maintaining student records, course catalogs and semester-based enrollments. This is a redesigned portfolio edition of Maher Khawatmi's May 2025 Course Registration System, assisted by AI during the redesign. The original project used C#, Windows Forms and SQLite; this edition replaces its forms and data-access implementation while retaining those technologies and the academic domain.

## Features

- Dashboard: student, course and enrollment totals and ten recent registrations.
- Student management: create, search, update and delete student records.
- Course catalog: create, search, update and delete courses with unique codes.
- Enrollment management: choose an existing student and course, assign a semester, optionally record a grade from 0 to 100, and edit or delete individual enrollments.
- Local administrator setup on first launch; salted PBKDF2-SHA256 password hashes (600,000 iterations) and sign-out. No default password.
- Parameterized SQL, foreign keys, unique enrollment constraints, validation and deletion confirmations.

## Technology stack

C# · .NET 8 · Windows Forms · SQLite (System.Data.SQLite 1.0.119) · Visual Studio · GitHub Actions

## Run on Windows

1. Install Visual Studio 2022 with the **.NET desktop development** workload and .NET 8 SDK (or a compatible newer Visual Studio).
2. Extract the downloaded archive to a normal folder. Open `CourseRegistrationSystem.sln`.
3. Restore NuGet packages if prompted; press F5 to build and launch.
4. Create a local administrator with a username of at least three characters and a unique password of at least twelve characters. Do not use a real university password.
5. Add students and courses in their respective tabs, then select both in Registrations to enroll a student.

The new database is created in `%LOCALAPPDATA%/UniversityManagementPortfolio/university.db`. It is separate from the old application database; no old records are migrated or included. The database persists between sessions. This is a local single-administrator prototype, not a multi-user university service; the login does not encrypt the database or prevent direct file access by the Windows user. It does not implement password recovery, user roles, audit trails or network access. Use fictional records when demonstrating it publicly.

## Database design

```mermaid
erDiagram
    Students ||--o{ Registrations : has
    Courses ||--o{ Registrations : includes
    Students {
        INTEGER StudentID PK
        TEXT Name
        INTEGER Age
        TEXT Department
    }
    Courses {
        INTEGER CourseID PK
        TEXT Title
        TEXT Code UK
        INTEGER Credits
    }
    Registrations {
        INTEGER RegistrationID PK
        INTEGER StudentID FK
        INTEGER CourseID FK
        INTEGER Grade
        TEXT Semester
        TEXT RegistrationDate
    }
    Users {
        INTEGER Id PK
        TEXT Username UK
        TEXT Salt
        TEXT PasswordHash
    }
```

`schema.sql` is embedded in the executable and initializes the same schema on first run. Deleting a student or course with active enrollments is blocked until those enrollments are removed.

## Verification

Run `python tests/test_schema.py` to execute six SQLite schema tests using only in-memory fictional data. These passed during preparation. The redesigned edition was launched on Windows in Visual Studio by the project author on December 17, 2026. The screenshots below document five students, five courses and six enrollments using fictional data. The author also reported successful search, student updates, invalid-age rejection, duplicate-enrollment rejection and persistence after restarting. A Windows GitHub Actions workflow is included to build the solution and run the schema tests on future pushes; its result has not yet been verified.

### Manual smoke test checklist

- Create a local admin, sign out and sign back in; verify an incorrect password is rejected.
- Add a fictional student (Demo Student, 22, Computer Engineering) and course (Database Systems, CENG301, 3 credits).
- Enroll the student in the course for `2026 Fall` with a grade of 85. Check the dashboard and search results.
- Update the grade, try a duplicate enrollment, and verify the duplicate is rejected.
- Close and reopen the application to check persistence. Delete the enrollment, then delete the student and course.

## Screenshots

All records shown are fictional demonstration data.

### Academic dashboard

![Dashboard](screenshots/dashboard.png)

### Student management

![Students](screenshots/students.png)

### Course catalog

![Courses](screenshots/courses.png)

### Course enrollment

![Enrollments](screenshots/registrations.png)

### Known UI limitation

At the tested window size, dashboard counter labels are partially clipped and some grid columns truncate longer values. The totals and records were still correct. The tested application source is unchanged in this package.

## Repository layout

```text
CourseRegistrationSystem.sln
CourseRegistrationSystem/
  Program.cs
  Database.cs
  Theme.cs
  LoginForm.cs
  MainForm.cs
  CourseRegistrationSystem.csproj
schema.sql
tests/test_schema.py
screenshots/
.github/workflows/build.yml
```

## Author

Maher Khawatmi — Computer Engineering Student. Portfolio redesign assisted by ChatGPT.
