namespace Gym.Application.Interfaces;

public record UpcomingSession(string Name, DateTime Start, string Trainer, int Booked, int Capacity);
public record RecentMember(int Id, string Name, DateOnly JoinDate, bool Active);
public record MonthCount(DateTime Month, int Count);

public record DashboardStats(int Members, int ActiveMemberships, int Trainers, int InactiveTrainers, int TodaySessions,
    List<UpcomingSession> Upcoming, List<RecentMember> Recent, List<MonthCount> Growth);

public interface IDashboardRepository { Task<DashboardStats> GetStatsAsync(); }
public interface IDashboardService { Task<DashboardStats> GetStatsAsync(); }
