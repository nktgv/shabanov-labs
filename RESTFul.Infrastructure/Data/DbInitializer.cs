using RESTFul.Domain.Entities;
using RESTFul.Domain.Enums;

namespace RESTFul.Infrastructure.Data;

public static class DbInitializer
{
    public static void Initialize(Context context)
    {
        if (context.Users.Any())
        {
            return; // database already seeded
        }

        // Create users
        var dean = new User
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            UserName = "ivanov_dean",
            Email = "ivanov@university.edu",
            FirstName = "Ivan",
            LastName = "Ivanov",
            MiddleName = "Petrovich",
            Role = UserRole.Dean
        };

        var curator1 = new User
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            UserName = "petrova_curator",
            Email = "petrova@university.edu",
            FirstName = "Anna",
            LastName = "Petrova",
            MiddleName = "Sergeevna",
            Role = UserRole.Curator
        };

        var curator2 = new User
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            UserName = "sidorov_curator",
            Email = "sidorov@university.edu",
            FirstName = "Sergey",
            LastName = "Sidorov",
            MiddleName = "Ivanovich",
            Role = UserRole.Curator
        };

        var teacher1 = new User
        {
            Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
            UserName = "smirnova_teacher",
            Email = "smirnova@university.edu",
            FirstName = "Elena",
            LastName = "Smirnova",
            MiddleName = "Dmitrievna",
            Role = UserRole.Teacher
        };

        context.Users.AddRange(dean, curator1, curator2, teacher1);
        context.SaveChanges();

        // Create faculty
        var faculty = new Faculty
        {
            Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            Name = "Faculty of Information Technologies",
            ShortName = "FIT",
            DeanId = dean.Id
        };

        context.Faculties.Add(faculty);
        context.SaveChanges();

        // Create specialties
        var specialty1 = new Specialty
        {
            Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
            Name = "Information Systems and Technologies",
            Code = "09.03.02",
            FacultyId = faculty.Id,
            DurationYears = 4,
            Level = EducationLevel.Bachelor
        };

        var specialty2 = new Specialty
        {
            Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
            Name = "Software Engineering",
            Code = "09.03.04",
            FacultyId = faculty.Id,
            DurationYears = 4,
            Level = EducationLevel.Bachelor
        };

        context.Specialties.AddRange(specialty1, specialty2);
        context.SaveChanges();

        // Create groups
        var group1 = new Group
        {
            Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
            Name = "IST-21-1",
            Code = "IST211",
            Course = 3,
            SpecialtyId = specialty1.Id,
            Form = EducationForm.FullTime,
            StartYear = 2021,
            CuratorId = curator1.Id
        };

        var group2 = new Group
        {
            Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
            Name = "SE-22-1",
            Code = "SE221",
            Course = 2,
            SpecialtyId = specialty2.Id,
            Form = EducationForm.FullTime,
            StartYear = 2022,
            CuratorId = curator2.Id
        };

        context.Groups.AddRange(group1, group2);
        context.SaveChanges();

        // Create students
        var student1 = new Student
        {
            Id = Guid.NewGuid(),
            FirstName = "Alexey",
            LastName = "Kozlov",
            MiddleName = "Vladimirovich",
            BirthDate = new DateTime(2003, 5, 15),
            Email = "kozlov.a@student.edu",
            Phone = "+79001234567",
            PassportSeries = "4512",
            PassportNumber = "123456",
            EnrollmentDate = new DateTime(2021, 9, 1),
            Status = StudentStatus.Active,
            GroupId = group1.Id
        };

        var student2 = new Student
        {
            Id = Guid.NewGuid(),
            FirstName = "Maria",
            LastName = "Volkova",
            MiddleName = "Alexandrovna",
            BirthDate = new DateTime(2003, 8, 20),
            Email = "volkova.m@student.edu",
            Phone = "+79007654321",
            PassportSeries = "4513",
            PassportNumber = "234567",
            EnrollmentDate = new DateTime(2021, 9, 1),
            Status = StudentStatus.Active,
            GroupId = group1.Id
        };

        var student3 = new Student
        {
            Id = Guid.NewGuid(),
            FirstName = "Dmitry",
            LastName = "Morozov",
            MiddleName = "Andreevich",
            BirthDate = new DateTime(2004, 3, 10),
            Email = "morozov.d@student.edu",
            Phone = "+79009876543",
            PassportSeries = "4514",
            PassportNumber = "345678",
            EnrollmentDate = new DateTime(2022, 9, 1),
            Status = StudentStatus.Active,
            GroupId = group2.Id
        };

        context.Students.AddRange(student1, student2, student3);
        context.SaveChanges();

        // Create subjects
        var subject1 = new Subject
        {
            Id = Guid.Parse("ffff1111-ffff-1111-ffff-111111111111"),
            Name = "Database Systems",
            Code = "DB101",
            Credits = 5
        };

        var subject2 = new Subject
        {
            Id = Guid.Parse("ffff2222-ffff-2222-ffff-222222222222"),
            Name = "Web Development",
            Code = "WEB201",
            Credits = 4
        };

        var subject3 = new Subject
        {
            Id = Guid.Parse("ffff3333-ffff-3333-ffff-333333333333"),
            Name = "Algorithms and Data Structures",
            Code = "ALG101",
            Credits = 6
        };

        context.Subjects.AddRange(subject1, subject2, subject3);
        context.SaveChanges();

        // Create enrollments
        var enrollment1 = new Enrollment
        {
            Id = Guid.NewGuid(),
            StudentId = student1.Id,
            Type = EnrollmentType.Admission,
            Date = new DateTime(2021, 9, 1),
            OrderNumber = "123-С",
            OrderDate = new DateTime(2021, 8, 25),
            Reason = "Admission based on entrance exams",
            NewGroupId = group1.Id
        };

        var enrollment2 = new Enrollment
        {
            Id = Guid.NewGuid(),
            StudentId = student2.Id,
            Type = EnrollmentType.Admission,
            Date = new DateTime(2021, 9, 1),
            OrderNumber = "123-С",
            OrderDate = new DateTime(2021, 8, 25),
            Reason = "Admission based on entrance exams",
            NewGroupId = group1.Id
        };

        var enrollment3 = new Enrollment
        {
            Id = Guid.NewGuid(),
            StudentId = student3.Id,
            Type = EnrollmentType.Admission,
            Date = new DateTime(2022, 9, 1),
            OrderNumber = "145-С",
            OrderDate = new DateTime(2022, 8, 25),
            Reason = "Admission based on USE results",
            NewGroupId = group2.Id
        };

        context.Enrollments.AddRange(enrollment1, enrollment2, enrollment3);
        context.SaveChanges();

        // Create academic performances
        var performance1 = new AcademicPerformance
        {
            StudentId = student1.Id,
            SubjectId = subject1.Id,
            Semester = 5,
            ControlType = ControlType.Exam,
            Grade = 5,
            ExamDate = new DateTime(2023, 6, 15),
            TeacherId = teacher1.Id
        };

        var performance2 = new AcademicPerformance
        {
            StudentId = student1.Id,
            SubjectId = subject2.Id,
            Semester = 5,
            ControlType = ControlType.DifferentiatedCredit,
            Grade = 4,
            ExamDate = new DateTime(2023, 6, 20),
            TeacherId = teacher1.Id
        };

        var performance3 = new AcademicPerformance
        {
            StudentId = student2.Id,
            SubjectId = subject1.Id,
            Semester = 5,
            ControlType = ControlType.Exam,
            Grade = 5,
            ExamDate = new DateTime(2023, 6, 15),
            TeacherId = teacher1.Id
        };

        var performance4 = new AcademicPerformance
        {
            StudentId = student3.Id,
            SubjectId = subject3.Id,
            Semester = 3,
            ControlType = ControlType.Exam,
            Grade = 4,
            ExamDate = new DateTime(2024, 1, 20),
            TeacherId = teacher1.Id
        };

        context.AcademicPerformances.AddRange(performance1, performance2, performance3, performance4);
        context.SaveChanges();
    }
}
