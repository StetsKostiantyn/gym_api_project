using Xunit;
using Moq;
using GymManagementAPI.Models;
using GymManagementAPI.Repositories;
using GymManagementAPI.Services;

namespace GymManagementAPI.Tests.Services;

/// <summary>
/// Модульні тести для WorkoutService
/// Використовуються принципи AAA (Arrange-Act-Assert) та мок-об'єкти
/// </summary>
public class WorkoutServiceTests
{
    private readonly Mock<IWorkoutRepository> _mockWorkoutRepository;
    private readonly Mock<IMemberRepository> _mockMemberRepository;
    private readonly Mock<ITrainerRepository> _mockTrainerRepository;
    private readonly WorkoutService _service;

    public WorkoutServiceTests()
    {
        _mockWorkoutRepository = new Mock<IWorkoutRepository>();
        _mockMemberRepository = new Mock<IMemberRepository>();
        _mockTrainerRepository = new Mock<ITrainerRepository>();
        _service = new WorkoutService(
            _mockWorkoutRepository.Object,
            _mockMemberRepository.Object,
            _mockTrainerRepository.Object);
    }

    [Fact]
    public async Task CreateWorkoutAsync_Success_ReturnsCreatedWorkout()
    {
        // Arrange
        var workoutDto = new WorkoutCreateDto
        {
            MemberId = 1,
            TrainerId = 1,
            WorkoutDate = DateTime.Today,
            StartTime = "10:00",
            DurationMinutes = 60,
            WorkoutType = "Силове тренування"
        };

        var member = new Member
        {
            Id = 1,
            IsActive = true
        };

        var trainer = new Trainer
        {
            Id = 1,
            IsActive = true
        };

        var createdWorkout = new Workout
        {
            Id = 1,
            MemberId = workoutDto.MemberId,
            TrainerId = workoutDto.TrainerId,
            WorkoutDate = workoutDto.WorkoutDate,
            StartTime = workoutDto.StartTime,
            DurationMinutes = workoutDto.DurationMinutes,
            WorkoutType = workoutDto.WorkoutType
        };

        _mockMemberRepository.Setup(r => r.GetByIdAsync(workoutDto.MemberId))
            .ReturnsAsync(member);
        _mockTrainerRepository.Setup(r => r.GetByIdAsync(workoutDto.TrainerId!.Value))
            .ReturnsAsync(trainer);
        _mockWorkoutRepository.Setup(r => r.CreateAsync(It.IsAny<Workout>()))
            .ReturnsAsync(createdWorkout);

        // Act
        var result = await _service.CreateWorkoutAsync(workoutDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(workoutDto.MemberId, result.MemberId);
        _mockMemberRepository.Verify(r => r.GetByIdAsync(workoutDto.MemberId), Times.Once);
        _mockTrainerRepository.Verify(r => r.GetByIdAsync(workoutDto.TrainerId!.Value), Times.Once);
    }

    [Fact]
    public async Task CreateWorkoutAsync_MemberNotFound_ThrowsInvalidOperationException()
    {
        // Arrange
        var workoutDto = new WorkoutCreateDto
        {
            MemberId = 999,
            WorkoutDate = DateTime.Today,
            StartTime = "10:00",
            DurationMinutes = 60,
            WorkoutType = "Силове тренування"
        };

        _mockMemberRepository.Setup(r => r.GetByIdAsync(workoutDto.MemberId))
            .ReturnsAsync((Member?)null);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _service.CreateWorkoutAsync(workoutDto));
        
        _mockWorkoutRepository.Verify(r => r.CreateAsync(It.IsAny<Workout>()), Times.Never);
    }

    [Fact]
    public async Task CreateWorkoutAsync_PastDate_ThrowsArgumentException()
    {
        // Arrange
        var workoutDto = new WorkoutCreateDto
        {
            MemberId = 1,
            WorkoutDate = DateTime.Today.AddDays(-1),
            StartTime = "10:00",
            DurationMinutes = 60,
            WorkoutType = "Силове тренування"
        };

        var member = new Member { Id = 1, IsActive = true };
        _mockMemberRepository.Setup(r => r.GetByIdAsync(workoutDto.MemberId))
            .ReturnsAsync(member);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.CreateWorkoutAsync(workoutDto));
    }

    [Fact]
    public async Task CreateWorkoutAsync_InvalidDuration_ThrowsArgumentException()
    {
        // Arrange
        var workoutDto = new WorkoutCreateDto
        {
            MemberId = 1,
            WorkoutDate = DateTime.Today,
            StartTime = "10:00",
            DurationMinutes = 10, // Занадто коротко
            WorkoutType = "Силове тренування"
        };

        var member = new Member { Id = 1, IsActive = true };
        _mockMemberRepository.Setup(r => r.GetByIdAsync(workoutDto.MemberId))
            .ReturnsAsync(member);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.CreateWorkoutAsync(workoutDto));
    }
}

