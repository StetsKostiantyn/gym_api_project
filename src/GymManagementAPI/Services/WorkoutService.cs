using GymManagementAPI.Models;
using GymManagementAPI.Repositories;

namespace GymManagementAPI.Services;

public class WorkoutService : IWorkoutService
{
    private readonly IWorkoutRepository _workoutRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly ITrainerRepository _trainerRepository;

    public WorkoutService(
        IWorkoutRepository workoutRepository,
        IMemberRepository memberRepository,
        ITrainerRepository trainerRepository)
    {
        _workoutRepository = workoutRepository;
        _memberRepository = memberRepository;
        _trainerRepository = trainerRepository;
    }

    public Task<List<Workout>> GetAllWorkoutsAsync()
    {
        return _workoutRepository.GetAllAsync();
    }

    public async Task<Workout?> GetWorkoutByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Workout ID must be positive", nameof(id));

        return await _workoutRepository.GetByIdAsync(id);
    }

    public async Task<Workout> CreateWorkoutAsync(WorkoutCreateDto workoutDto)
    {
        // Перевірка існування члена
        var member = await _memberRepository.GetByIdAsync(workoutDto.MemberId);
        if (member == null)
            throw new InvalidOperationException($"Member with ID {workoutDto.MemberId} not found");

        if (!member.IsActive)
            throw new InvalidOperationException($"Member with ID {workoutDto.MemberId} is not active");

        // Перевірка існування тренера, якщо вказано
        if (workoutDto.TrainerId.HasValue)
        {
            var trainer = await _trainerRepository.GetByIdAsync(workoutDto.TrainerId.Value);
            if (trainer == null)
                throw new InvalidOperationException($"Trainer with ID {workoutDto.TrainerId} not found");
            if (!trainer.IsActive)
                throw new InvalidOperationException($"Trainer with ID {workoutDto.TrainerId} is not active");
        }

        // Перевірка дати (не можна створити тренування в минулому)
        if (workoutDto.WorkoutDate.Date < DateTime.Today)
            throw new ArgumentException("Cannot create workout in the past");

        // Валідація тривалості
        if (workoutDto.DurationMinutes < 15)
            throw new ArgumentException("Workout duration must be at least 15 minutes");
        if (workoutDto.DurationMinutes > 180)
            throw new ArgumentException("Workout duration cannot exceed 180 minutes");

        var workout = new Workout
        {
            MemberId = workoutDto.MemberId,
            TrainerId = workoutDto.TrainerId,
            WorkoutDate = workoutDto.WorkoutDate,
            StartTime = workoutDto.StartTime,
            DurationMinutes = workoutDto.DurationMinutes,
            WorkoutType = workoutDto.WorkoutType,
            Notes = workoutDto.Notes
        };

        return await _workoutRepository.CreateAsync(workout);
    }

    public async Task<Workout?> UpdateWorkoutAsync(int id, WorkoutUpdateDto workoutDto)
    {
        if (id <= 0)
            throw new ArgumentException("Workout ID must be positive", nameof(id));

        var existingWorkout = await _workoutRepository.GetByIdAsync(id);
        if (existingWorkout == null)
            return null;

        if (workoutDto.TrainerId.HasValue)
        {
            var trainer = await _trainerRepository.GetByIdAsync(workoutDto.TrainerId.Value);
            if (trainer == null)
                throw new InvalidOperationException($"Trainer with ID {workoutDto.TrainerId} not found");
            if (!trainer.IsActive)
                throw new InvalidOperationException($"Trainer with ID {workoutDto.TrainerId} is not active");
        }

        if (workoutDto.WorkoutDate.HasValue)
            existingWorkout.WorkoutDate = workoutDto.WorkoutDate.Value;
        if (!string.IsNullOrEmpty(workoutDto.StartTime))
            existingWorkout.StartTime = workoutDto.StartTime;
        if (workoutDto.DurationMinutes.HasValue)
        {
            if (workoutDto.DurationMinutes.Value < 15 || workoutDto.DurationMinutes.Value > 180)
                throw new ArgumentException("Workout duration must be between 15 and 180 minutes");
            existingWorkout.DurationMinutes = workoutDto.DurationMinutes.Value;
        }
        if (!string.IsNullOrEmpty(workoutDto.WorkoutType))
            existingWorkout.WorkoutType = workoutDto.WorkoutType;
        if (workoutDto.Notes != null)
            existingWorkout.Notes = workoutDto.Notes;
        if (workoutDto.TrainerId.HasValue)
            existingWorkout.TrainerId = workoutDto.TrainerId;

        return await _workoutRepository.UpdateAsync(id, existingWorkout);
    }

    public async Task<bool> DeleteWorkoutAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Workout ID must be positive", nameof(id));

        return await _workoutRepository.DeleteAsync(id);
    }

    public async Task<List<Workout>> GetMemberWorkoutsAsync(int memberId)
    {
        if (memberId <= 0)
            throw new ArgumentException("Member ID must be positive", nameof(memberId));

        return await _workoutRepository.GetByMemberIdAsync(memberId);
    }

    public async Task<List<Workout>> GetTrainerWorkoutsAsync(int trainerId)
    {
        if (trainerId <= 0)
            throw new ArgumentException("Trainer ID must be positive", nameof(trainerId));

        return await _workoutRepository.GetByTrainerIdAsync(trainerId);
    }
}

