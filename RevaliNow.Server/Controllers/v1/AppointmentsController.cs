using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using RevaliNow.Server.Application;
using RevaliNow.Server.DTO;
using RevaliNow.Server.Models;

namespace RevaliNow.Server.Controllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = nameof(ApplicationRoles.Patient))]
public class AppointmentsController: ControllerBase
{
    private readonly ILogger<AppointmentsController> _logger;
    private ApplicationDbContext _context;
    private UserManager<ApplicationUser> _userManager;
    
    
    public AppointmentsController(ILogger<AppointmentsController> logger, ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _logger = logger;
        _context = context;
        _userManager = userManager;
    }
    
    
    [HttpGet("next")]
    public async Task<ActionResult<AppointmentDTO>> GetNextAppointment()
    {
        var userId = _userManager.GetUserId(User);
        var nextAppointment = await _context.Appointments
            .Where(a => a.PatientId == userId && a.Date > DateTime.UtcNow)
            .Where(a => a.Status == "Scheduled")
            .OrderBy(a => a.Date)
            .FirstOrDefaultAsync();

        if (nextAppointment == null)
        {
            return NotFound();
        }

        var appointmentDto = new AppointmentDTO
        {
            Id = nextAppointment.Id,
            Date = nextAppointment.Date,
            DurationInMinutes = nextAppointment.DurationInMinutes,
            AppointmentType = nextAppointment.AppointmentType,
            PatientId = nextAppointment.PatientId,
            RevalidationDoctorId = nextAppointment.RevalidationDoctorId,
            Status = nextAppointment.Status
        };

        return Ok(appointmentDto);
    }

    [HttpGet("future")]
    public async Task<ActionResult<PaginatedResponse<AppointmentDTO>>> GetFutureAppointments([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Unauthorized();
        }

        var appointmentsQuery = _context.Appointments
            .Where(a => a.PatientId == userId && a.Date > DateTime.UtcNow)
            .Where(a => a.Status == "Scheduled")
            .OrderBy(a => a.Date);

        var paginatedAppointments = new PaginatedResponse<Appointment>(appointmentsQuery, pageNumber, pageSize)
            .ToDto(a => new AppointmentDTO
            {
                Id = a.Id,
                Date = a.Date,
                DurationInMinutes = a.DurationInMinutes,
                AppointmentType = a.AppointmentType,
                PatientId = a.PatientId,
                RevalidationDoctorId = a.RevalidationDoctorId,
                Status = a.Status
            });

        return Ok(paginatedAppointments);
    }

    [HttpGet("past")]
    public async Task<ActionResult<PaginatedResponse<AppointmentDTO>>> GetPastAppointments([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Unauthorized();
        }

        var appointmentsQuery = _context.Appointments
            .Where(a => a.PatientId == userId && a.Date <= DateTime.UtcNow)
            .OrderByDescending(a => a.Date);

        var paginatedAppointments = new PaginatedResponse<Appointment>(appointmentsQuery, pageNumber, pageSize)
            .ToDto(a => new AppointmentDTO
            {
                Id = a.Id,
                Date = a.Date,
                DurationInMinutes = a.DurationInMinutes,
                AppointmentType = a.AppointmentType,
                PatientId = a.PatientId,
                RevalidationDoctorId = a.RevalidationDoctorId,
                Status = a.Status
            });

        return Ok(paginatedAppointments);
    }
}