using Microsoft.AspNetCore.Mvc;
using GymManagementAPI.Models;
using GymManagementAPI.Services;

namespace GymManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EquipmentController : ControllerBase
{
    private readonly IEquipmentService _equipmentService;

    public EquipmentController(IEquipmentService equipmentService)
    {
        _equipmentService = equipmentService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Equipment>>> GetAllEquipment()
    {
        var equipment = await _equipmentService.GetAllEquipmentAsync();
        return Ok(equipment);
    }

    [HttpGet("available")]
    public async Task<ActionResult<List<Equipment>>> GetAvailableEquipment()
    {
        var equipment = await _equipmentService.GetAvailableEquipmentAsync();
        return Ok(equipment);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<List<Equipment>>> GetEquipmentByStatus(EquipmentStatus status)
    {
        var equipment = await _equipmentService.GetEquipmentByStatusAsync(status);
        return Ok(equipment);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Equipment>> GetEquipment(int id)
    {
        try
        {
            var equipment = await _equipmentService.GetEquipmentByIdAsync(id);
            if (equipment == null)
                return NotFound($"Equipment with ID {id} not found");
            return Ok(equipment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<Equipment>> CreateEquipment([FromBody] EquipmentCreateDto equipmentDto)
    {
        try
        {
            var equipment = await _equipmentService.CreateEquipmentAsync(equipmentDto);
            return CreatedAtAction(nameof(GetEquipment), new { id = equipment.Id }, equipment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Equipment>> UpdateEquipment(int id, [FromBody] EquipmentUpdateDto equipmentDto)
    {
        try
        {
            var equipment = await _equipmentService.UpdateEquipmentAsync(id, equipmentDto);
            if (equipment == null)
                return NotFound($"Equipment with ID {id} not found");
            return Ok(equipment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEquipment(int id)
    {
        try
        {
            var result = await _equipmentService.DeleteEquipmentAsync(id);
            if (!result)
                return NotFound($"Equipment with ID {id} not found");
            return NoContent();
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

    [HttpPatch("{id}/maintenance")]
    public async Task<ActionResult<Equipment>> ScheduleMaintenance(int id, [FromBody] DateTime maintenanceDate)
    {
        try
        {
            var equipment = await _equipmentService.ScheduleMaintenanceAsync(id, maintenanceDate);
            if (equipment == null)
                return NotFound($"Equipment with ID {id} not found");
            return Ok(equipment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("{id}/available")]
    public async Task<ActionResult<Equipment>> MarkAsAvailable(int id)
    {
        try
        {
            var equipment = await _equipmentService.MarkAsAvailableAsync(id);
            if (equipment == null)
                return NotFound($"Equipment with ID {id} not found");
            return Ok(equipment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

