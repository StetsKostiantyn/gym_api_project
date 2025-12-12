using Xunit;
using Moq;
using GymManagementAPI.Models;
using GymManagementAPI.Repositories;
using GymManagementAPI.Services;

namespace GymManagementAPI.Tests.Services;

/// <summary>
/// Модульні тести для MemberService
/// Використовуються принципи AAA (Arrange-Act-Assert) та мок-об'єкти
/// </summary>
public class MemberServiceTests
{
    private readonly Mock<IMemberRepository> _mockRepository;
    private readonly MemberService _service;

    public MemberServiceTests()
    {
        _mockRepository = new Mock<IMemberRepository>();
        _service = new MemberService(_mockRepository.Object);
    }

    [Fact]
    public async Task GetMemberByIdAsync_Success_ReturnsMember()
    {
        // Arrange - підготовка даних
        var memberId = 1;
        var expectedMember = new Member
        {
            Id = memberId,
            FirstName = "Іван",
            LastName = "Петренко",
            Email = "ivan@example.com",
            Phone = "+380501234567",
            DateOfBirth = new DateTime(1990, 1, 1),
            MembershipType = "Premium",
            JoinDate = DateTime.Now,
            IsActive = true
        };

        _mockRepository.Setup(r => r.GetByIdAsync(memberId))
            .ReturnsAsync(expectedMember);

        // Act - виконання дії
        var result = await _service.GetMemberByIdAsync(memberId);

        // Assert - перевірка результату
        Assert.NotNull(result);
        Assert.Equal(memberId, result.Id);
        Assert.Equal("Іван", result.FirstName);
        _mockRepository.Verify(r => r.GetByIdAsync(memberId), Times.Once);
    }

    [Fact]
    public async Task GetMemberByIdAsync_InvalidId_ThrowsArgumentException()
    {
        // Arrange
        var invalidId = -1;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.GetMemberByIdAsync(invalidId));
        
