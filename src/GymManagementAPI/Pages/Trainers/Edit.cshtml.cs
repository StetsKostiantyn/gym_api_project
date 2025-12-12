using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GymManagementAPI.Models;
using GymManagementAPI.Services;

namespace GymManagementAPI.Pages.Trainers;

public class EditModel : PageModel
{
    private readonly ITrainerService _trainerService;

    public EditModel(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    [BindProperty]
    public TrainerUpdateDto Trainer { get; set; } = new();

    public Trainer? CurrentTrainer { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            CurrentTrainer = await _trainerService.GetTrainerByIdAsync(id);
            if (CurrentTrainer == null)
            {
                return RedirectToPage("Index");
            }

            Trainer.FirstName = CurrentTrainer.FirstName;
            Trainer.LastName = CurrentTrainer.LastName;
            Trainer.Email = CurrentTrainer.Email;
            Trainer.Phone = CurrentTrainer.Phone;
            Trainer.Specialization = CurrentTrainer.Specialization;
            Trainer.ExperienceYears = CurrentTrainer.ExperienceYears;
            Trainer.IsActive = CurrentTrainer.IsActive;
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
            var result = await _trainerService.UpdateTrainerAsync(id, Trainer);
            if (result != null)
            {
                TempData["SuccessMessage"] = "Trainer updated successfully";
                return RedirectToPage("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Trainer not found";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return await OnGetAsync(id);
    }
}
