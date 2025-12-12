using GymManagementAPI.Data;
using GymManagementAPI.Models;

namespace GymManagementAPI.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly JsonDataService _dataService;
    private const string FileName = "members.json";
    private List<Member> _members = new();
    private int _nextId = 1;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public MemberRepository(JsonDataService dataService)
    {
        _dataService = dataService;
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            _members = await _dataService.LoadAsync<Member>(FileName);
            if (_members.Any())
            {
                _nextId = _members.Max(m => m.Id) + 1;
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private async Task SaveDataAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            await _dataService.SaveAsync(FileName, _members);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<List<Member>> GetAllAsync()
    {
        await LoadDataAsync();
        return _members.ToList();
    }

    public async Task<Member?> GetByIdAsync(int id)
    {
        await LoadDataAsync();
        return _members.FirstOrDefault(m => m.Id == id);
    }

    public async Task<Member?> GetByEmailAsync(string email)
    {
        await LoadDataAsync();
        return _members.FirstOrDefault(m => m.Email == email);
    }

    public async Task<Member> CreateAsync(Member member)
    {
        await LoadDataAsync();
        member.Id = _nextId++;
        _members.Add(member);
        await SaveDataAsync();
        return member;
    }

    public async Task<Member?> UpdateAsync(int id, Member member)
    {
        await LoadDataAsync();
        var existingMember = _members.FirstOrDefault(m => m.Id == id);
        if (existingMember == null)
            return null;

        existingMember.FirstName = member.FirstName;
        existingMember.LastName = member.LastName;
        existingMember.Email = member.Email;
        existingMember.Phone = member.Phone;
        existingMember.DateOfBirth = member.DateOfBirth;
        existingMember.MembershipType = member.MembershipType;
        existingMember.IsActive = member.IsActive;

        await SaveDataAsync();
        return existingMember;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await LoadDataAsync();
        var member = _members.FirstOrDefault(m => m.Id == id);
        if (member == null)
            return false;

        _members.Remove(member);
        await SaveDataAsync();
        return true;
    }

    public async Task<List<Member>> GetActiveMembersAsync()
    {
        await LoadDataAsync();
        return _members.Where(m => m.IsActive).ToList();
    }
}

