using Gym.Application.Interfaces;

namespace Gym.Application.Services;

public class DashboardService(IDashboardRepository repository) : IDashboardService
{
    public Task<DashboardStats> GetStatsAsync() => repository.GetStatsAsync();
}
