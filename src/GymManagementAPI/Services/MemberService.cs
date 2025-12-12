using GymManagementAPI.Models;
using GymManagementAPI.Repositories;

namespace GymManagementAPI.Services;

/// <summary>
/// Сервіс для управління членами залу з бізнес-логікою
/// </summary>
public class MemberService : IMemberService
{
    private readonly IMemberRepository _repository;
    private readonly string[] _validMembershipTypes = { "Basic", "Premium", "VIP" };

    public MemberService(IMemberRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Member>> GetAllMembersAsync()
    {
        return _repository.GetAllAsync();
    }

    public async Task<Member?> GetMemberByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Member ID must be positive", nameof(id));

        return await _repository.GetByIdAsync(id);
    }

    public async Task<Member> CreateMemberAsync(MemberCreateDto memberDto)
    {
        // Перевірка на унікальність email
        var existingMember = await _repository.GetByEmailAsync(memberDto.Email);
        if (existingMember != null)
            throw new InvalidOperationException($"Member with email {memberDto.Email} already exists");

        // Валідація типу членства
        if (!_validMembershipTypes.Contains(memberDto.MembershipType))
            throw new ArgumentException($"Invalid membership type. Must be one of: {string.Join(", ", _validMembershipTypes)}");

        var member = new Member
        {
            FirstName = memberDto.FirstName,
            LastName = memberDto.LastName,
            Email = memberDto.Email,
            Phone = memberDto.Phone,
            DateOfBirth = memberDto.DateOfBirth,
            MembershipType = memberDto.MembershipType,
            JoinDate = DateTime.Now,
            IsActive = true
        };

        return await _repository.CreateAsync(member);
    }

    public async Task<Member?> UpdateMemberAsync(int id, MemberUpdateDto memberDto)
    {
        if (id <= 0)
            throw new ArgumentException("Member ID must be positive", nameof(id));

        var existingMember = await _repository.GetByIdAsync(id);
        if (existingMember == null)
            return null;

        // Перевірка унікальності email, якщо він змінюється
        if (!string.IsNullOrEmpty(memberDto.Email) && memberDto.Email != existingMember.Email)
        {
            var emailExists = await _repository.GetByEmailAsync(memberDto.Email);
            if (emailExists != null)
                throw new InvalidOperationException($"Member with email {memberDto.Email} already exists");
        }

        // Оновлення полів
        if (!string.IsNullOrEmpty(memberDto.FirstName))
            existingMember.FirstName = memberDto.FirstName;
        if (!string.IsNullOrEmpty(memberDto.LastName))
            existingMember.LastName = memberDto.LastName;
        if (!string.IsNullOrEmpty(memberDto.Email))
            existingMember.Email = memberDto.Email;
        if (!string.IsNullOrEmpty(memberDto.Phone))
            existingMember.Phone = memberDto.Phone;
        if (!string.IsNullOrEmpty(memberDto.MembershipType))
        {
            if (!_validMembershipTypes.Contains(memberDto.MembershipType))
                throw new ArgumentException($"Invalid membership type. Must be one of: {string.Join(", ", _validMembershipTypes)}");
            existingMember.MembershipType = memberDto.MembershipType;
        }
        if (memberDto.IsActive.HasValue)
            existingMember.IsActive = memberDto.IsActive.Value;

        return await _repository.UpdateAsync(id, existingMember);
    }

    public async Task<bool> DeleteMemberAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Member ID must be positive", nameof(id));

        return await _repository.DeleteAsync(id);
    }

    public Task<List<Member>> GetActiveMembersAsync()
    {
        return _repository.GetActiveMembersAsync();
    }

    public async Task<Member?> DeactivateMemberAsync(int id)
    {
        var updateDto = new MemberUpdateDto { IsActive = false };
        return await UpdateMemberAsync(id, updateDto);
    }
}

