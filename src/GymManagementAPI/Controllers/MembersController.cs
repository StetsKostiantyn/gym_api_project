using Microsoft.AspNetCore.Mvc;
using GymManagementAPI.Models;
using GymManagementAPI.Services;

namespace GymManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Member>>> GetAllMembers()
    {
        var members = await _memberService.GetAllMembersAsync();
        return Ok(members);
    }

    [HttpGet("active")]
    public async Task<ActionResult<List<Member>>> GetActiveMembers()
    {
        var members = await _memberService.GetActiveMembersAsync();
        return Ok(members);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Member>> GetMember(int id)
    {
        try
        {
            var member = await _memberService.GetMemberByIdAsync(id);
            if (member == null)
                return NotFound($"Member with ID {id} not found");
            return Ok(member);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<Member>> CreateMember([FromBody] MemberCreateDto memberDto)
    {
        try
        {
            var member = await _memberService.CreateMemberAsync(memberDto);
            return CreatedAtAction(nameof(GetMember), new { id = member.Id }, member);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Member>> UpdateMember(int id, [FromBody] MemberUpdateDto memberDto)
    {
        try
        {
            var member = await _memberService.UpdateMemberAsync(id, memberDto);
            if (member == null)
                return NotFound($"Member with ID {id} not found");
            return Ok(member);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMember(int id)
    {
        try
        {
            var result = await _memberService.DeleteMemberAsync(id);
            if (!result)
                return NotFound($"Member with ID {id} not found");
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("{id}/deactivate")]
    public async Task<ActionResult<Member>> DeactivateMember(int id)
    {
        try
        {
            var member = await _memberService.DeactivateMemberAsync(id);
            if (member == null)
                return NotFound($"Member with ID {id} not found");
            return Ok(member);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

