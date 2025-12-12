using GymManagementAPI.Models;

namespace GymManagementAPI.Repositories;

/// <summary>
/// Інтерфейс репозиторію для роботи з членами залу
/// </summary>
public interface IMemberRepository
{
    Task<List<Member>> GetAllAsync();
    Task<Member?> GetByIdAsync(int id);
    Task<Member?> GetByEmailAsync(string email);
    Task<Member> CreateAsync(Member member);
    Task<Member?> UpdateAsync(int id, Member member);
    Task<bool> DeleteAsync(int id);
    Task<List<Member>> GetActiveMembersAsync();
}

