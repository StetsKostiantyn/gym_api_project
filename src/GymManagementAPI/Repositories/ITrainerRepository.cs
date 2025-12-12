using GymManagementAPI.Models;

namespace GymManagementAPI.Repositories;

public interface ITrainerRepository
{
    Task<List<Trainer>> GetAllAsync();
    Task<Trainer?> GetByIdAsync(int id);
    Task<Trainer?> GetByEmailAsync(string email);
    Task<Trainer> CreateAsync(Trainer trainer);
    Task<Trainer?> UpdateAsync(int id, Trainer trainer);
    Task<bool> DeleteAsync(int id);
    Task<List<Trainer>> GetBySpecializationAsync(string specialization);
}

