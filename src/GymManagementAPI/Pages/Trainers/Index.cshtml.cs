using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GymManagementAPI.Models;
using GymManagementAPI.Services;

namespace GymManagementAPI.Pages.Trainers;

public class IndexModel : PageModel
{
    private readonly ITrainerService _trainerService;

    public IndexModel(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    public List<Trainer> Trainers { get; set; } = new();

    public async Task OnGetAsync()
    {
        try
        {
            Trainers = await _trainerService.GetAllTrainersAsync();
        }
        catch
        {
            Trainers = new();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            var result = await _trainerService.DeleteTrainerAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Trainer deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Trainer not found";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Помилка: {ex.Message}";
        }

        return RedirectToPage();
    }
}

