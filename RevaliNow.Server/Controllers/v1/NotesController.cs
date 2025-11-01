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
public class NotesController: ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<NotesController> _logger;
    public NotesController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        ILogger<NotesController> logger)
    {
        _context = context;
        _userManager = userManager;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<NoteDTO>>> GetNotesForCurrentUserAsync(GetNotesRequest request)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Unauthorized();
        }

        var notesQuery = _context.Notes
            .Where(n => n.PatientId == userId)
            .OrderByDescending(n => n.CreatedAt);

        var paginatedNotes = new PaginatedResponse<Note>(notesQuery, request.PageNumber, request.PageSize)
            .ToDto(n => new NoteDTO
            {
                Id = n.Id,
                CreatedAt = n.CreatedAt,
                Content = n.Content
            });
        return Ok(paginatedNotes);
    }
    
    [HttpPost]
    public async Task<ActionResult<NoteDTO>> CreateNoteForCurrentUserAsync([FromBody]CreateNoteRequest request)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Unauthorized();
        }

        var note = new Note
        {
            PatientId = userId,
            CreatedAt = DateTime.UtcNow,
            Content = request.Content
        };

        _context.Notes.Add(note);
        await _context.SaveChangesAsync();

        return Created();
    }
    
    [HttpPut("{id}")]
    public async Task<ActionResult<NoteDTO>> UpdateNoteForCurrentUserAsync(int id, [FromBody]UpdateNoteRequest request)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Unauthorized();
        }

        var note = await _context.Notes.Where(n => n.PatientId == userId).FirstOrDefaultAsync(n => n.Id == id);
        if (note == null)
        {
            return NotFound();
        }

        note.Content = request.Content;
        await _context.SaveChangesAsync();

        return Ok(new NoteDTO
        {
            Id = note.Id,
            CreatedAt = note.CreatedAt,
            Content = note.Content
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNoteForCurrentUserAsync(int id)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Unauthorized();
        }

        var note = await _context.Notes.Where(n => n.PatientId == userId).FirstOrDefaultAsync(n => n.Id == id);
        if (note == null)
        {
            return NotFound();
        }

        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}