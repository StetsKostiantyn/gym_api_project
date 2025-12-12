using GymManagementAPI.Models;

namespace GymManagementAPI.Services;

/// <summary>
/// Інтерфейс сервісу для роботи з членами залу
/// </summary>
public interface IMemberService
{
    Task<List<Member>> GetAllMembersAsync();
    Task<Member?> GetMemberByIdAsync(int id);
    Task<Member> CreateMemberAsync(MemberCreateDto memberDto);
    Task<Member?> UpdateMemberAsync(int id, MemberUpdateDto memberDto);
    Task<bool> DeleteMemberAsync(int id);
    Task<List<Member>> GetActiveMembersAsync();
    Task<Member?> DeactivateMemberAsync(int id);
}

