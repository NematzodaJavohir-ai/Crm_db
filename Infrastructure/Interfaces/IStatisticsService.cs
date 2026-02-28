using System;

namespace Infrastructure.Interfaces;

public interface IStatisticsService
{
   int GetTotalStudentsCount();
   int GetTotalGroupsCount();
   int GetTotalCoursesCount();
   int GetTotalMentorsCount();
   List<DateTime>GetAllStartDates();
   double GetCompletionRate();
}
