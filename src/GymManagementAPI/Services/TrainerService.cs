using GymManagementAPI.Models;
using GymManagementAPI.Repositories;

namespace GymManagementAPI.Services;

public class TrainerService : ITrainerService
{
    private readonly ITrainerRepository _repository;

    public TrainerService(ITrainerRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Trainer>> GetAllTrainersAsync()
    {
        return _repository.GetAllAsync();
    }

    public async Task<Trainer?> GetTrainerByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Trainer ID must be positive", nameof(id));

        return await _repository.GetByIdAsync(id);
    }

    public async Task<Trainer> CreateTrainerAsync(TrainerCreateDto trainerDto)
    {
        // Перевірка на унікальність email
        var existingTrainer = await _repository.GetByEmailAsync(trainerDto.Email);
        if (existingTrainer != null)
            throw new InvalidOperationException($"Trainer with email {trainerDto.Email} already exists");

        // Валідація досвіду
        if (trainerDto.ExperienceYears < 0)
            throw new ArgumentException("Experience years cannot be negative");
        if (trainerDto.ExperienceYears > 50)
            throw new ArgumentException("Experience years cannot exceed 50");

        var trainer = new Trainer
        {
            FirstName = trainerDto.FirstName,
            LastName = trainerDto.LastName,
            Email = trainerDto.Email,
            Phone = trainerDto.Phone,
            Specialization = trainerDto.Specialization,
            ExperienceYears = trainerDto.ExperienceYears,
            HireDate = DateTime.Now,
            IsActive = true
        };

        return await _repository.CreateAsync(trainer);
    }

    public async Task<Trainer?> UpdateTrainerAsync(int id, TrainerUpdateDto trainerDto)
    {
        if (id <= 0)
            throw new ArgumentException("Trainer ID must be positive", nameof(id));

        var existingTrainer = await _repository.GetByIdAsync(id);
        if (existingTrainer == null)
            return null;

        if (!string.IsNullOrEmpty(trainerDto.Email) && trainerDto.Email != existingTrainer.Email)
        {
            var emailExists = await _repository.GetByEmailAsync(trainerDto.Email);
            if (emailExists != null)
                throw new InvalidOperationException($"Trainer with email {trainerDto.Email} already exists");
        }

        if (!string.IsNullOrEmpty(trainerDto.FirstName))
            existingTrainer.FirstName = trainerDto.FirstName;
        if (!string.IsNullOrEmpty(trainerDto.LastName))
            existingTrainer.LastName = trainerDto.LastName;
        if (!string.IsNullOrEmpty(trainerDto.Email))
            existingTrainer.Email = trainerDto.Email;
        if (!string.IsNullOrEmpty(trainerDto.Phone))
            existingTrainer.Phone = trainerDto.Phone;
        if (!string.IsNullOrEmpty(trainerDto.Specialization))
            existingTrainer.Specialization = trainerDto.Specialization;
        if (trainerDto.ExperienceYears.HasValue)
        {
            if (trainerDto.ExperienceYears.Value < 0 || trainerDto.ExperienceYears.Value > 50)
                throw new ArgumentException("Experience years must be between 0 and 50");
            existingTrainer.ExperienceYears = trainerDto.ExperienceYears.Value;
        }
        if (trainerDto.IsActive.HasValue)
            existingTrainer.IsActive = trainerDto.IsActive.Value;

        return await _repository.UpdateAsync(id, existingTrainer);
    }

    public async Task<bool> DeleteTrainerAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Trainer ID must be positive", nameof(id));

        return await _repository.DeleteAsync(id);
    }

    public async Task<List<Trainer>> GetTrainersBySpecializationAsync(string specialization)
    {
        if (string.IsNullOrWhiteSpace(specialization))
            throw new ArgumentException("Specialization cannot be empty", nameof(specialization));

        return await _repository.GetBySpecializationAsync(specialization);
    }

    public async Task<Trainer?> DeactivateTrainerAsync(int id)
    {
        var updateDto = new TrainerUpdateDto { IsActive = false };
        return await UpdateTrainerAsync(id, updateDto);
    }
}

