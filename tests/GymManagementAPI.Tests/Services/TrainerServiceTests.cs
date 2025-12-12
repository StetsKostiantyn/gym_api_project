using Xunit;
using Moq;
using GymManagementAPI.Models;
using GymManagementAPI.Repositories;
using GymManagementAPI.Services;

namespace GymManagementAPI.Tests.Services;

/// <summary>
/// Модульні тести для TrainerService
/// Використовуються принципи AAA (Arrange-Act-Assert) та мок-об'єкти
/// </summary>
public class TrainerServiceTests
{
    private readonly Mock<ITrainerRepository> _mockRepository;
    private readonly TrainerService _service;

    public TrainerServiceTests()
    {
        _mockRepository = new Mock<ITrainerRepository>();
        _service = new TrainerService(_mockRepository.Object);
    }

    [Fact]
    public async Task GetTrainerByIdAsync_Success_ReturnsTrainer()
    {
        // Arrange
        var trainerId = 1;
        var expectedTrainer = new Trainer
        {
            Id = trainerId,
            FirstName = "Олександр",
            LastName = "Коваленко",
            Email = "trainer@example.com",
            Phone = "+380501234568",
            Specialization = "Силові тренування",
            ExperienceYears = 5,
            HireDate = DateTime.Now,
            IsActive = true
        };

        _mockRepository.Setup(r => r.GetByIdAsync(trainerId))
            .ReturnsAsync(expectedTrainer);

        // Act
        var result = await _service.GetTrainerByIdAsync(trainerId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(trainerId, result.Id);
        _mockRepository.Verify(r => r.GetByIdAsync(trainerId), Times.Once);
    }

    [Fact]
    public async Task CreateTrainerAsync_Success_ReturnsCreatedTrainer()
    {
        // Arrange
        var trainerDto = new TrainerCreateDto
        {
            FirstName = "Олександр",
            LastName = "Коваленко",
            Email = "trainer@example.com",
            Phone = "+380501234568",
            Specialization = "Силові тренування",
            ExperienceYears = 5
        };

        var createdTrainer = new Trainer
        {
            Id = 1,
            FirstName = trainerDto.FirstName,
            LastName = trainerDto.LastName,
            Email = trainerDto.Email,
            Phone = trainerDto.Phone,
            Specialization = trainerDto.Specialization,
            ExperienceYears = trainerDto.ExperienceYears,
            HireDate = DateTime.Now,
            IsActive = true
        };

        _mockRepository.Setup(r => r.GetByEmailAsync(trainerDto.Email))
            .ReturnsAsync((Trainer?)null);
        _mockRepository.Setup(r => r.CreateAsync(It.IsAny<Trainer>()))
            .ReturnsAsync(createdTrainer);

        // Act
        var result = await _service.CreateTrainerAsync(trainerDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(trainerDto.Email, result.Email);
        _mockRepository.Verify(r => r.GetByEmailAsync(trainerDto.Email), Times.Once);
    }

    [Fact]
    public async Task CreateTrainerAsync_NegativeExperience_ThrowsArgumentException()
    {
        // Arrange
        var trainerDto = new TrainerCreateDto
        {
            FirstName = "Олександр",
            LastName = "Коваленко",
            Email = "trainer@example.com",
            Phone = "+380501234568",
            Specialization = "Силові тренування",
            ExperienceYears = -1
        };

        _mockRepository.Setup(r => r.GetByEmailAsync(trainerDto.Email))
            .ReturnsAsync((Trainer?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.CreateTrainerAsync(trainerDto));
    }

    [Fact]
    public async Task GetTrainersBySpecializationAsync_EmptySpecialization_ThrowsArgumentException()
    {
        // Arrange
        var emptySpecialization = "";

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.GetTrainersBySpecializationAsync(emptySpecialization));
        
        _mockRepository.Verify(r => r.GetBySpecializationAsync(It.IsAny<string>()), Times.Never);
    }
}

