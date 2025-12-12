using Microsoft.AspNetCore.Mvc;
using GymManagementAPI.Models;
using GymManagementAPI.Services;

namespace GymManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkoutsController : ControllerBase
{
    private readonly IWorkoutService _workoutService;

    public WorkoutsController(IWorkoutService workoutService)
    {
        _workoutService = workoutService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Workout>>> GetAllWorkouts()
    {
        var workouts = await _workoutService.GetAllWorkoutsAsync();
        return Ok(workouts);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Workout>> GetWorkout(int id)
    {
        try
        {
            var workout = await _workoutService.GetWorkoutByIdAsync(id);
            if (workout == null)
                return NotFound($"Workout with ID {id} not found");
            return Ok(workout);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("member/{memberId}")]
    public async Task<ActionResult<List<Workout>>> GetMemberWorkouts(int memberId)
    {
        try
        {
            var workouts = await _workoutService.GetMemberWorkoutsAsync(memberId);
            return Ok(workouts);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("trainer/{trainerId}")]
    public async Task<ActionResult<List<Workout>>> GetTrainerWorkouts(int trainerId)
    {
        try
        {
            var workouts = await _workoutService.GetTrainerWorkoutsAsync(trainerId);
            return Ok(workouts);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<Workout>> CreateWorkout([FromBody] WorkoutCreateDto workoutDto)
    {
        try
        {
            var workout = await _workoutService.CreateWorkoutAsync(workoutDto);
            return CreatedAtAction(nameof(GetWorkout), new { id = workout.Id }, workout);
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
    public async Task<ActionResult<Workout>> UpdateWorkout(int id, [FromBody] WorkoutUpdateDto workoutDto)
    {
        try
        {
            var workout = await _workoutService.UpdateWorkoutAsync(id, workoutDto);
            if (workout == null)
                return NotFound($"Workout with ID {id} not found");
            return Ok(workout);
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
    public async Task<IActionResult> DeleteWorkout(int id)
    {
        try
        {
            var result = await _workoutService.DeleteWorkoutAsync(id);
            if (!result)
                return NotFound($"Workout with ID {id} not found");
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

