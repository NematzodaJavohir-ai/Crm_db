using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class MentorService:IMentorService
{
  private readonly DataContext dataContext = new();

    public void CreateMentor(Mentor mentor)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"INSERT INTO Mentors (FullName, Email, Phone, Specialization) 
                    VALUES (@FullName, @Email, @Phone, @Specialization)";

        var res = connection.Execute(sql, mentor);

        if (res > 0)
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("╔══════════════════════╗");
            Console.WriteLine("║    MENTOR CREATED!   ║");
            Console.WriteLine("╚══════════════════════╝");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("Error: Mentor was not created.");
        }
    }

    public void DeleteMentor(int id)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"DELETE FROM Mentors WHERE MentorId = @id";
        
        var res = connection.Execute(sql, new { id });
        
        if (res > 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("╔══════════════════════╗");
            Console.WriteLine("║    MENTOR DELETED!   ║");
            Console.WriteLine("╚══════════════════════╝");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("Mentor not found.");
        }
    }

    public Mentor? GetMentorById(int id)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"SELECT MentorId, FullName, Email, Phone, Specialization FROM Mentors WHERE MentorId = @id";
        
        return connection.QueryFirstOrDefault<Mentor>(sql, new { id });
    }

    public List<Mentor> GetMentors()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"SELECT MentorId, FullName, Email, Phone, Specialization FROM Mentors";

        return connection.Query<Mentor>(sql).ToList();
    }

    public void UpdateMentor(Mentor mentor)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"UPDATE Mentors SET 
                    FullName = @FullName, 
                    Email = @Email, 
                    Phone = @Phone, 
                    Specialization = @Specialization 
                    WHERE MentorId = @MentorId";

        var res = connection.Execute(sql, mentor);
        
        if (res > 0)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("╔══════════════════════╗");
            Console.WriteLine("║    MENTOR UPDATED!   ║");
            Console.WriteLine("╚══════════════════════╝");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("Update failed. Check MentorId.");
        }
    }
    public Mentor? GetMentorWithMostStudents()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"select m.mentorid, m.fullname, m.email, m.phone, m.Specialization
                from mentors as m
                join groups as g On g.mentorid = m.mentorid
                join studentgroups as st on st.groupid = g.groupid
                group by m.mentorid, m.fullname, m.email, m.phone, m.Specialization
                order by count(st.studentid) desc 
                limit 1";

                return connection.QueryFirstOrDefault(sql);
    }
     public List<Mentor> GetMentorsWithMultipleCourses()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"SELECT m.MentorId, m.Fullname, m.Email, m.Specialization
                FROM Mentors AS m
                JOIN Groups AS g ON m.MentorId = g.MentorId
                GROUP BY m.MentorId, m.Fullname, m.Email, m.Specialization
                HAVING COUNT(DISTINCT g.CourseId) > 1";
     
             return connection.Query<Mentor>(sql).ToList();
    }
}
