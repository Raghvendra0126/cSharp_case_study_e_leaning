namespace MyLmsProject;

class Program
{
    private static User? _currentUser;

    static void Main(string[] args)
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("    Welcome to Learning Management System");
        Console.WriteLine("==========================================");
        Console.WriteLine();

        DatabaseHelper.InitializeDatabase();
        Console.WriteLine();

        bool isRunning = true;
        while (isRunning)
        {
            if (_currentUser == null)
            {
                ShowLoginScreen();
            }
            else
            {
                if (_currentUser.Role == "Teacher")
                {
                    ShowTeacherMenu();
                }
                else if (_currentUser.Role == "Student")
                {
                    ShowStudentMenu();
                }
            }
        }
    }

    static void ShowLoginScreen()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("                   LOGIN");
        Console.WriteLine("==========================================");

        Console.Write("Enter Email: ");
        string email = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter Password: ");
        string password = Console.ReadLine() ?? string.Empty;

        var user = DatabaseHelper.AuthenticateUser(email, password);

        if (user != null)
        {
            _currentUser = user;
            Console.WriteLine();
            Console.WriteLine($"Welcome, {user.Name}! You are logged in as a {user.Role}.");
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("Invalid email or password. Please try again.");
            Console.WriteLine();
        }
    }

    static void ShowTeacherMenu()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine($"         TEACHER MENU - {_currentUser!.Name}");
        Console.WriteLine("==========================================");
        Console.WriteLine("1. Create New Course");
        Console.WriteLine("2. View My Courses");
        Console.WriteLine("3. Logout");
        Console.WriteLine("==========================================");
        Console.Write("Select an option (1-3): ");

        string choice = Console.ReadLine() ?? string.Empty;
        Console.WriteLine();

        switch (choice)
        {
            case "1":
                CreateCourse();
                break;
            case "2":
                ViewTeacherCourses();
                break;
            case "3":
                Logout();
                break;
            default:
                Console.WriteLine("Invalid option. Please select 1, 2, or 3.");
                Console.WriteLine();
                break;
        }
    }

    static void CreateCourse()
    {
        Console.WriteLine("--- Create New Course ---");

        Console.Write("Enter Course Title: ");
        string title = Console.ReadLine() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Course title cannot be empty.");
            Console.WriteLine();
            return;
        }

        Console.Write("Enter Duration (e.g., '8 weeks'): ");
        string duration = Console.ReadLine() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(duration))
        {
            Console.WriteLine("Duration cannot be empty.");
            Console.WriteLine();
            return;
        }

        DatabaseHelper.CreateCourse(title, duration, _currentUser!.Name);
        Console.WriteLine();
    }

    static void ViewTeacherCourses()
    {
        Console.WriteLine("--- My Courses ---");

        var courses = DatabaseHelper.GetCoursesByTeacher(_currentUser!.Name);

        if (courses.Count == 0)
        {
            Console.WriteLine("You haven't created any courses yet.");
        }
        else
        {
            Console.WriteLine($"{"ID",-6}{"Title",-35}{"Duration",-15}");
            Console.WriteLine(new string('-', 56));

            foreach (var course in courses)
            {
                Console.WriteLine($"{course.CourseId,-6}{course.Title,-35}{course.Duration,-15}");
            }
        }
        Console.WriteLine();
    }

    static void ShowStudentMenu()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine($"         STUDENT MENU - {_currentUser!.Name}");
        Console.WriteLine("==========================================");
        Console.WriteLine("1. View Available Courses");
        Console.WriteLine("2. Enroll in a Course");
        Console.WriteLine("3. My Enrollments");
        Console.WriteLine("4. Logout");
        Console.WriteLine("==========================================");
        Console.Write("Select an option (1-4): ");

        string choice = Console.ReadLine() ?? string.Empty;
        Console.WriteLine();

        switch (choice)
        {
            case "1":
                ViewAllCourses();
                break;
            case "2":
                EnrollInCourse();
                break;
            case "3":
                ViewMyEnrollments();
                break;
            case "4":
                Logout();
                break;
            default:
                Console.WriteLine("Invalid option. Please select 1, 2, 3, or 4.");
                Console.WriteLine();
                break;
        }
    }

    static void ViewAllCourses()
    {
        Console.WriteLine("--- Available Courses ---");

        var courses = DatabaseHelper.GetAllCourses();

        if (courses.Count == 0)
        {
            Console.WriteLine("No courses available at the moment.");
        }
        else
        {
            Console.WriteLine($"{"ID",-6}{"Title",-30}{"Duration",-12}{"Teacher",-20}");
            Console.WriteLine(new string('-', 68));

            foreach (var course in courses)
            {
                Console.WriteLine($"{course.CourseId,-6}{course.Title,-30}{course.Duration,-12}{course.TeacherName,-20}");
            }
        }
        Console.WriteLine();
    }

    static void EnrollInCourse()
    {
        Console.WriteLine("--- Enroll in a Course ---");

        ViewAllCourses();

        Console.Write("Enter Course ID to enroll: ");
        string input = Console.ReadLine() ?? string.Empty;

        if (!int.TryParse(input, out int courseId))
        {
            Console.WriteLine("Invalid Course ID. Please enter a number.");
            Console.WriteLine();
            return;
        }

        if (!DatabaseHelper.CourseExists(courseId))
        {
            Console.WriteLine("Course not found. Please enter a valid Course ID.");
            Console.WriteLine();
            return;
        }

        if (DatabaseHelper.IsAlreadyEnrolled(_currentUser!.Id, courseId))
        {
            Console.WriteLine("You are already enrolled in this course.");
            Console.WriteLine();
            return;
        }

        DatabaseHelper.EnrollStudent(_currentUser!.Id, courseId);
        Console.WriteLine();
    }

    static void ViewMyEnrollments()
    {
        Console.WriteLine("--- My Enrollments ---");

        var courses = DatabaseHelper.GetStudentEnrollments(_currentUser!.Id);

        if (courses.Count == 0)
        {
            Console.WriteLine("You are not enrolled in any courses yet.");
            Console.WriteLine("Tip: Use option 2 to enroll in a course!");
        }
        else
        {
            Console.WriteLine($"{"ID",-6}{"Title",-30}{"Duration",-12}{"Teacher",-20}");
            Console.WriteLine(new string('-', 68));

            foreach (var course in courses)
            {
                Console.WriteLine($"{course.CourseId,-6}{course.Title,-30}{course.Duration,-12}{course.TeacherName,-20}");
            }
        }
        Console.WriteLine();
    }

    static void Logout()
    {
        Console.WriteLine($"Goodbye, {_currentUser!.Name}! You have been logged out.");
        Console.WriteLine();
        _currentUser = null;
    }
}
