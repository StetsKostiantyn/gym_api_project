using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GymManagementAPI.Models;
using GymManagementAPI.Services;

namespace GymManagementAPI.Pages.Equipment;

public class CreateModel : PageModel
{
    private readonly IEquipmentService _equipmentService;

    public CreateModel(IEquipmentService equipmentService)
    {
        _equipmentService = equipmentService;
    }

    [BindProperty]
    public EquipmentCreateDto Equipment { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            await _equipmentService.CreateEquipmentAsync(Equipment);
            TempData["SuccessMessage"] = "Equipment added successfully";
            return RedirectToPage("Index");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return Page();
    }
}

