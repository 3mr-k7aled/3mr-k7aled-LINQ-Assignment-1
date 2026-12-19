
using System.Globalization;
using System.Text;
using LmsLinq.Data;
using LmsLinq.Models;


var db = LmsDb.CreateSeeded(seed: 42);

// NO.1

{
    var today = new DateTime(2026, 3, 15);
    var limit = today.AddDays(-30);

    var methodResult = db.StudentList
        .Where(student => student.AdmissionDate.Year == 2025
            && (student.User.LastLoginAtUtc == null || student.User.LastLoginAtUtc < limit))
        .OrderBy(student => student.User.LastLoginAtUtc)
        .ThenBy(student => student.StudentNumber);

    foreach (var student in methodResult)
        Console.WriteLine($"{student.StudentNumber} {student.User.FirstName} {student.User.LastName}" +
            $" last login: {student.User.LastLoginAtUtc?.ToString("yyyy-MM-dd") ?? "never"}");

    var queryResult =
        from student in db.StudentList
        where student.AdmissionDate.Year == 2025
            && (student.User.LastLoginAtUtc == null || student.User.LastLoginAtUtc < limit)
        orderby student.User.LastLoginAtUtc, student.StudentNumber
        select student;

    foreach (var student in queryResult)
        Console.WriteLine($"{student.StudentNumber} {student.User.FirstName} {student.User.LastName}" +
            $" last login: {student.User.LastLoginAtUtc?.ToString("yyyy-MM-dd") ?? "never"}");
    Console.WriteLine("-------------------------------------------------------------------------------------------");
}

// N0.2

{
 
    var methodLessons = db.CourseModuleList
        .Where(module => module.Course.Code == "CS101")
        .OrderBy(module => module.SortOrder)
        .Take(1)
        .SelectMany(module => module.Lessons)
        .OrderBy(lesson => lesson.SortOrder)
        .ToList();

    var number = 1;
    foreach (var lesson in methodLessons)
    {
        Console.WriteLine($"{number}. {lesson.Title} ({lesson.EstimatedMinutes} min)");
        number++;
    }
    Console.WriteLine($"Total: {methodLessons.Sum(lesson => (int?)lesson.EstimatedMinutes ?? 0)} min");

    Console.WriteLine("--- query syntax ---");

    var queryLessons =
        (from module in db.CourseModuleList
         where module.Course.Code == "CS101"
         orderby module.SortOrder
         select module).First().Lessons
        .OrderBy(lesson => lesson.SortOrder)
        .ToList();

    number = 1;
    foreach (var lesson in queryLessons)
    {
        Console.WriteLine($"{number}. {lesson.Title} ({lesson.EstimatedMinutes} min)");
        number++;
    }
    Console.WriteLine($"Total: {queryLessons.Sum(lesson => (int?)lesson.EstimatedMinutes ?? 0)} min");
     Console.WriteLine("-------------------------------------------------------------------------------------------");
}

// NO.3

{
    var result = db.SectionList
        .Where(section => section.Term.TermCode == "2026-SPRING" && !section.Enrollments.Any());                                                  //**

    foreach (var section in result)
        Console.WriteLine($"{section.SectionCode} {section.Course.Title} (capacity {section.Capacity})");
}
    Console.WriteLine("-------------------------------------------------------------------------------------------");

// NO.4

{
    var result = db.InstructorList
        .Where(instructor => instructor.Department.Code == "SE")
        .OrderBy(instructor => instructor.HireDate)
        .Take(5);

    foreach (var instructor in result)
        Console.WriteLine($"{instructor.HireDate:yyyy-MM-dd} {instructor.User.FirstName} {instructor.User.LastName}, {instructor.AcademicTitle}");
}
    Console.WriteLine("-------------------------------------------------------------------------------------------");

// N0.5

