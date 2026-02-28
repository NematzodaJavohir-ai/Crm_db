using System;

namespace Domain.Entities;

public class Student
{
  public int StudentId{get;set;}
  public string? Fullname{get;set;}
  public string? Email{get;set;}
  public string? Phone{get;set;}
  public DateTime EnrollmentDate{get;set;}

}
