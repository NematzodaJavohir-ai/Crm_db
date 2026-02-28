using System;
using Domain.Entities;
using Domain.Models;

namespace Infrastructure.Interfaces;

public interface IStudentGroupService
{
   void AddStudentToGroup(StudentGroup item);
    void RemoveStudentFromGroup(int id);
    StudentGroup? GetById(int id);
    List<StudentGroup> GetAll();
    void UpdateStatus(StudentGroup item);

    
}
