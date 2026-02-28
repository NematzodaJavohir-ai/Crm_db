using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IMentorService
{
  void CreateMentor(Mentor mentor);
    void DeleteMentor(int id);
    Mentor? GetMentorById(int id);
    List<Mentor> GetMentors();
    void UpdateMentor(Mentor mentor);
     Mentor? GetMentorWithMostStudents();
     List<Mentor> GetMentorsWithMultipleCourses();
}