{
    var result = db.EnrollmentList
        .Where(enrollment => enrollment.Student.StudentNumber == "S202500108"
            && enrollment.EnrollmentStatusId == 1                      
            && enrollment.Section.Term.TermCode == "2026-SPRING")
        .SelectMany(enrollment => enrollment.Section.MeetingSlots)
        .OrderBy(slot => "SMTWRF".IndexOf(slot.DayCode))               
        .ThenBy(slot => slot.StartTime);

    foreach (var slot in result)
        Console.WriteLine($"{slot.DayCode} {slot.StartTime:HH\\:mm}-{slot.EndTime:HH\\:mm}" +
            $" {slot.Section.Course.Code} {slot.Section.Course.Title} @ {slot.Section.Location}");
}
    Console.WriteLine("-------------------------------------------------------------------------------------------");

// NO.6

{
    var today = new DateTime(2026, 3, 15);

    var result = db.SectionList
        .Where(section => section.Term.TermCode == "2026-SPRING"
            && section.Instructors.Any(assignment => assignment.Instructor.EmployeeNumber == "EMP-2015-1000"))
        .Select(section => new
        {
            section.SectionCode,                                                                                                                       //**
            section.Capacity,
            Enrolled = section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1),   
            Waitlist = section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 4)   
        })
        .OrderByDescending(row => (double)row.Enrolled / row.Capacity)
        .ThenBy(row => row.SectionCode);

    foreach (var row in result)
        Console.WriteLine($"{row.SectionCode} {row.Enrolled}/{row.Capacity} ({row.Enrolled * 100.0 / row.Capacity:F0}%) waitlist {row.Waitlist}");
}
    Console.WriteLine("-------------------------------------------------------------------------------------------");

// NO.7

{
    var result = db.PaymentMethodList
        .Select(method => new
        {
            method.Name,
            Total = method.Payments.Sum(payment => payment.Amount),
            Largest = method.Payments.Max(payment => (decimal?)payment.Amount)   
        })
        .OrderByDescending(row => row.Total);

    foreach (var row in result)
        Console.WriteLine($"{row.Name} {row.Total:N0} EGP largest {row.Largest:N0}");
}
    Console.WriteLine("-------------------------------------------------------------------------------------------");

// NO.8

{
    var result = db.InstructorList
        .Where(instructor => !instructor.SectionAssignments
            .Any(assignment => assignment.Section.Term.TermCode == "2026-SPRING"));                                                            //**

    foreach (var instructor in result)
        Console.WriteLine($"{instructor.Department.Code} {instructor.User.FirstName} {instructor.User.LastName} ({instructor.AcademicTitle})");
}

Console.WriteLine("-------------------------------------------------------------------------------------------");

// NO.9

{
    var courses = db.CourseList
        .Where(course => course.Title.Contains("data", StringComparison.OrdinalIgnoreCase))
        .ToList();
    var programs = db.ProgramList
        .Where(program => program.Name.Contains("data", StringComparison.OrdinalIgnoreCase))
        .ToList();
    var departments = db.DepartmentList
        .Where(department => department.Name.Contains("data", StringComparison.OrdinalIgnoreCase))
        .ToList();

    var totalResults = courses.Count + programs.Count + departments.Count;

    Console.WriteLine($"{totalResults} results; Courses tab:");
    foreach (var course in courses)
        Console.WriteLine($"{course.Code} {course.Title}");
}
Console.WriteLine("-------------------------------------------------------------------------------------------");

// NO.10

{
    var result = db.SectionList
        .Where(section => section.Term.TermCode == "2026-SPRING"
            && section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1) < section.Capacity)
        .Select(section => new
        {
            section.SectionCode,                                                                                                      //**
            Next = section.Enrollments
                .Where(enrollment => enrollment.EnrollmentStatusId == 4)      
                .OrderBy(enrollment => enrollment.WaitlistPosition)
                .FirstOrDefault()
        })
        .Where(row => row.Next != null);

    foreach (var row in result)
        Console.WriteLine($"{row.SectionCode}: promote {row.Next!.Student.StudentNumber} (waitlist #{row.Next.WaitlistPosition})");
}
    Console.WriteLine("-------------------------------------------------------------------------------------------");

