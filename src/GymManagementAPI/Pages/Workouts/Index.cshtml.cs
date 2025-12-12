using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GymManagementAPI.Models;
using GymManagementAPI.Services;

namespace GymManagementAPI.Pages.Workouts;

public class IndexModel : PageModel
{
    private readonly IWorkoutService _workoutService;

    public IndexModel(IWorkoutService workoutService)
    {
        _workoutService = workoutService;
    }

    public List<Workout> Workouts { get; set; } = new();

    public async Task OnGetAsync()
    {
        try
        {
            Workouts = await _workoutService.GetAllWorkoutsAsync();
        }
        catch
        {
            Workouts = new();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            var result = await _workoutService.DeleteWorkoutAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Workout deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Workout not found";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Помилка: {ex.Message}";
        }

        return RedirectToPage();
    }
}

