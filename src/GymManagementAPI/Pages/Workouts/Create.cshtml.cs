using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GymManagementAPI.Models;
using GymManagementAPI.Services;

namespace GymManagementAPI.Pages.Workouts;

public class CreateModel : PageModel
{
    private readonly IWorkoutService _workoutService;

    public CreateModel(IWorkoutService workoutService)
    {
        _workoutService = workoutService;
    }

    [BindProperty]
    public WorkoutCreateDto Workout { get; set; } = new();

    public void OnGet()
    {
        Workout.WorkoutDate = DateTime.Today;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            await _workoutService.CreateWorkoutAsync(Workout);
            TempData["SuccessMessage"] = "Workout scheduled successfully";
            return RedirectToPage("Index");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return Page();
    }
}
