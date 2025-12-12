using GymManagementAPI.Models;

namespace GymManagementAPI.Services;

public interface ITrainerService
{
    Task<List<Trainer>> GetAllTrainersAsync();
    Task<Trainer?> GetTrainerByIdAsync(int id);
    Task<Trainer> CreateTrainerAsync(TrainerCreateDto trainerDto);
    Task<Trainer?> UpdateTrainerAsync(int id, TrainerUpdateDto trainerDto);
    Task<bool> DeleteTrainerAsync(int id);
    Task<List<Trainer>> GetTrainersBySpecializationAsync(string specialization);
    Task<Trainer?> DeactivateTrainerAsync(int id);
}

