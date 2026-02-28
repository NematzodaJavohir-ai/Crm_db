using System;
using Dapper;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class StatisticsService : IStatisticsService
{
     private readonly DataContext dataContext = new();
    public List<DateTime> GetAllStartDates()
    {
        
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"select distinct startdate from groups";
        var startdateList=connection.Query<DateTime>(sql).ToList();
        return startdateList;
    }

    public int GetTotalCoursesCount()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"select count(*)from Courses ";
        var Coursescount=connection.ExecuteScalar<int>(sql);
        return Coursescount;
    }

    public int GetTotalGroupsCount()
    {
         using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"select count(*)from Groups ";
         var groupscount=connection.ExecuteScalar<int>(sql);
         return groupscount;
    }

    public int GetTotalMentorsCount()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"select count(*)from Mentors ";
         var mentorscnt=connection.ExecuteScalar<int>(sql);
         return mentorscnt;
    }

    public int GetTotalStudentsCount()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"select count(*)from Students";

         var studentcount=connection.ExecuteScalar<int>(sql);
         return studentcount;
    }
    public double GetCompletionRate()
{
    using var connection = dataContext.GetDbConnection();
    connection.Open();

    
    var totalSql = "SELECT COUNT(*) FROM Students";
    double total = connection.ExecuteScalar<int>(totalSql);

    if (total == 0) return 0;
    var Sqlcmd = "SELECT COUNT(*) FROM Students WHERE Status = 'Завершил'";
    double sql = connection.ExecuteScalar<int>(Sqlcmd);

    return (sql / total) * 100;
}
}
