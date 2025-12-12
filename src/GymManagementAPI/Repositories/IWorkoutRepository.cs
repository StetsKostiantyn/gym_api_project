using GymManagementAPI.Models;

namespace GymManagementAPI.Repositories;

public interface IWorkoutRepository
{
    Task<List<Workout>> GetAllAsync();
    Task<Workout?> GetByIdAsync(int id);
    Task<List<Workout>> GetByMemberIdAsync(int memberId);
    Task<List<Workout>> GetByTrainerIdAsync(int trainerId);
    Task<Workout> CreateAsync(Workout workout);
    Task<Workout?> UpdateAsync(int id, Workout workout);
    Task<bool> DeleteAsync(int id);
}

