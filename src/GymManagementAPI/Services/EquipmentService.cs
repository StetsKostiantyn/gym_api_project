using GymManagementAPI.Models;
using GymManagementAPI.Repositories;

namespace GymManagementAPI.Services;

public class EquipmentService : IEquipmentService
{
    private readonly IEquipmentRepository _repository;

    public EquipmentService(IEquipmentRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Equipment>> GetAllEquipmentAsync()
    {
        return _repository.GetAllAsync();
    }

    public async Task<Equipment?> GetEquipmentByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Equipment ID must be positive", nameof(id));

        return await _repository.GetByIdAsync(id);
    }

    public async Task<Equipment> CreateEquipmentAsync(EquipmentCreateDto equipmentDto)
    {
        if (equipmentDto.PurchaseDate > DateTime.Today)
            throw new ArgumentException("Purchase date cannot be in the future");

        var equipment = new Equipment
        {
            Name = equipmentDto.Name,
            EquipmentType = equipmentDto.EquipmentType,
            Brand = equipmentDto.Brand,
            PurchaseDate = equipmentDto.PurchaseDate,
            Status = EquipmentStatus.Available,
            Location = equipmentDto.Location
        };

        return await _repository.CreateAsync(equipment);
    }

    public async Task<Equipment?> UpdateEquipmentAsync(int id, EquipmentUpdateDto equipmentDto)
    {
        if (id <= 0)
            throw new ArgumentException("Equipment ID must be positive", nameof(id));

        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
            return null;

        if (!string.IsNullOrEmpty(equipmentDto.Name))
            existing.Name = equipmentDto.Name;
        if (!string.IsNullOrEmpty(equipmentDto.EquipmentType))
            existing.EquipmentType = equipmentDto.EquipmentType;
        if (!string.IsNullOrEmpty(equipmentDto.Brand))
            existing.Brand = equipmentDto.Brand;
        if (equipmentDto.Status.HasValue)
            existing.Status = equipmentDto.Status.Value;
        if (equipmentDto.LastMaintenanceDate.HasValue)
            existing.LastMaintenanceDate = equipmentDto.LastMaintenanceDate;
        if (!string.IsNullOrEmpty(equipmentDto.Location))
            existing.Location = equipmentDto.Location;

        return await _repository.UpdateAsync(id, existing);
    }

    public async Task<bool> DeleteEquipmentAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Equipment ID must be positive", nameof(id));

        var equipment = await _repository.GetByIdAsync(id);
        if (equipment != null && equipment.Status == EquipmentStatus.InUse)
            throw new InvalidOperationException("Cannot delete equipment that is currently in use");

        return await _repository.DeleteAsync(id);
    }

    public async Task<List<Equipment>> GetAvailableEquipmentAsync()
    {
        return await _repository.GetByStatusAsync(EquipmentStatus.Available);
    }

    public Task<List<Equipment>> GetEquipmentByStatusAsync(EquipmentStatus status)
    {
        return _repository.GetByStatusAsync(status);
    }

    public async Task<Equipment?> ScheduleMaintenanceAsync(int id, DateTime maintenanceDate)
    {
        if (maintenanceDate < DateTime.Today)
            throw new ArgumentException("Maintenance date cannot be in the past");

        var updateDto = new EquipmentUpdateDto
        {
            Status = EquipmentStatus.Maintenance,
            LastMaintenanceDate = maintenanceDate
        };

        return await UpdateEquipmentAsync(id, updateDto);
    }

    public async Task<Equipment?> MarkAsAvailableAsync(int id)
    {
        var updateDto = new EquipmentUpdateDto { Status = EquipmentStatus.Available };
        return await UpdateEquipmentAsync(id, updateDto);
    }
}

