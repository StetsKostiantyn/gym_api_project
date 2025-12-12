namespace GymManagementAPI.Models;

/// <summary>
/// Модель члена спортивного залу
/// </summary>
public class Member
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string MembershipType { get; set; } = string.Empty;
    public DateTime JoinDate { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Модель для створення нового члена
/// </summary>
public class MemberCreateDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string MembershipType { get; set; } = string.Empty;
}

/// <summary>
/// Модель для оновлення даних члена
/// </summary>
public class MemberUpdateDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? MembershipType { get; set; }
    public bool? IsActive { get; set; }
}

