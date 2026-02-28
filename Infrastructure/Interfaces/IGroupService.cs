using System;
using Domain.Entities;
using Domain.Models;

namespace Infrastructure.Interfaces;

public interface IGroupService
{
void CreateGroup(Group group);
    void DeleteGroup(int id);
    Group? GetGroupById(int id);
    List<Group> GetGroups();
    void UpdateGroup(Group group);
    List<StudentsPerGroup> GetStudentsPerGroup();
    List<Group> GetEmptyGroups();
}
