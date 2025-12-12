using Xunit;
using Moq;
using GymManagementAPI.Models;
using GymManagementAPI.Repositories;
using GymManagementAPI.Services;

namespace GymManagementAPI.Tests.Services;

/// <summary>
/// Модульні тести для EquipmentService
/// Використовуються принципи AAA (Arrange-Act-Assert) та мок-об'єкти
/// </summary>
public class EquipmentServiceTests
{
    private readonly Mock<IEquipmentRepository> _mockRepository;
    private readonly EquipmentService _service;

    public EquipmentServiceTests()
    {
        _mockRepository = new Mock<IEquipmentRepository>();
        _service = new EquipmentService(_mockRepository.Object);
    }

    [Fact]
    public async Task CreateEquipmentAsync_Success_ReturnsCreatedEquipment()
    {
        // Arrange
        var equipmentDto = new EquipmentCreateDto
        {
            Name = "Штанга",
            EquipmentType = "Силове",
            Brand = "ProForm",
            PurchaseDate = DateTime.Today.AddDays(-30),
            Location = "Зал 1"
        };

        var createdEquipment = new Equipment
        {
            Id = 1,
            Name = equipmentDto.Name,
            EquipmentType = equipmentDto.EquipmentType,
            Brand = equipmentDto.Brand,
            PurchaseDate = equipmentDto.PurchaseDate,
            Status = EquipmentStatus.Available,
            Location = equipmentDto.Location
        };

        _mockRepository.Setup(r => r.CreateAsync(It.IsAny<Equipment>()))
            .ReturnsAsync(createdEquipment);

        // Act
        var result = await _service.CreateEquipmentAsync(equipmentDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(equipmentDto.Name, result.Name);
        Assert.Equal(EquipmentStatus.Available, result.Status);
        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<Equipment>()), Times.Once);
    }

    [Fact]
    public async Task CreateEquipmentAsync_FuturePurchaseDate_ThrowsArgumentException()
    {
        // Arrange
        var equipmentDto = new EquipmentCreateDto
        {
            Name = "Штанга",
            EquipmentType = "Силове",
            Brand = "ProForm",
            PurchaseDate = DateTime.Today.AddDays(1), // Майбутня дата
            Location = "Зал 1"
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.CreateEquipmentAsync(equipmentDto));
        
        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<Equipment>()), Times.Never);
    }

    [Fact]
    public async Task DeleteEquipmentAsync_InUse_ThrowsInvalidOperationException()
    {
        // Arrange
        var equipmentId = 1;
        var equipment = new Equipment
        {
            Id = equipmentId,
            Status = EquipmentStatus.InUse
        };

        _mockRepository.Setup(r => r.GetByIdAsync(equipmentId))
            .ReturnsAsync(equipment);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _service.DeleteEquipmentAsync(equipmentId));
        
        _mockRepository.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task GetAvailableEquipmentAsync_Success_ReturnsAvailableEquipment()
    {
        // Arrange
        var availableEquipment = new List<Equipment>
        {
            new Equipment { Id = 1, Status = EquipmentStatus.Available },
            new Equipment { Id = 2, Status = EquipmentStatus.Available }
        };

        _mockRepository.Setup(r => r.GetByStatusAsync(EquipmentStatus.Available))
            .ReturnsAsync(availableEquipment);

        // Act
        var result = await _service.GetAvailableEquipmentAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.All(result, e => Assert.Equal(EquipmentStatus.Available, e.Status));
    }
}

