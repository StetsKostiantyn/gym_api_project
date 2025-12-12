namespace GymManagementAPI.Models;

/// <summary>
/// Статус обладнання
/// </summary>
public enum EquipmentStatus
{
    Available,
    InUse,
    Maintenance,
    OutOfOrder
}

/// <summary>
/// Модель обладнання
/// </summary>
public class Equipment
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string EquipmentType { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public EquipmentStatus Status { get; set; } = EquipmentStatus.Available;
    public DateTime? LastMaintenanceDate { get; set; }
    public string Location { get; set; } = string.Empty;
}

/// <summary>
/// Модель для створення нового обладнання
/// </summary>
public class EquipmentCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string EquipmentType { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public string Location { get; set; } = string.Empty;
}

/// <summary>
/// Модель для оновлення обладнання
/// </summary>
public class EquipmentUpdateDto
{
    public string? Name { get; set; }
    public string? EquipmentType { get; set; }
    public string? Brand { get; set; }
    public EquipmentStatus? Status { get; set; }
    public DateTime? LastMaintenanceDate { get; set; }
    public string? Location { get; set; }
}
