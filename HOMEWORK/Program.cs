


List<Student> students = new List<Student>
{
new Student { Id = 1, Name = "Alice", DateOfBirth = new DateTime(2000, 5, 15) },
new Student { Id = 2, Name = "Bob", DateOfBirth = new DateTime(1999, 8, 25) },
new Student { Id = 3, Name = "Charlie", DateOfBirth = new DateTime(2001, 3, 10) }
};


List<Course> courses = new List<Course>
{
new Course { Id = 101, Title = "Mathematics", Credits = 4 },
new Course { Id = 102, Title = "Computer Science", Credits = 3 },
new Course { Id = 103, Title = "Physics", Credits = 4 }
};


List<Enrollment> enrollments = new List<Enrollment>
{
new Enrollment { Id = 1, StudentId = 1, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 15) },
new Enrollment { Id = 2, StudentId = 1, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 20) },
new Enrollment { Id = 3, StudentId = 2, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 18) },
new Enrollment { Id = 4, StudentId = 3, CourseId = 103, EnrollmentDate = new DateTime(2023, 1, 22) },
new Enrollment { Id = 5, StudentId = 3, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 25) },
new Enrollment { Id = 6, StudentId = 3, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 30) }
};
List<Person> people = new List<Person>
{
    new Person { Id = 1, Name = "Ali", Age = 25, CityId = 1 },
    new Person { Id = 2, Name = "Laylo", Age = 22, CityId = 2 },
    new Person { Id = 3, Name = "Javlon", Age = 30, CityId = 1 },
    new Person { Id = 4, Name = "Malika", Age = 27, CityId = 3 },
    new Person { Id = 5, Name = "Bekzod", Age = 21, CityId = 2 }
};

List<City> cities = new List<City>
{
    new City { Id = 1, Name = "Toshkent" },
    new City { Id = 2, Name = "Samarqand" },
    new City { Id = 3, Name = "Buxoro" },
    new City { Id = 4, Name = "Namangan" },
    new City { Id = 5, Name = "Andijon" }
};
//// ht 1
//var student = from s in students
//              join e in enrollments on s.Id equals e.StudentId
//              join c in courses on e.CourseId equals c.Id
//              where c.Title == "Mathematics"
//              select s;
//foreach (var s  in students)
//{
//    Console.WriteLine(s.Name);
//}

//ht 2

//var student = from s in students 
//              join e in enrollments on s.Id equals e.StudentId
//              join c in courses on e.CourseId equals c.Id
//              where s.Name == "Charlie"
//              select c;
//foreach (var c  in student)
//{
//Console.WriteLine(c.Title);

//}

////ht3 --

//var multiCourseStudents =
//    (from s in students
//     join e in enrollments on s.Id equals e.StudentId
//     group e by s into g
//     where g.Count() > 1
//     select g.Key);

//foreach (var student in multiCourseStudents)
//{
//    Console.WriteLine(student.Name);
//}

////ht4 --

//var groupedData =
//    from s in students
//    join e in enrollments on s.Id equals e.StudentId
//    join c in courses on e.CourseId equals c.Id
//    let age = DateTime.Now.Year - s.DateOfBirth.Year
//    let ageRange = age < 20 ? "Under 20" :
//                   age <= 25 ? "20-25" : "Over 25"
//    group age by new { ageRange, c.Title } into g
//    select new
//    {
//        AgeRange = g.Key.ageRange,
//        Course = g.Key.Title,
//        AverageAge = g.Average()
//    };

//foreach (var group in groupedData)
//{
//    Console.WriteLine($"Age Range: {group.AgeRange}, Course: {group.Course}, Avg Age: {group.AverageAge:F2}");
//}

////5 

//var student =
//    from s in students
//    join e in enrollments on s.Id equals e.StudentId
//    join c in courses on e.CourseId equals c.Id
//    orderby s.DateOfBirth
//    orderby c.Credits
//    select  new { s.Id, c.Credits };
//foreach (var item in student)
//{
//    Console.WriteLine(item.ToString());
//}

//// 6 --

//var totalCreditsPerStudent =
//    from s in students
//    join e in enrollments on s.Id equals e.StudentId
//    join c in courses on e.CourseId equals c.Id
//    group c.Credits by s into g
//    select new
//    {
//        StudentName = g.Key.Name,
//        TotalCredits = g.Sum()
//    };

//foreach (var student in totalCreditsPerStudent)
//{
//    Console.WriteLine($"{student.StudentName} - Total Credits: {student.TotalCredits}");
//}

//// 7 
//var studentsPerCourse =
//    from c in courses
//    join e in enrollments on c.Id equals e.CourseId
//    join s in students on e.StudentId equals s.Id
//    group s by c.Title into g
//    select new
//    {
//        CourseTitle = g.Key,
//        StudentCount = g.Count()
//    };

//foreach (var course in studentsPerCourse)
//{
//    Console.WriteLine($"{course.CourseTitle} - Students: {course.StudentCount}");
//}

//var coursesNotEnrolledByBob =
//    from c in courses
//    where !(from e in enrollments
//            join s in students on e.StudentId equals s.Id
//            where s.Name == "Bob"
//            select e.CourseId).Contains(c.Id)
//    select c;

//foreach (var course in coursesNotEnrolledByBob)
//{
//    Console.WriteLine(course.Title);
//}


//// CT 1
//var names = from p in people
//            where p.Name.Length > 4
//            select p;
//foreach (var name in names)
//{
//    Console.WriteLine(name.Name);
//}

// //CT2

//var youngestPerCity =
//    (from p in people
//     join c in cities on p.CityId equals c.Id
//     orderby c.Name, p.Age
//     select new { p.Name, p.Age, CityName = c.Name })
//    .DistinctBy(x => x.CityName);

//foreach (var person in youngestPerCity)
//{
//    Console.WriteLine($"{person.Name} ({person.Age} yosh) - {person.CityName}");
//}
//// ct3
//var person =
//    from c in cities
//    join p in people on c.Id equals p.CityId into residents
//    select new
//    {
//        CityName = c.Name,
//        Residents = residents,
//        AverageAge = residents.Average(r => r.Age)
//    };

//foreach (var city in person)
//{
//    Console.WriteLine($"{city.CityName} - O'rtacha yosh: {city.AverageAge:F2}");
//    foreach (var resident in city.Residents)
//    {
//        Console.WriteLine($"   {resident.Name} ({resident.Age} yosh)");
//    }
//}

//// ct4
//var result =
//    from p in people
//    join c in cities on p.CityId equals c.Id
//    group p.Name by c.Name into g
//    select new
//    {
//        CityName = g.Key,
//        Residents = g.ToList()
//    };

//foreach (var city in result)
//{
//    Console.WriteLine(city.CityName);
//    foreach (var name in city.Residents)
//    {
//        Console.WriteLine($"   {name}");
//    }
//}

//ct5
var person =
    from p in people
    join c in cities on p.CityId equals c.Id
    where c.Name.StartsWith("N") || c.Name.StartsWith("L")
    select new
    {
        PersonName = p.Name,
        CityName = c.Name
    };

foreach (var item in person)
{
    Console.WriteLine($"{item.PersonName} - {item.CityName}");
}



class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
}

class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public int Credits { get; set; }
}
class Enrollment
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrollmentDate { get; set; }
}
class Person
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int Age { get; set; }
    public int CityId { get; set; }
}
class City
{
    public int Id { get; set; }
    public string? Name { get; set; }
}