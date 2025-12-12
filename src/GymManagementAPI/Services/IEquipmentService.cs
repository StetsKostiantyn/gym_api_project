using GymManagementAPI.Models;

namespace GymManagementAPI.Services;

public interface IEquipmentService
{
    Task<List<Equipment>> GetAllEquipmentAsync();
    Task<Equipment?> GetEquipmentByIdAsync(int id);
    Task<Equipment> CreateEquipmentAsync(EquipmentCreateDto equipmentDto);
    Task<Equipment?> UpdateEquipmentAsync(int id, EquipmentUpdateDto equipmentDto);
    Task<bool> DeleteEquipmentAsync(int id);
    Task<List<Equipment>> GetAvailableEquipmentAsync();
    Task<List<Equipment>> GetEquipmentByStatusAsync(EquipmentStatus status);
    Task<Equipment?> ScheduleMaintenanceAsync(int id, DateTime maintenanceDate);
    Task<Equipment?> MarkAsAvailableAsync(int id);
}

