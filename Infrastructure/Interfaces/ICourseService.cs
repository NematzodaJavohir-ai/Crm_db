using System;
using Domain.Entities;
using Domain.Models;

namespace Infrastructure.Interfaces;

public interface ICourseService
{
   void CreateCourse(Course course);
    void DeleteCourse(int id);
    Course? GetCourseById(int id);
    List<Course> GetCourses();
    void UpdateCourse(Course course);
    //------------------------------
    List<StudentsPerCourse> GetStudentsPerCourse();
    Course? GetMostPopularCourse();
    List<Course> GetLeastPopularCourses();
    List<Course> GetTopThreeCourses();
}
