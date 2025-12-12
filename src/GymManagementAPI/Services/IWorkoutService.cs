using GymManagementAPI.Models;

namespace GymManagementAPI.Services;

public interface IWorkoutService
{
    Task<List<Workout>> GetAllWorkoutsAsync();
    Task<Workout?> GetWorkoutByIdAsync(int id);
    Task<Workout> CreateWorkoutAsync(WorkoutCreateDto workoutDto);
    Task<Workout?> UpdateWorkoutAsync(int id, WorkoutUpdateDto workoutDto);
    Task<bool> DeleteWorkoutAsync(int id);
    Task<List<Workout>> GetMemberWorkoutsAsync(int memberId);
    Task<List<Workout>> GetTrainerWorkoutsAsync(int trainerId);
}

