using GymManagementAPI.Models;

namespace GymManagementAPI.Repositories;

public interface IEquipmentRepository
{
    Task<List<Equipment>> GetAllAsync();
    Task<Equipment?> GetByIdAsync(int id);
    Task<Equipment> CreateAsync(Equipment equipment);
    Task<Equipment?> UpdateAsync(int id, Equipment equipment);
    Task<bool> DeleteAsync(int id);
    Task<List<Equipment>> GetByStatusAsync(EquipmentStatus status);
}

