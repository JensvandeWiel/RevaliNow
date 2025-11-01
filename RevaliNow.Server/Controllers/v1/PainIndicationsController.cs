using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Extensions;
using RevaliNow.Server.Application;
using RevaliNow.Server.DTO;
using RevaliNow.Server.Models;
using RevaliNow.Server.Requests;

namespace RevaliNow.Server.Controllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Roles = nameof(ApplicationRoles.Patient))]
public class PainIndicationsController: ControllerBase
{
    private readonly ILogger<PainIndicationsController> _logger;
    private ApplicationDbContext _context;
    private UserManager<ApplicationUser> _userManager;

    public PainIndicationsController(ILogger<PainIndicationsController> logger, ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _logger = logger;
        _context = context;
        _userManager = userManager;
    }

    /// <summary>
    /// Returns a paginated list of pain indications for the authenticated patient ordered from newest to oldest.
    /// </summary>
    [HttpGet]
    public ActionResult<PaginatedResponse<PainIndicationDTO>> Get(GetPainIndicationsRequest request)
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
        
        var query = _context.PainIndications.Where((pi) => pi.PatientId == userId)
            .OrderByDescending(pi => pi.CreatedAt);
        var response = new PaginatedResponse<PainIndication>(query, request.PageNumber, request.PageSize).ToDto((pi) => new PainIndicationDTO
        {
            Id = pi.Id,
            CreatedAt = pi.CreatedAt,
            PainLevel = pi.PainLevel,
            Explanation = pi.Explanation,
            PatientId = pi.PatientId
        });
        return Ok(response);
    }

    /// <summary>
    /// Creates a new pain indication for the authenticated patient.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<PainIndicationDTO>> Create([FromBody] CreatePainIndicationRequest request)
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
        
        if (request.Explanation == "")
        {
            request.Explanation = null;
        }

        var painIndication = new PainIndication
        {
            PatientId = userId,
            PainLevel = request.PainLevel,
            Explanation = request.Explanation,
            CreatedAt = DateTime.UtcNow
        };

        _context.PainIndications.Add(painIndication);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = painIndication.Id }, new PainIndicationDTO
        {
            Id = painIndication.Id,
            CreatedAt = painIndication.CreatedAt,
            PainLevel = painIndication.PainLevel,
            Explanation = painIndication.Explanation,
            PatientId = painIndication.PatientId
        });
    }
}