        _mockRepository.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task CreateMemberAsync_Success_ReturnsCreatedMember()
    {
        // Arrange
        var memberDto = new MemberCreateDto
        {
            FirstName = "Іван",
            LastName = "Петренко",
            Email = "ivan@example.com",
            Phone = "+380501234567",
            DateOfBirth = new DateTime(1990, 1, 1),
            MembershipType = "Premium"
        };

        var createdMember = new Member
        {
            Id = 1,
            FirstName = memberDto.FirstName,
            LastName = memberDto.LastName,
            Email = memberDto.Email,
            Phone = memberDto.Phone,
            DateOfBirth = memberDto.DateOfBirth,
            MembershipType = memberDto.MembershipType,
            JoinDate = DateTime.Now,
            IsActive = true
        };

        _mockRepository.Setup(r => r.GetByEmailAsync(memberDto.Email))
            .ReturnsAsync((Member?)null);
        _mockRepository.Setup(r => r.CreateAsync(It.IsAny<Member>()))
            .ReturnsAsync(createdMember);

        // Act
        var result = await _service.CreateMemberAsync(memberDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(memberDto.Email, result.Email);
        Assert.True(result.IsActive);
        _mockRepository.Verify(r => r.GetByEmailAsync(memberDto.Email), Times.Once);
        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<Member>()), Times.Once);
    }

    [Fact]
    public async Task CreateMemberAsync_DuplicateEmail_ThrowsInvalidOperationException()
    {
        // Arrange
        var memberDto = new MemberCreateDto
        {
            FirstName = "Іван",
            LastName = "Петренко",
            Email = "ivan@example.com",
            Phone = "+380501234567",
            DateOfBirth = new DateTime(1990, 1, 1),
            MembershipType = "Premium"
        };

        var existingMember = new Member { Id = 1, Email = memberDto.Email };

        _mockRepository.Setup(r => r.GetByEmailAsync(memberDto.Email))
            .ReturnsAsync(existingMember);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _service.CreateMemberAsync(memberDto));
        
        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<Member>()), Times.Never);
    }

    [Fact]
    public async Task CreateMemberAsync_InvalidMembershipType_ThrowsArgumentException()
    {
        // Arrange
        var memberDto = new MemberCreateDto
        {
            FirstName = "Іван",
            LastName = "Петренко",
            Email = "ivan@example.com",
            Phone = "+380501234567",
            DateOfBirth = new DateTime(1990, 1, 1),
            MembershipType = "Invalid"
        };

        _mockRepository.Setup(r => r.GetByEmailAsync(memberDto.Email))
            .ReturnsAsync((Member?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.CreateMemberAsync(memberDto));
    }

    [Fact]
    public async Task UpdateMemberAsync_Success_ReturnsUpdatedMember()
    {
        // Arrange
        var memberId = 1;
        var existingMember = new Member
        {
            Id = memberId,
            FirstName = "Іван",
            LastName = "Петренко",
            Email = "ivan@example.com",
            Phone = "+380501234567",
            DateOfBirth = new DateTime(1990, 1, 1),
            MembershipType = "Premium",
            JoinDate = DateTime.Now,
            IsActive = true
        };

        var updateDto = new MemberUpdateDto
        {
            FirstName = "Петро"
        };

        _mockRepository.Setup(r => r.GetByIdAsync(memberId))
            .ReturnsAsync(existingMember);
        _mockRepository.Setup(r => r.UpdateAsync(memberId, It.IsAny<Member>()))
            .ReturnsAsync(existingMember);

        // Act
        var result = await _service.UpdateMemberAsync(memberId, updateDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Петро", result.FirstName);
        _mockRepository.Verify(r => r.GetByIdAsync(memberId), Times.Once);
        _mockRepository.Verify(r => r.UpdateAsync(memberId, It.IsAny<Member>()), Times.Once);
    }

    [Fact]
    public async Task UpdateMemberAsync_MemberNotFound_ReturnsNull()
    {
        // Arrange
        var memberId = 999;
        var updateDto = new MemberUpdateDto { FirstName = "Петро" };

        _mockRepository.Setup(r => r.GetByIdAsync(memberId))
            .ReturnsAsync((Member?)null);

        // Act
        var result = await _service.UpdateMemberAsync(memberId, updateDto);

        // Assert
        Assert.Null(result);
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<int>(), It.IsAny<Member>()), Times.Never);
    }

    [Fact]
    public async Task DeleteMemberAsync_Success_ReturnsTrue()
    {
        // Arrange
        var memberId = 1;
        _mockRepository.Setup(r => r.DeleteAsync(memberId))
            .ReturnsAsync(true);

        // Act
        var result = await _service.DeleteMemberAsync(memberId);

        // Assert
        Assert.True(result);
        _mockRepository.Verify(r => r.DeleteAsync(memberId), Times.Once);
    }

    [Fact]
    public async Task DeleteMemberAsync_InvalidId_ThrowsArgumentException()
    {
        // Arrange
        var invalidId = 0;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.DeleteMemberAsync(invalidId));
        
        _mockRepository.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task GetActiveMembersAsync_Success_ReturnsActiveMembers()
    {
        // Arrange
        var activeMembers = new List<Member>
        {
            new Member { Id = 1, IsActive = true },
            new Member { Id = 2, IsActive = true }
        };

        _mockRepository.Setup(r => r.GetActiveMembersAsync())
            .ReturnsAsync(activeMembers);

        // Act
        var result = await _service.GetActiveMembersAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.All(result, m => Assert.True(m.IsActive));
        _mockRepository.Verify(r => r.GetActiveMembersAsync(), Times.Once);
    }

    [Fact]
    public async Task DeactivateMemberAsync_Success_ReturnsDeactivatedMember()
    {
        // Arrange
        var memberId = 1;
        var member = new Member
        {
            Id = memberId,
            IsActive = true
        };

        _mockRepository.Setup(r => r.GetByIdAsync(memberId))
            .ReturnsAsync(member);
        _mockRepository.Setup(r => r.UpdateAsync(memberId, It.IsAny<Member>()))
            .ReturnsAsync(member);

        // Act
        var result = await _service.DeactivateMemberAsync(memberId);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.IsActive);
    }
}

