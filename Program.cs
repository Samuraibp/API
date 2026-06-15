using Microsoft.Extensions.Configuration;
using Dapper;
using Microsoft.Data.SqlClient;

namespace API
{
    internal class Program
    {

        static IConfigurationRoot configuration;
        static string? ConnectionString;

        static void Main(string[] args)
        {
            configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

            ConnectionString = configuration.GetConnectionString("DefaultConnection");


            while (true)
            {
                Console.Clear();

                Console.WriteLine("========== QUERIES ==========");
                Console.WriteLine("1. Rooms where Edward Hopper lectures");
                Console.WriteLine("2. Assistant surnames teaching group F505");
                Console.WriteLine("3. Subjects taught by Alex Carmack for 5th year groups");
                Console.WriteLine("4. Teachers who do not lecture on Monday");
                Console.WriteLine("5. Free rooms on Wednesday, week 2, class 3");
                Console.WriteLine("6. Computer Science teachers not curating Software Development groups");
                Console.WriteLine("7. All building numbers");
                Console.WriteLine("8. Teachers ordered by positions");
                Console.WriteLine("9. Days with classes in A311 and A104");
                Console.WriteLine("0. Exit");
                Console.Write("\nChoose option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Query1();
                        break;
                    case "2":
                        Query2();
                        break;
                    case "3":
                        Query3();
                        break;
                    case "4":
                        Query4();
                        break;
                    case "5":
                        Query5();
                        break;
                    case "6":
                        Query6();
                        break;
                    case "7":
                        Query7();
                        break;
                    case "8":
                        Query8();
                        break;
                    case "9":
                        Query9();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        Pause();
                        break;
                }
            }
        }

        static void Query1()
        {
            const string sql = @"
            SELECT DISTINCT lr.Name
            FROM LectureRooms lr
            JOIN Schedules s ON s.LectureRoomId = lr.Id
            JOIN Lectures l ON l.Id = s.LectureId
            JOIN Teachers t ON t.Id = l.TeacherId
            WHERE t.Name = 'Edward'
            AND t.Surname = 'Hopper'";

            ExecuteAndPrint(sql);
        }

        static void Query2()
        {
            const string sql = @"
            SELECT DISTINCT t.Surname
            FROM Teachers t
            JOIN Assistants a ON a.TeacherId = t.Id
            JOIN Lectures l ON l.TeacherId = t.Id
            JOIN GroupLectures gl ON gl.LectureId = l.Id
            JOIN Groups g ON g.Id = gl.GroupId
            WHERE g.Name = 'F505'";

            ExecuteAndPrint(sql);
        }

        static void Query3()
        {
            const string sql = @"
            SELECT DISTINCT s.Name
            FROM Subjects s
            JOIN Lectures l ON l.SubjectId = s.Id
            JOIN Teachers t ON t.Id = l.TeacherId
            JOIN GroupLectures gl ON gl.LectureId = l.Id
            JOIN Groups g ON g.Id = gl.GroupId
            WHERE t.Name = 'Alex'
            AND t.Surname = 'Carmack'
            AND g.Year = 5";

            ExecuteAndPrint(sql);
        }

        static void Query4()
        {
            const string sql = @"
            SELECT DISTINCT t.Surname
            FROM Teachers t
            WHERE t.Id NOT IN
            (
                SELECT l.TeacherId
                FROM Lectures l
                JOIN Schedules s ON s.LectureId = l.Id
                WHERE s.DayOfWeek = 1
            )";

            ExecuteAndPrint(sql);
        }

        static void Query5()
        {
            const string sql = @"
            SELECT lr.Name AS Room, lr.Building
            FROM LectureRooms lr
            WHERE lr.Id NOT IN
            (
                SELECT s.LectureRoomId
                FROM Schedules s
                WHERE s.DayOfWeek = 3
                  AND s.Week = 2
                  AND s.Class = 3
            )";

            ExecuteAndPrint(sql);
        }

        static void Query6()
        {
            const string sql = @"
            SELECT DISTINCT
                   t.Name + ' ' + t.Surname AS FullName
            FROM Teachers t
            JOIN Lectures l ON l.TeacherId = t.Id
            JOIN GroupLectures gl ON gl.LectureId = l.Id
            JOIN Groups g ON g.Id = gl.GroupId
            JOIN Departments d ON d.Id = g.DepartmentId
            JOIN Faculties f ON f.Id = d.FacultyId
            WHERE f.Name = 'Computer Science'
            AND t.Id NOT IN
            (
                SELECT c.TeacherId
                FROM Curators c
                JOIN GroupCurators gc ON gc.CuratorId = c.Id
                JOIN Groups g2 ON g2.Id = gc.GroupId
                JOIN Departments d2 ON d2.Id = g2.DepartmentId
                WHERE d2.Name = 'Software Development'
            )";

            ExecuteAndPrint(sql);
        }

        static void Query7()
        {
            const string sql = @"
            SELECT Building FROM Faculties
            UNION
            SELECT Building FROM Departments
            UNION
            SELECT Building FROM LectureRooms";

            ExecuteAndPrint(sql);
        }

        static void Query8()
        {
            const string sql = @"
            SELECT
                t.Name + ' ' + t.Surname AS FullName,
                'Dean' AS Position,
                1 AS SortOrder
            FROM Teachers t
            JOIN Deans d ON d.TeacherId = t.Id

            UNION ALL

            SELECT
                t.Name + ' ' + t.Surname,
                'Head',
                2
            FROM Teachers t
            JOIN Heads h ON h.TeacherId = t.Id

            UNION ALL

            SELECT
                t.Name + ' ' + t.Surname,
                'Teacher',
                3
            FROM Teachers t

            UNION ALL

            SELECT
                t.Name + ' ' + t.Surname,
                'Curator',
                4
            FROM Teachers t
            JOIN Curators c ON c.TeacherId = t.Id

            UNION ALL

            SELECT
                t.Name + ' ' + t.Surname,
                'Assistant',
                5
            FROM Teachers t
            JOIN Assistants a ON a.TeacherId = t.Id

            ORDER BY SortOrder";

            ExecuteAndPrint(sql);
        }

        static void Query9()
        {
            const string sql = @"
            SELECT DISTINCT s.DayOfWeek
            FROM Schedules s
            JOIN LectureRooms lr ON lr.Id = s.LectureRoomId
            WHERE lr.Name IN ('A311', 'A104')";

            ExecuteAndPrint(sql);
        }

        static void ExecuteAndPrint(string sql)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionString);

                var rows = connection.Query(sql);

                Console.WriteLine();

                foreach (var row in rows)
                {
                    var dict = (IDictionary<string, object>)row;

                    foreach (var item in dict)
                    {
                        Console.Write($"{item.Key}: {item.Value}   ");
                    }

                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }

            Pause();
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
    
}
