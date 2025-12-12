using GymManagementAPI.Data;
using GymManagementAPI.Models;

namespace GymManagementAPI.Repositories;

public class EquipmentRepository : IEquipmentRepository
{
    private readonly JsonDataService _dataService;
    private const string FileName = "equipment.json";
    private List<Equipment> _equipment = new();
    private int _nextId = 1;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public EquipmentRepository(JsonDataService dataService)
    {
        _dataService = dataService;
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            _equipment = await _dataService.LoadAsync<Equipment>(FileName);
            if (_equipment.Any())
            {
                _nextId = _equipment.Max(e => e.Id) + 1;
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
            await _dataService.SaveAsync(FileName, _equipment);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<List<Equipment>> GetAllAsync()
    {
        await LoadDataAsync();
        return _equipment.ToList();
    }

    public async Task<Equipment?> GetByIdAsync(int id)
    {
        await LoadDataAsync();
        return _equipment.FirstOrDefault(e => e.Id == id);
    }

    public async Task<Equipment> CreateAsync(Equipment equipment)
    {
        await LoadDataAsync();
        equipment.Id = _nextId++;
        _equipment.Add(equipment);
        await SaveDataAsync();
        return equipment;
    }

    public async Task<Equipment?> UpdateAsync(int id, Equipment equipment)
    {
        await LoadDataAsync();
        var existing = _equipment.FirstOrDefault(e => e.Id == id);
        if (existing == null)
            return null;

        existing.Name = equipment.Name;
        existing.EquipmentType = equipment.EquipmentType;
        existing.Brand = equipment.Brand;
        existing.Status = equipment.Status;
        existing.LastMaintenanceDate = equipment.LastMaintenanceDate;
        existing.Location = equipment.Location;

        await SaveDataAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await LoadDataAsync();
        var eq = _equipment.FirstOrDefault(e => e.Id == id);
        if (eq == null)
            return false;

        _equipment.Remove(eq);
        await SaveDataAsync();
        return true;
    }

    public async Task<List<Equipment>> GetByStatusAsync(EquipmentStatus status)
    {
        await LoadDataAsync();
        return _equipment.Where(e => e.Status == status).ToList();
    }
}

