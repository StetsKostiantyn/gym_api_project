using GymManagementAPI.Data;
using GymManagementAPI.Models;

namespace GymManagementAPI.Repositories;

public class TrainerRepository : ITrainerRepository
{
    private readonly JsonDataService _dataService;
    private const string FileName = "trainers.json";
    private List<Trainer> _trainers = new();
    private int _nextId = 1;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public TrainerRepository(JsonDataService dataService)
    {
        _dataService = dataService;
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            _trainers = await _dataService.LoadAsync<Trainer>(FileName);
            if (_trainers.Any())
            {
                _nextId = _trainers.Max(t => t.Id) + 1;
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
            await _dataService.SaveAsync(FileName, _trainers);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<List<Trainer>> GetAllAsync()
    {
        await LoadDataAsync();
        return _trainers.ToList();
    }

    public async Task<Trainer?> GetByIdAsync(int id)
    {
        await LoadDataAsync();
        return _trainers.FirstOrDefault(t => t.Id == id);
    }

    public async Task<Trainer?> GetByEmailAsync(string email)
    {
        await LoadDataAsync();
        return _trainers.FirstOrDefault(t => t.Email == email);
    }

    public async Task<Trainer> CreateAsync(Trainer trainer)
    {
        await LoadDataAsync();
        trainer.Id = _nextId++;
        _trainers.Add(trainer);
        await SaveDataAsync();
        return trainer;
    }

    public async Task<Trainer?> UpdateAsync(int id, Trainer trainer)
    {
        await LoadDataAsync();
        var existingTrainer = _trainers.FirstOrDefault(t => t.Id == id);
        if (existingTrainer == null)
            return null;

        existingTrainer.FirstName = trainer.FirstName;
        existingTrainer.LastName = trainer.LastName;
        existingTrainer.Email = trainer.Email;
        existingTrainer.Phone = trainer.Phone;
        existingTrainer.Specialization = trainer.Specialization;
        existingTrainer.ExperienceYears = trainer.ExperienceYears;
        existingTrainer.IsActive = trainer.IsActive;

        await SaveDataAsync();
        return existingTrainer;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await LoadDataAsync();
        var trainer = _trainers.FirstOrDefault(t => t.Id == id);
        if (trainer == null)
            return false;

        _trainers.Remove(trainer);
        await SaveDataAsync();
        return true;
    }

    public async Task<List<Trainer>> GetBySpecializationAsync(string specialization)
    {
        await LoadDataAsync();
        return _trainers
            .Where(t => t.Specialization.Equals(specialization, StringComparison.OrdinalIgnoreCase) && t.IsActive)
            .ToList();
    }
}
