using Microsoft.Data.Sqlite;

namespace MyLmsProject;

public static class DatabaseHelper
{
    private const string ConnectionString = "Data Source=lms.db";

    public static void InitializeDatabase()
    {
        using (var connection = new SqliteConnection(ConnectionString))
        {
            connection.Open();

            string createUsersTable = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Email TEXT NOT NULL,
                    Password TEXT NOT NULL,
                    Role TEXT NOT NULL
                )";

            string createCoursesTable = @"
                CREATE TABLE IF NOT EXISTS Courses (
                    CourseId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Duration TEXT NOT NULL,
                    TeacherName TEXT NOT NULL
                )";

            string createEnrollmentsTable = @"
                CREATE TABLE IF NOT EXISTS Enrollments (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    StudentId INTEGER NOT NULL,
                    CourseId INTEGER NOT NULL,
                    FOREIGN KEY (StudentId) REFERENCES Users(Id),
                    FOREIGN KEY (CourseId) REFERENCES Courses(CourseId)
                )";

            ExecuteNonQuery(connection, createUsersTable);
            ExecuteNonQuery(connection, createCoursesTable);
            ExecuteNonQuery(connection, createEnrollmentsTable);

            if (IsTableEmpty(connection, "Users"))
            {
                SeedData(connection);
            }
        }

        Console.WriteLine("Database initialized successfully!");
    }

    private static void ExecuteNonQuery(SqliteConnection connection, string sql)
    {
        using (var command = new SqliteCommand(sql, connection))
        {
            command.ExecuteNonQuery();
        }
    }

    private static bool IsTableEmpty(SqliteConnection connection, string tableName)
    {
        string sql = $"SELECT COUNT(*) FROM {tableName}";
        using (var command = new SqliteCommand(sql, connection))
        {
            long count = (long)command.ExecuteScalar()!;
            return count == 0;
        }
    }

    private static void SeedData(SqliteConnection connection)
    {
        Console.WriteLine("Seeding initial data...");

        InsertUser(connection, "Raghvendra Vaishnava", "raghve@school.com", "teacher123", "Teacher");

        InsertUser(connection, "vedant kotkar", "vedant@student.com", "student123", "Student");
        InsertUser(connection, "shubham sharma", "shubham@student.com", "student456", "Student");

        string insertCourse = @"
            INSERT INTO Courses (Title, Duration, TeacherName)
            VALUES (@Title, @Duration, @TeacherName)";

        using (var command = new SqliteCommand(insertCourse, connection))
        {
            command.Parameters.AddWithValue("@Title", "Introduction to C# Programming");
            command.Parameters.AddWithValue("@Duration", "8 weeks");
            command.Parameters.AddWithValue("@TeacherName", "Raghvendra Vaishnava");
            command.ExecuteNonQuery();
        }

        Console.WriteLine("Seed data inserted successfully!");
    }

    private static void InsertUser(SqliteConnection connection, string name, string email, string password, string role)
    {
        string sql = @"
            INSERT INTO Users (Name, Email, Password, Role)
            VALUES (@Name, @Email, @Password, @Role)";

        using (var command = new SqliteCommand(sql, connection))
        {
            command.Parameters.AddWithValue("@Name", name);
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@Password", password);
            command.Parameters.AddWithValue("@Role", role);
            command.ExecuteNonQuery();
        }
    }

    public static User? AuthenticateUser(string email, string password)
    {
        using (var connection = new SqliteConnection(ConnectionString))
        {
            connection.Open();

            string sql = "SELECT Id, Name, Email, Role FROM Users WHERE Email = @Email AND Password = @Password";

            using (var command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Password", password);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Email = reader.GetString(2),
                            Role = reader.GetString(3)
                        };
                    }
                }
            }
        }
        return null;
    }

    public static void CreateCourse(string title, string duration, string teacherName)
    {
        using (var connection = new SqliteConnection(ConnectionString))
        {
            connection.Open();

            string sql = @"
                INSERT INTO Courses (Title, Duration, TeacherName)
                VALUES (@Title, @Duration, @TeacherName)";

            using (var command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Title", title);
                command.Parameters.AddWithValue("@Duration", duration);
                command.Parameters.AddWithValue("@TeacherName", teacherName);
                command.ExecuteNonQuery();
            }
        }
        Console.WriteLine("Course created successfully!");
    }

    public static List<Course> GetCoursesByTeacher(string teacherName)
    {
        var courses = new List<Course>();

        using (var connection = new SqliteConnection(ConnectionString))
        {
            connection.Open();

            string sql = "SELECT CourseId, Title, Duration, TeacherName FROM Courses WHERE TeacherName = @TeacherName";

            using (var command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@TeacherName", teacherName);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        courses.Add(new Course
                        {
                            CourseId = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Duration = reader.GetString(2),
                            TeacherName = reader.GetString(3)
                        });
                    }
                }
            }
        }
        return courses;
    }

    public static List<Course> GetAllCourses()
    {
        var courses = new List<Course>();

        using (var connection = new SqliteConnection(ConnectionString))
        {
            connection.Open();

            string sql = "SELECT CourseId, Title, Duration, TeacherName FROM Courses";

            using (var command = new SqliteCommand(sql, connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        courses.Add(new Course
                        {
                            CourseId = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Duration = reader.GetString(2),
                            TeacherName = reader.GetString(3)
                        });
                    }
                }
            }
        }
        return courses;
    }

    public static bool CourseExists(int courseId)
    {
        using (var connection = new SqliteConnection(ConnectionString))
        {
            connection.Open();

            string sql = "SELECT COUNT(*) FROM Courses WHERE CourseId = @CourseId";

            using (var command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@CourseId", courseId);
                long count = (long)command.ExecuteScalar()!;
                return count > 0;
            }
        }
    }

    public static bool IsAlreadyEnrolled(int studentId, int courseId)
    {
        using (var connection = new SqliteConnection(ConnectionString))
        {
            connection.Open();

            string sql = "SELECT COUNT(*) FROM Enrollments WHERE StudentId = @StudentId AND CourseId = @CourseId";

            using (var command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@StudentId", studentId);
                command.Parameters.AddWithValue("@CourseId", courseId);
                long count = (long)command.ExecuteScalar()!;
                return count > 0;
            }
        }
    }

    public static void EnrollStudent(int studentId, int courseId)
    {
        using (var connection = new SqliteConnection(ConnectionString))
        {
            connection.Open();

            string sql = @"
                INSERT INTO Enrollments (StudentId, CourseId)
                VALUES (@StudentId, @CourseId)";

            using (var command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@StudentId", studentId);
                command.Parameters.AddWithValue("@CourseId", courseId);
                command.ExecuteNonQuery();
            }
        }
        Console.WriteLine("Enrolled successfully!");
    }

    public static List<Course> GetStudentEnrollments(int studentId)
    {
        var courses = new List<Course>();

        using (var connection = new SqliteConnection(ConnectionString))
        {
            connection.Open();

            string sql = @"
                SELECT c.CourseId, c.Title, c.Duration, c.TeacherName
                FROM Courses c
                INNER JOIN Enrollments e ON c.CourseId = e.CourseId
                WHERE e.StudentId = @StudentId";

            using (var command = new SqliteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@StudentId", studentId);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        courses.Add(new Course
                        {
                            CourseId = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Duration = reader.GetString(2),
                            TeacherName = reader.GetString(3)
                        });
                    }
                }
            }
        }
        return courses;
    }
}
