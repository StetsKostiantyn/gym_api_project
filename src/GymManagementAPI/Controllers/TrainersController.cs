using Microsoft.AspNetCore.Mvc;
using GymManagementAPI.Models;
using GymManagementAPI.Services;

namespace GymManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainersController : ControllerBase
{
    private readonly ITrainerService _trainerService;

    public TrainersController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Trainer>>> GetAllTrainers()
    {
        var trainers = await _trainerService.GetAllTrainersAsync();
        return Ok(trainers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Trainer>> GetTrainer(int id)
    {
        try
        {
            var trainer = await _trainerService.GetTrainerByIdAsync(id);
            if (trainer == null)
                return NotFound($"Trainer with ID {id} not found");
            return Ok(trainer);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("specialization/{specialization}")]
    public async Task<ActionResult<List<Trainer>>> GetTrainersBySpecialization(string specialization)
    {
        try
        {
            var trainers = await _trainerService.GetTrainersBySpecializationAsync(specialization);
            return Ok(trainers);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<Trainer>> CreateTrainer([FromBody] TrainerCreateDto trainerDto)
    {
        try
        {
            var trainer = await _trainerService.CreateTrainerAsync(trainerDto);
            return CreatedAtAction(nameof(GetTrainer), new { id = trainer.Id }, trainer);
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
    public async Task<ActionResult<Trainer>> UpdateTrainer(int id, [FromBody] TrainerUpdateDto trainerDto)
    {
        try
        {
            var trainer = await _trainerService.UpdateTrainerAsync(id, trainerDto);
            if (trainer == null)
                return NotFound($"Trainer with ID {id} not found");
            return Ok(trainer);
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
    public async Task<IActionResult> DeleteTrainer(int id)
    {
        try
        {
            var result = await _trainerService.DeleteTrainerAsync(id);
            if (!result)
                return NotFound($"Trainer with ID {id} not found");
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("{id}/deactivate")]
    public async Task<ActionResult<Trainer>> DeactivateTrainer(int id)
    {
        try
        {
            var trainer = await _trainerService.DeactivateTrainerAsync(id);
            if (trainer == null)
                return NotFound($"Trainer with ID {id} not found");
            return Ok(trainer);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