// NO.11

{
    var result = db.EnrollmentList
        .Where(enrollment => enrollment.Section.SectionCode == "CS101-T6-S1"
            && enrollment.EnrollmentStatusId == 1)
        .OrderBy(enrollment => enrollment.Student.User.LastName)
        .ThenBy(enrollment => enrollment.Student.User.FirstName)
        .Skip(10)      
        .Take(10)      
        .Select(enrollment => $"{enrollment.Student.User.LastName}, {enrollment.Student.User.FirstName}");

    Console.WriteLine(string.Join(" | ", result));
}
    Console.WriteLine("-------------------------------------------------------------------------------------------");

// NO.12

{
    var invoice = db.InvoiceList
        .FirstOrDefault(invoice => invoice.InvoiceNumber == "INV-2026-SPRING-S202100014");

    if (invoice == null)
    {
        Console.WriteLine("Invoice not found");
    }
    else
    {
        foreach (var item in invoice.Items)
            Console.WriteLine($"{item.Description} {item.LineAmount}");

        Console.WriteLine($"Total {invoice.TotalAmount} Paid {invoice.PaidAmount} Remaining {invoice.TotalAmount - invoice.PaidAmount}");
    }
}
    Console.WriteLine("-------------------------------------------------------------------------------------------");

// NO.13

{
    var emails = db.InvoiceList
        .Where(invoice => invoice.PaidAmount < invoice.TotalAmount)
        .Select(invoice => invoice.Student.User.Email)
        .Distinct()
        .OrderBy(email => email, StringComparer.Ordinal)
        .ToList();

    for (var start = 0; start < emails.Count; start += 100)
    {
        var batch = emails.Skip(start).Take(100).ToList();
        Console.WriteLine($"batch of {batch.Count}: {batch.First()} .. {batch.Last()}");
    }
}

Console.WriteLine("-------------------------------------------------------------------------------------------");

// NO.14

{
    var student = db.StudentList.First(student => student.StudentNumber == "S202400059");
    var program = student.Memberships.First(membership => membership.IsActive).Program;

    var passed = student.Enrollments
        .Where(enrollment => enrollment.FinalScore >= enrollment.Section.Course.PassingScore)
        .ToList();
                                                                                                                                                     //**
    var canRegister = program.ProgramCourses
        .Select(programCourse => programCourse.Course)
        .Where(course => course.IsActive
            && !passed.Any(enrollment => enrollment.Section.CourseId == course.Id)
            && course.Prerequisites.All(prerequisite => passed.Any(enrollment =>
                enrollment.Section.CourseId == prerequisite.PrerequisiteCourseId
                && enrollment.FinalScore >= prerequisite.MinimumGradePercent)))
        .OrderBy(course => course.Code);

    var passedCount = passed.Select(enrollment => enrollment.Section.CourseId).Distinct().Count();
    Console.WriteLine($"{program.Code}, passed {passedCount} courses");
    Console.WriteLine(string.Join(", ", canRegister.Select(course => course.Code)));
}

    Console.WriteLine("-------------------------------------------------------------------------------------------");

// NO.15

{
    var result = db.StudentList
        .Where(student => student.CurrentGpa < 2.0m)
        .SelectMany(student => student.Enrollments)
        .Where(enrollment => enrollment.EnrollmentStatusId == 1                      
            && enrollment.Section.Term.TermCode == "2026-SPRING"
            && enrollment.AttendanceRecords.Any(record => record.AttendanceStatusId == 2));  

    foreach (var enrollment in result)
        Console.WriteLine($"{enrollment.Student.StudentNumber} {enrollment.Student.CurrentGpa:F2} {enrollment.Section.Course.Code}");
}
    Console.WriteLine("-------------------------------------------------------------------------------------------");

// NO.16

