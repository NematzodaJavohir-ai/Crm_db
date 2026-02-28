using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;
namespace Infrastructure.Services;

public class StudentGroupService:IStudentGroupService
{
  private readonly DataContext dataContext = new();

    public void AddStudentToGroup(StudentGroup item)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"INSERT INTO StudentGroups (StudentId, GroupId, Status) 
                    VALUES (@StudentId, @GroupId, @Status)";

        var res = connection.Execute(sql, item);

        if (res > 0)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("╔══════════════════════════╗");
            Console.WriteLine("║  STUDENT ADDED TO GROUP  ║");
            Console.WriteLine("╚══════════════════════════╝");
            Console.ResetColor();
        }
    }

    public void RemoveStudentFromGroup(int id)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"DELETE FROM StudentGroups WHERE StudentGroupId = @id";
        var res = connection.Execute(sql, new { id });
        
        if (res > 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("╔══════════════════════════╗");
            Console.WriteLine("║   REMOVED FROM GROUP!    ║");
            Console.WriteLine("╚══════════════════════════╝");
            Console.ResetColor();
        }
    }

    public List<StudentGroup> GetAll()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = "SELECT * FROM StudentGroups";
        return connection.Query<StudentGroup>(sql).ToList();
    }

    public StudentGroup? GetById(int id)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = "SELECT * FROM StudentGroups WHERE StudentGroupId = @id";
        return connection.QueryFirstOrDefault<StudentGroup>(sql, new { id });
    }

    public void UpdateStatus(StudentGroup item)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"UPDATE StudentGroups SET 
                    Status = @Status 
                    WHERE StudentGroupId = @StudentGroupId";

        var res = connection.Execute(sql, item);
        
        if (res > 0)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════╗");
            Console.WriteLine("║      STATUS UPDATED!     ║");
            Console.WriteLine("╚══════════════════════════╝");
            Console.ResetColor();
        }
    }
}
