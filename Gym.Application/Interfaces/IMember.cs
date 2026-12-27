using Gym.Domain.Entities;
using Gym.Domain.Enums;

namespace Gym.Application.Interfaces;

public record MemberProfile(PersonDetails Details, string? PhotoPath);

public interface IMemberRepository
{
    Task<List<Member>> ListAsync();
    Task<Member?> GetAsync(int id);
    void Add(Member member);
    void Remove(Member member);
    Task SaveAsync();
}

public interface IMemberService
{
    Task<Result> SetPhotoAsync(int id, string? path);
    Task<List<Member>> ListAsync();
    Task<Member?> GetAsync(int id);
    Task<Result> CreateAsync(PersonInput input);
    Task<Result> UpdateAsync(int id, PersonInput input);
    Task<Result> SaveProfileAsync(int id, string name, string phone, MemberProfile profile);
    Task<Result> DeleteAsync(int id);
    Task<Result> SetActiveAsync(int id, bool active);
}
