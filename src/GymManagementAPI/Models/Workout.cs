namespace GymManagementAPI.Models;

/// <summary>
/// Модель тренування
/// </summary>
public class Workout
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public int? TrainerId { get; set; }
    public DateTime WorkoutDate { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string WorkoutType { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Модель для створення нового тренування
/// </summary>
public class WorkoutCreateDto
{
    public int MemberId { get; set; }
    public int? TrainerId { get; set; }
    public DateTime WorkoutDate { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string WorkoutType { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

/// <summary>
/// Модель для оновлення тренування
/// </summary>
public class WorkoutUpdateDto
{
    public int? TrainerId { get; set; }
    public DateTime? WorkoutDate { get; set; }
    public string? StartTime { get; set; }
    public int? DurationMinutes { get; set; }
    public string? WorkoutType { get; set; }
    public string? Notes { get; set; }
}

