using GymManagementAPI.Data;
using GymManagementAPI.Models;

namespace GymManagementAPI.Repositories;

public class WorkoutRepository : IWorkoutRepository
{
    private readonly JsonDataService _dataService;
    private const string FileName = "workouts.json";
    private List<Workout> _workouts = new();
    private int _nextId = 1;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public WorkoutRepository(JsonDataService dataService)
    {
        _dataService = dataService;
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            _workouts = await _dataService.LoadAsync<Workout>(FileName);
            if (_workouts.Any())
            {
                _nextId = _workouts.Max(w => w.Id) + 1;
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
            await _dataService.SaveAsync(FileName, _workouts);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<List<Workout>> GetAllAsync()
    {
        await LoadDataAsync();
        return _workouts.ToList();
    }

    public async Task<Workout?> GetByIdAsync(int id)
    {
        await LoadDataAsync();
        return _workouts.FirstOrDefault(w => w.Id == id);
    }

    public async Task<List<Workout>> GetByMemberIdAsync(int memberId)
    {
        await LoadDataAsync();
        return _workouts.Where(w => w.MemberId == memberId).ToList();
    }

    public async Task<List<Workout>> GetByTrainerIdAsync(int trainerId)
    {
        await LoadDataAsync();
        return _workouts.Where(w => w.TrainerId == trainerId).ToList();
    }

    public async Task<Workout> CreateAsync(Workout workout)
    {
        await LoadDataAsync();
        workout.Id = _nextId++;
        workout.CreatedAt = DateTime.Now;
        _workouts.Add(workout);
        await SaveDataAsync();
        return workout;
    }

    public async Task<Workout?> UpdateAsync(int id, Workout workout)
    {
        await LoadDataAsync();
        var existingWorkout = _workouts.FirstOrDefault(w => w.Id == id);
        if (existingWorkout == null)
            return null;

        if (workout.TrainerId.HasValue)
            existingWorkout.TrainerId = workout.TrainerId;
        existingWorkout.WorkoutDate = workout.WorkoutDate;
        existingWorkout.StartTime = workout.StartTime;
        existingWorkout.DurationMinutes = workout.DurationMinutes;
        existingWorkout.WorkoutType = workout.WorkoutType;
        existingWorkout.Notes = workout.Notes;

        await SaveDataAsync();
        return existingWorkout;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await LoadDataAsync();
        var workout = _workouts.FirstOrDefault(w => w.Id == id);
        if (workout == null)
            return false;

        _workouts.Remove(workout);
        await SaveDataAsync();
        return true;
    }
}

