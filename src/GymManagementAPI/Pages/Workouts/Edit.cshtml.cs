using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GymManagementAPI.Models;
using GymManagementAPI.Services;

namespace GymManagementAPI.Pages.Workouts;

public class EditModel : PageModel
{
    private readonly IWorkoutService _workoutService;

    public EditModel(IWorkoutService workoutService)
    {
        _workoutService = workoutService;
    }

    [BindProperty]
    public WorkoutUpdateDto Workout { get; set; } = new();

    public Workout? CurrentWorkout { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            CurrentWorkout = await _workoutService.GetWorkoutByIdAsync(id);
            if (CurrentWorkout == null)
            {
                return RedirectToPage("Index");
            }

            Workout.TrainerId = CurrentWorkout.TrainerId;
            Workout.WorkoutDate = CurrentWorkout.WorkoutDate;
            Workout.StartTime = CurrentWorkout.StartTime;
            Workout.DurationMinutes = CurrentWorkout.DurationMinutes;
            Workout.WorkoutType = CurrentWorkout.WorkoutType;
            Workout.Notes = CurrentWorkout.Notes;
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
            var result = await _workoutService.UpdateWorkoutAsync(id, Workout);
            if (result != null)
            {
                TempData["SuccessMessage"] = "Workout updated successfully";
                return RedirectToPage("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Workout not found";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return await OnGetAsync(id);
    }
}
