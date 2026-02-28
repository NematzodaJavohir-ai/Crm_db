using System;
using Dapper;
using Domain.Entities;
using Domain.Models;
using Infrastructure.Context;
using Infrastructure.Interfaces;
namespace Infrastructure.Services;
public class CourseService:ICourseService
{
   private readonly DataContext dataContext = new();

    public void CreateCourse(Course course)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"INSERT INTO Courses (Title, Description, DurationWeeks) 
                    VALUES (@Title, @Description, @DurationWeeks)";

        var res = connection.Execute(sql, course);

        if (res > 0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("╔══════════════════════╗");
            Console.WriteLine("║    COURSE CREATED!   ║");
            Console.WriteLine("╚══════════════════════╝");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("Something is wrong, try one more time!");
        }
    }

    public void DeleteCourse(int id)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"DELETE FROM Courses WHERE CourseId = @id";
        
        var res = connection.Execute(sql, new { id });
        
        if (res > 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("╔══════════════════════╗");
            Console.WriteLine("║    COURSE DELETED!   ║");
            Console.WriteLine("╚══════════════════════╝");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("Course not found or something went wrong!");
        }
    }

    public Course? GetCourseById(int id)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"SELECT CourseId, Title, Description, DurationWeeks FROM Courses WHERE CourseId = @id";
        
        return connection.QueryFirstOrDefault<Course>(sql, new { id });
    }

    public List<Course> GetCourses()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"SELECT CourseId, Title, Description, DurationWeeks FROM Courses";

        return connection.Query<Course>(sql).ToList();
    }

    public void UpdateCourse(Course course)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"UPDATE Courses SET 
                    Title = @Title, 
                    Description = @Description, 
                    DurationWeeks = @DurationWeeks 
                    WHERE CourseId = @CourseId";

        var res = connection.Execute(sql, course);
        
        if (res > 0)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════╗");
            Console.WriteLine("║    COURSE UPDATED!   ║");
            Console.WriteLine("╚══════════════════════╝");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("Update failed. Check if CourseId is correct!");
        }
    }
    public List<StudentsPerCourse> GetStudentsPerCourse()
    {
         using var connection = dataContext.GetDbConnection();
        connection.Open();
          var sql=@"select c.title, count(sg.studentid) as TotalStudents
           from courses as c
           join groups as g on c.courseid = g.courseid
           join studentgroups as sg on g.groupid = sg.groupid
           group by c.title";
           return connection.Query<StudentsPerCourse>(sql).ToList();
    }
    public Course? GetMostPopularCourse()
    {
         using var connection = dataContext.GetDbConnection();
        connection.Open();
         var sql = @"SELECT c.CourseId, c.Title, c.Description, c.DurationWeeks
                FROM Courses AS c
                JOIN Groups AS g ON c.CourseId = g.CourseId
                JOIN StudentGroups AS sg ON g.GroupId = sg.GroupId
                GROUP BY c.CourseId, c.Title, c.Description, c.DurationWeeks
                ORDER BY COUNT(sg.StudentId) DESC
                LIMIT 1";
           return connection.QueryFirstOrDefault<Course>(sql);
    }
    public List<Course> GetLeastPopularCourses()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql  = @" SELECT c.CourseId, c.Title, c.Description, c.DurationWeeks
                FROM Courses AS c
                JOIN Groups AS g ON c.CourseId = g.CourseId
                JOIN StudentGroups AS sg ON g.GroupId = sg.GroupId
                GROUP BY c.CourseId, c.Title, c.Description, c.DurationWeeks
                ORDER BY COUNT(sg.StudentId) asc
                LIMIT 3";

                return connection.Query<Course>(sql).ToList();
    }
    public List<Course> GetTopThreeCourses()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql  = @" SELECT c.CourseId, c.Title, c.Description, c.DurationWeeks
                FROM Courses AS c
                JOIN Groups AS g ON c.CourseId = g.CourseId
                JOIN StudentGroups AS sg ON g.GroupId = sg.GroupId
                GROUP BY c.CourseId, c.Title, c.Description, c.DurationWeeks
                ORDER BY COUNT(sg.StudentId) desc
                LIMIT 3";
                return connection.Query<Course>(sql).ToList();
    }



}
