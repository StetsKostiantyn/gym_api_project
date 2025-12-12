namespace GymManagementAPI.Models;

/// <summary>
/// Модель тренера
/// </summary>
public class Trainer
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
    public DateTime HireDate { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Модель для створення нового тренера
/// </summary>
public class TrainerCreateDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
}

/// <summary>
/// Модель для оновлення даних тренера
/// </summary>
public class TrainerUpdateDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Specialization { get; set; }
    public int? ExperienceYears { get; set; }
    public bool? IsActive { get; set; }
}

