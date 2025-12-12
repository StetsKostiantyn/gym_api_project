using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GymManagementAPI.Models;
using GymManagementAPI.Services;
using EquipmentModel = GymManagementAPI.Models.Equipment;

namespace GymManagementAPI.Pages.Equipment;

public class EditModel : PageModel
{
    private readonly IEquipmentService _equipmentService;

    public EditModel(IEquipmentService equipmentService)
    {
        _equipmentService = equipmentService;
    }

    [BindProperty]
    public EquipmentUpdateDto Equipment { get; set; } = new();

    public EquipmentModel? CurrentEquipment { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            CurrentEquipment = await _equipmentService.GetEquipmentByIdAsync(id);
            if (CurrentEquipment == null)
            {
                return RedirectToPage("Index");
            }

            Equipment.Name = CurrentEquipment.Name;
            Equipment.EquipmentType = CurrentEquipment.EquipmentType;
            Equipment.Brand = CurrentEquipment.Brand;
            Equipment.Status = CurrentEquipment.Status;
            Equipment.LastMaintenanceDate = CurrentEquipment.LastMaintenanceDate;
            Equipment.Location = CurrentEquipment.Location;
        }
        catch
        {
            return RedirectToPage("Index");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid)
        {
            return await OnGetAsync(id);
        }

        try
        {
            var result = await _equipmentService.UpdateEquipmentAsync(id, Equipment);
            if (result != null)
            {
                TempData["SuccessMessage"] = "Equipment updated successfully";
                return RedirectToPage("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Equipment not found";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return await OnGetAsync(id);
    }
}
