using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RevaliNow.Server.Application;
using RevaliNow.Server.DTO;
using RevaliNow.Server.Models;
using RevaliNow.Server.Requests;

namespace RevaliNow.Server.Controllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = nameof(ApplicationRoles.Patient))]
public class ExercisesController: ControllerBase
{
    private readonly ILogger<ExercisesController> _logger;
    private ApplicationDbContext _context;
    private UserManager<ApplicationUser> _userManager;

    public ExercisesController(ILogger<ExercisesController> logger, ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _logger = logger;
        _context = context;
        _userManager = userManager;
    }
    
    [HttpGet("todo/current-day")]
    public ActionResult<PaginatedResponse<ExercisePerDayViewDTO>> GetToDoExercisesCurrentDay(GetToDoExercisesCurrentDayRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Unauthorized();
        }
        
        var query = _context.ExercisesPerDay.Where((epdv) => epdv.PatientId == userId && epdv.Date == DateTime.UtcNow.Date && !epdv.IsCompleted)
            .OrderBy(epdv => epdv.FrequencyCompletedCount);
        var response = new PaginatedResponse<ExercisesPerDayView>(query, request.PageNumber, request.PageSize).ToDto((epdv) => new ExercisePerDayViewDTO
        {
            ExercisePlanId = epdv.ExercisePlanId,
            PatientId = epdv.PatientId,
            ExerciseId = epdv.ExerciseId,
            Name = epdv.Name,
            Description = epdv.Description,
            VideoUrl = epdv.VideoUrl,
            RevalidationDoctorId = epdv.RevalidationDoctorId,
            Date = epdv.Date,
            Repetitions = epdv.Repetitions,
            Sets = epdv.Sets,
            FrequencyPerDay = epdv.FrequencyPerDay,
            Notes = epdv.Notes,
            StartDate = epdv.StartDate,
            EndDate = epdv.EndDate,
            FrequencyCompletedCount = epdv.FrequencyCompletedCount,
            IsCompleted = epdv.IsCompleted
        });
        return Ok(response);
    }
    
    [HttpPost("{exercisePlanId}/complete-one-today")]
    public async Task<ActionResult> CompleteOneExerciseToday(int exercisePlanId)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Unauthorized();
        }

        var exercisePerDay = await _context.ExercisesPerDay
            .FirstOrDefaultAsync((epdv) => epdv.PatientId == userId && epdv.Date == DateTime.UtcNow.Date && epdv.ExercisePlanId == exercisePlanId);
        if (exercisePerDay == null)
        {
            return NotFound();
        }
        
        if (exercisePerDay.IsCompleted)
            return BadRequest("Exercise already completed for today.");

        var finishedExercise = await _context.FinishedExercises
            .FirstOrDefaultAsync((fe) => fe.ExercisePlanId == exercisePlanId && fe.CompletionDate.Date == DateTime.UtcNow.Date);

        if (finishedExercise == null)
        {
            var newFinishedExercise = new FinishedExercise
            {
                ExercisePlanId = exercisePlanId,
                CompletionDate = DateTime.Now,
                CompletedFrequencyPerDay = 1
            };
            
            _context.FinishedExercises.Add(newFinishedExercise);
            await _context.SaveChangesAsync();
            return Ok();
        }
        
        finishedExercise.CompletedFrequencyPerDay += 1;
        await _context.SaveChangesAsync();
        return Ok();
    }
    
    [HttpPost("{exercisePlanId}/uncomplete-today")]
    public async Task<ActionResult> UncompleteOneExerciseToday(int exercisePlanId)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Unauthorized();
        }

        var exercisePlan = await _context.ExercisePlans
            .FirstOrDefaultAsync((ep) => ep.Id == exercisePlanId && ep.PatientId == userId);
        if (exercisePlan == null)
        {
            return NotFound();
        }

        var finishedExercise = await _context.FinishedExercises
            .FirstOrDefaultAsync((fe) => fe.ExercisePlanId == exercisePlanId && fe.CompletionDate.Date == DateTime.UtcNow.Date);

        if (finishedExercise == null)
        {
            return BadRequest("Exercise not completed for today.");
        }

        // Delete the finished exercise record
        _context.FinishedExercises.Remove(finishedExercise);
        await _context.SaveChangesAsync();
        return Ok();
    }
    
    [HttpGet("all-assigned")]
    public ActionResult<PaginatedResponse<ExercisePerDayViewDTO>> GetAllAssignedExercises([FromQuery] GetAllAssignedExercisesRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Unauthorized();
        }
        
        // Get all exercise plans for this patient (current and future)
        var query = _context.ExercisePlans
            .Where(ep => ep.PatientId == userId && ep.EndDate >= DateTime.UtcNow.Date)
            .Select(ep => new
            {
                ExercisePlan = ep,
                CompletedToday = (uint)(_context.FinishedExercises
                    .Where(fe => fe.ExercisePlanId == ep.Id && fe.CompletionDate.Date == DateTime.UtcNow.Date)
                    .Sum(fe => (long?)fe.CompletedFrequencyPerDay) ?? 0)
            })
            .Select(x => new ExercisesPerDayView
            {
                ExercisePlanId = x.ExercisePlan.Id,
                PatientId = x.ExercisePlan.PatientId,
                ExerciseId = x.ExercisePlan.Exercise.Id,
                Name = x.ExercisePlan.Exercise.Name,
                Description = x.ExercisePlan.Exercise.Description,
                VideoUrl = x.ExercisePlan.Exercise.VideoUrl,
                RevalidationDoctorId = x.ExercisePlan.RevalidationDoctorId,
                Date = DateTime.UtcNow.Date,
                Repetitions = x.ExercisePlan.Repetitions,
                Sets = x.ExercisePlan.Sets,
                FrequencyPerDay = x.ExercisePlan.FrequencyPerDay,
                Notes = x.ExercisePlan.Notes,
                StartDate = x.ExercisePlan.StartDate,
                EndDate = x.ExercisePlan.EndDate,
                FrequencyCompletedCount = x.CompletedToday,
                IsCompleted = x.CompletedToday >= x.ExercisePlan.FrequencyPerDay
            });

        // Apply status filter
        if (!string.IsNullOrEmpty(request.Status))
        {
            if (request.Status.Equals("completed", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(ep => ep.IsCompleted);
            }
            else if (request.Status.Equals("pending", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(ep => !ep.IsCompleted);
            }
        }

        // Sort by start date (oldest first)
        query = query.OrderBy(ep => ep.StartDate).ThenBy(ep => ep.ExercisePlanId);

        var response = new PaginatedResponse<ExercisesPerDayView>(query, request.PageNumber, request.PageSize).ToDto((epdv) => new ExercisePerDayViewDTO
        {
            ExercisePlanId = epdv.ExercisePlanId,
            PatientId = epdv.PatientId,
            ExerciseId = epdv.ExerciseId,
            Name = epdv.Name,
            Description = epdv.Description,
            VideoUrl = epdv.VideoUrl,
            RevalidationDoctorId = epdv.RevalidationDoctorId,
            Date = epdv.Date,
            Repetitions = epdv.Repetitions,
            Sets = epdv.Sets,
            FrequencyPerDay = epdv.FrequencyPerDay,
            Notes = epdv.Notes,
            StartDate = epdv.StartDate,
            EndDate = epdv.EndDate,
            FrequencyCompletedCount = epdv.FrequencyCompletedCount,
            IsCompleted = epdv.IsCompleted
        });
        return Ok(response);
    }
}