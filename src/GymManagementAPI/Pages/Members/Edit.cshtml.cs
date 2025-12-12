using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GymManagementAPI.Models;
using GymManagementAPI.Services;

namespace GymManagementAPI.Pages.Members;

public class EditModel : PageModel
{
    private readonly IMemberService _memberService;

    public EditModel(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [BindProperty]
    public MemberUpdateDto Member { get; set; } = new();

    public Member? CurrentMember { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            CurrentMember = await _memberService.GetMemberByIdAsync(id);
            if (CurrentMember == null)
            {
                return RedirectToPage("Index");
            }

            // Заповнюємо форму поточними даними
            Member.FirstName = CurrentMember.FirstName;
            Member.LastName = CurrentMember.LastName;
            Member.Email = CurrentMember.Email;
            Member.Phone = CurrentMember.Phone;
            Member.MembershipType = CurrentMember.MembershipType;
            Member.IsActive = CurrentMember.IsActive;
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
            var result = await _memberService.UpdateMemberAsync(id, Member);
            if (result != null)
            {
                TempData["SuccessMessage"] = "Member updated successfully";
                return RedirectToPage("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Member not found";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return await OnGetAsync(id);
    }
}