{
    var result = db.EnrollmentList
        .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING"
            && enrollment.AttendanceRecords.Any()                                              
            && enrollment.AttendanceRecords.Count == enrollment.Section.AttendanceSessions.Count
            && enrollment.AttendanceRecords.All(record =>
                record.AttendanceStatusId == 1 || record.AttendanceStatusId == 5));           

    foreach (var enrollment in result)
        Console.WriteLine($"{enrollment.Student.StudentNumber} {enrollment.Section.Course.Code} ({enrollment.AttendanceRecords.Count} sessions)");
}
    Console.WriteLine("-------------------------------------------------------------------------------------------");

// NO.17

{
    var result = db.StudentList
        .Where(student => student.CurrentGpa < 2.0m
            && student.Enrollments.Any(enrollment => enrollment.EnrollmentStatusId == 1
                && enrollment.Section.Term.TermCode == "2026-SPRING"))
        .Select(student => new
        {
            student.StudentNumber,
            student.CurrentGpa,
            Debt = student.Invoices.Sum(invoice => invoice.TotalAmount - invoice.PaidAmount)
        })
        .Where(row => row.Debt > 0)
        .OrderBy(row => row.CurrentGpa)
        .ThenByDescending(row => row.Debt);

    foreach (var row in result)
        Console.WriteLine($"{row.StudentNumber} GPA {row.CurrentGpa:F2} owes {row.Debt}");
}
    Console.WriteLine("-------------------------------------------------------------------------------------------");

// NO.18
{
    var result = db.EnrollmentList
        .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING"
            && enrollment.FinalScore != null)
        .GroupBy(enrollment => enrollment.Section.Course.Code)
        .Select(courseGroup => new
        {
            Code = courseGroup.Key,                                                                                                     //**
            Average = courseGroup.Average(enrollment => enrollment.FinalScore!.Value),
            Lowest = courseGroup.Min(enrollment => enrollment.FinalScore!.Value),
            Highest = courseGroup.Max(enrollment => enrollment.FinalScore!.Value)
        })
        .OrderBy(row => row.Average)
        .Take(5);

    foreach (var row in result)
        Console.WriteLine($"{row.Code} avg {row.Average:F2} min {row.Lowest:F2} max {row.Highest:F2}");
}
    Console.WriteLine("-------------------------------------------------------------------------------------------");

// NO.19
{
    var transcript = db.EnrollmentList
        .Where(enrollment => enrollment.Student.StudentNumber == "S202300178"
            && enrollment.FinalGrade != null)
        .OrderBy(enrollment => enrollment.Section.Term.StartDate)
        .ThenBy(enrollment => enrollment.Section.Course.Code)
        .ToList();

    foreach (var enrollment in transcript)
        Console.WriteLine($"{enrollment.Section.Term.TermCode} {enrollment.Section.Course.Code} {enrollment.FinalGrade} {enrollment.Section.Course.CreditHours:0.#}h");

    var creditsEarned = transcript
        .Where(enrollment => enrollment.FinalScore >= enrollment.Section.Course.PassingScore)
        .Sum(enrollment => enrollment.Section.Course.CreditHours);

    var lastTerm = transcript.LastOrDefault()?.Section.Term.TermCode ?? "none";

    Console.WriteLine($"Credits earned: {creditsEarned:0.#}");
    Console.WriteLine($"Last term: {lastTerm}");
}
    Console.WriteLine("-------------------------------------------------------------------------------------------");

// NO.20
{
    var result = db.CourseList
        .Select(course => new
        {
            course.Code,
            Sections = course.Sections.Where(section => section.Term.TermCode == "2026-SPRING").ToList()
        })
        .Where(row => row.Sections.Any()
            && row.Sections.All(section =>
                section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1) >= section.Capacity * 0.8)
            && row.Sections.Any(section =>
                section.Enrollments.Any(enrollment => enrollment.EnrollmentStatusId == 4)));

    foreach (var row in result)
        Console.WriteLine($"{row.Code}: {row.Sections.Count} sections");


        Console.WriteLine ($" done :) ");
}