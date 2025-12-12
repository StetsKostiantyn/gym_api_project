using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GymManagementAPI.Models;
using GymManagementAPI.Services;

namespace GymManagementAPI.Pages.Members;

public class IndexModel : PageModel
{
    private readonly IMemberService _memberService;

    public IndexModel(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public List<Member> Members { get; set; } = new();

    public async Task OnGetAsync()
    {
        try
        {
            Members = await _memberService.GetAllMembersAsync();
        }
        catch
        {
            Members = new();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            var result = await _memberService.DeleteMemberAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Member deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Member not found";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Помилка: {ex.Message}";
        }

        return RedirectToPage();
    }
}

