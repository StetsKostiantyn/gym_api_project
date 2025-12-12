using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GymManagementAPI.Models;
using GymManagementAPI.Services;
using EquipmentModel = GymManagementAPI.Models.Equipment;

namespace GymManagementAPI.Pages.Equipment;

public class IndexModel : PageModel
{
    private readonly IEquipmentService _equipmentService;

    public IndexModel(IEquipmentService equipmentService)
    {
        _equipmentService = equipmentService;
    }

    public List<EquipmentModel> EquipmentList { get; set; } = new();

    public async Task OnGetAsync()
    {
        try
        {
            EquipmentList = await _equipmentService.GetAllEquipmentAsync();
        }
        catch
        {
            EquipmentList = new();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            var result = await _equipmentService.DeleteEquipmentAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Equipment deleted successfully";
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

        return RedirectToPage();
    }
}

