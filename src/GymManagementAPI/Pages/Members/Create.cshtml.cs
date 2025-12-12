using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GymManagementAPI.Models;
using GymManagementAPI.Services;

namespace GymManagementAPI.Pages.Members;

public class CreateModel : PageModel
{
    private readonly IMemberService _memberService;

    public CreateModel(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [BindProperty]
    public MemberCreateDto Member { get; set; } = new();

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
            await _memberService.CreateMemberAsync(Member);
            TempData["SuccessMessage"] = "Member created successfully";
            return RedirectToPage("Index");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return Page();
    }
}

