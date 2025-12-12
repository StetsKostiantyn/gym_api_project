using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GymManagementAPI.Models;
using GymManagementAPI.Services;

namespace GymManagementAPI.Pages.Trainers;

public class CreateModel : PageModel
{
    private readonly ITrainerService _trainerService;

    public CreateModel(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    [BindProperty]
    public TrainerCreateDto Trainer { get; set; } = new();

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
            await _trainerService.CreateTrainerAsync(Trainer);
            TempData["SuccessMessage"] = "Trainer created successfully";
            return RedirectToPage("Index");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return Page();
    }
}

