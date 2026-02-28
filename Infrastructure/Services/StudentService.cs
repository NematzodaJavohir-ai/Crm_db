using System;
using Dapper;
using Domain.Entities;
using Domain.Models;
using Infrastructure.Context;
using Infrastructure.Interfaces;
namespace Infrastructure.Services;

public class StudentService : IStudentService
{
    private readonly DataContext dataContext = new();
    public void CreateStudent(Student student)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"Insert into students(fullname,email,phone,EnrollmentDate)
        values(@fullname,@email,@phone,@EnrollmentDate)";

        var res = connection.Execute(sql, student);

        if (res > 0)
        {
            Console.WriteLine("╔══════════════════════╗");
            Console.WriteLine("║   STUDENT CREATED!   ║");
            Console.WriteLine("╚══════════════════════╝");
        }
        else
        {
            Console.WriteLine("Something is wrong try one more time !");
        }
    }

    public void DeleteStudent(int Id)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"delete from students where studentid=@id";
        var res = connection.Execute(sql, new { Id });
    }

    public Student? GetStudentById(int id)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"select fullname,email,phone,EnrollmentDate from students where id =@id";
        var Student = connection.QueryFirst(sql, new { id });
        return Student;
    }

    public List<Student> GetStudents()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"select fullname,email,phone,EnrollmentDate from students";
        var Students = connection.Query<Student>(sql).ToList();
        return Students;
    }

    public void UpdateStudent(Student student)
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"update students set 
        fullname=@fullname,email=@email,phone=@phone,EnrollmentDate=@EnrollmentDate where id = @id";
        var res = connection.Execute(sql, student);
        if (res > 0)
        {
            Console.WriteLine("╔══════════════════════╗");
            Console.WriteLine("║   STUDENT Updated!   ║");
            Console.WriteLine("╚══════════════════════╝");
        }
        else
        {
            Console.WriteLine("Something is wrong try one more time !");
        }

    }

    public List<StudentwithGroupName> GetStudentsWithGroups()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"select s.StudentId,s.FullName,g.GroupName
                    from StudentGroups
                    join groups as g on g.GroupId=StudentGroups.GroupId
                    join students as s on s.StudentId=StudentGroups.StudentId";

        return connection.Query<StudentwithGroupName>(sql).ToList();

    }
    public List<Student> GetStudentsWithoutGroups()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"select s.studentId ,s.FullName,s.email,s.phone,s.EnrollmentDate
        from students as s where 
        StudentId  not in(
        select studentid from studentgroups)";
        return connection.Query<Student>(sql).ToList();

    }
    public List<Student> GetDroppedOutStudents()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"select studentid, fullname, email,phone,EnrollmentDate from Students
                    where studentid in(
                    select studentid from studentgroups
                    where status ='Отчислен'
                    )";
        return connection.Query<Student>(sql).ToList();

    }
    public List<Student> GetGraduatedStudents()
    {
        using var connection = dataContext.GetDbConnection();
        connection.Open();
        var sql = @"select studentid, fullname, email,phone,EnrollmentDate from Students
                    where studentid in(
                    select studentid from studentgroups
                    where status ='Завершил')";
        return connection.Query<Student>(sql).ToList();

    }
}
