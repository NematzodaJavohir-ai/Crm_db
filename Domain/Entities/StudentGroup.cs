using System;

namespace Domain.Entities;

public class StudentGroup
{
 public int StudentGroupId{get;set;}
  public int StudentId{get;set;}
  public int  GroupId{get;set;}
  public string? Status{get;set;}

}