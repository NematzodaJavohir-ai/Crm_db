using System;
using Domain.Entities;
using Domain.Models;

namespace Infrastructure.Interfaces;

public interface IStudentService
{
  void CreateStudent(Student student);
  List<Student> GetStudents();
  Student? GetStudentById(int id);
  void DeleteStudent(int Id);
  void UpdateStudent(Student student);
  
  List<StudentwithGroupName> GetStudentsWithGroups();
    List<Student> GetStudentsWithoutGroups();
    List<Student> GetDroppedOutStudents();
    List<Student> GetGraduatedStudents();
}
