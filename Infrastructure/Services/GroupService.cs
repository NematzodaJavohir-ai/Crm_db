using System;
using Dapper;
using Domain.Models;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class GroupService:IGroupService
{
private readonly DataContext dataContext = new();

    public void CreateGroup(Group group)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"INSERT INTO Groups (GroupName, CourseId, MentorId, StartDate, EndDate) 
                    VALUES (@GroupName, @CourseId, @MentorId, @StartDate, @EndDate)";

        var res = connection.Execute(sql, group);

        if (res > 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("╔══════════════════════╗");
            Console.WriteLine("║    GROUP CREATED!    ║");
            Console.WriteLine("╚══════════════════════╝");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("Error creating group.");
        }
    }

    public void DeleteGroup(int id)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"DELETE FROM Groups WHERE GroupId = @id";
        
        var res = connection.Execute(sql, new { id });
        
        if (res > 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("╔══════════════════════╗");
            Console.WriteLine("║    GROUP DELETED!    ║");
            Console.WriteLine("╚══════════════════════╝");
            Console.ResetColor();
        }
    }

    public Group? GetGroupById(int id)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"SELECT GroupId, GroupName, CourseId, MentorId, StartDate, EndDate FROM Groups WHERE GroupId = @id";
        
        return connection.QueryFirstOrDefault<Group>(sql, new { id });
    }

    public List<Group> GetGroups()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"SELECT GroupId, GroupName, CourseId, MentorId, StartDate, EndDate FROM Groups";

        return connection.Query<Group>(sql).ToList();
    }

    public void UpdateGroup(Group group)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"UPDATE Groups SET 
                    GroupName = @GroupName, 
                    CourseId = @CourseId, 
                    MentorId = @MentorId, 
                    StartDate = @StartDate, 
                    EndDate = @EndDate 
                    WHERE GroupId = @GroupId";

        var res = connection.Execute(sql, group);
        
        if (res > 0)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("╔══════════════════════╗");
            Console.WriteLine("║    GROUP UPDATED!    ║");
            Console.WriteLine("╚══════════════════════╝");
            Console.ResetColor();
        }
    }

  public List<StudentsPerGroup> GetStudentsPerGroup()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
          var sql= @"select g.groupname,count(st.studentId)as count
                   from studentgroups as st
                   join groups as g On g.groupid=st.groupid
                   group by g.groupname";

                   return connection.Query<StudentsPerGroup>(sql).ToList();
    }
  public List<Group> GetEmptyGroups()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
         var sql= @"select g.groupid, g.groupname,g.courseid,g.mentorid,g.StartDate,g.enddate ,count(st.studentId)
        from groups as g
        left join studentgroups as st On g.groupid=st.groupid
        group by g.groupid, g.groupname, g.courseid, g.mentorid, g.StartDate, g.enddate
        Having count(st.studentId)=0";

                  return connection.Query<Group>(sql).ToList();
    }
}

