using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RevaliNow.Server.Application;
using RevaliNow.Server.Controllers.v1;
using RevaliNow.Server.DTO;
using RevaliNow.Server.Models;
using RevaliNow.Server.Requests;
using RevaliNow.Server.Tests.Helpers;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace RevaliNow.Server.Tests.Controllers;

public class NotesControllerTests
{
    private readonly Mock<ILogger<NotesController>> _mockLogger;
    private readonly Mock<UserManager<ApplicationUser>> _mockUserManager;
    private readonly ApplicationDbContext _context;
    private readonly NotesController _controller;

    public NotesControllerTests()
    {
        _mockLogger = new Mock<ILogger<NotesController>>();
        _mockUserManager = CreateMockUserManager();
        _context = DbContextHelper.CreateInMemoryDbContext();
        _controller = new NotesController(_context, _mockUserManager.Object, _mockLogger.Object);

        var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier, "test-user-id")
        }, "mock"));
        _controller.ControllerContext = new ControllerContext()
        {
            HttpContext = new DefaultHttpContext() { User = user }
        };
    }

    [Fact]
    public async Task GetNotesForCurrentUserAsync_WithValidData_ShouldReturnNotes()
    {
        // Arrange
        var userId = "test-user-id";
        var notes = new List<Note>
        {
            new() { Id = 1, PatientId = userId, Content = "First note", CreatedAt = DateTime.UtcNow.AddHours(-2) },
            new() { Id = 2, PatientId = userId, Content = "Second note", CreatedAt = DateTime.UtcNow.AddHours(-1) }
        };
        _context.Notes.AddRange(notes);
        await _context.SaveChangesAsync();

        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new GetNotesRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = await _controller.GetNotesForCurrentUserAsync(request);

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);

        var response = okResult.Value as PaginatedResponse<NoteDTO>;
        response.Should().NotBeNull();
        response!.Items.Should().HaveCount(2);
        response.TotalItems.Should().Be(2);
    }

    [Fact]
    public async Task GetNotesForCurrentUserAsync_ShouldReturnInDescendingOrder()
    {
        // Arrange
        var userId = "test-user-id";
        var notes = new List<Note>
        {
            new() { Id = 1, PatientId = userId, Content = "First note", CreatedAt = DateTime.UtcNow.AddHours(-2) },
            new() { Id = 2, PatientId = userId, Content = "Second note", CreatedAt = DateTime.UtcNow.AddHours(-1) }
        };
        _context.Notes.AddRange(notes);
        await _context.SaveChangesAsync();

        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new GetNotesRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = await _controller.GetNotesForCurrentUserAsync(request);

        // Assert
        var okResult = result.Result as OkObjectResult;
        var response = okResult!.Value as PaginatedResponse<NoteDTO>;

        response!.Items[0].CreatedAt.Should().BeAfter(response.Items[1].CreatedAt);
    }

    [Fact]
    public async Task GetNotesForCurrentUserAsync_WithNullUserId_ShouldReturnUnauthorized()
    {
        // Arrange
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns((string)null!);

        var request = new GetNotesRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = await _controller.GetNotesForCurrentUserAsync(request);

        // Assert
        var unauthorizedResult = result.Result as UnauthorizedResult;
        unauthorizedResult.Should().NotBeNull();
    }

    [Fact]
    public async Task GetNotesForCurrentUserAsync_WithPagination_ShouldReturnCorrectPage()
    {
        // Arrange
        var userId = "test-user-id";
        var notes = Enumerable.Range(1, 25).Select(i => new Note
        {
            Id = i,
            PatientId = userId,
            Content = $"Note {i}",
            CreatedAt = DateTime.UtcNow.AddHours(-i)
        }).ToList();
        _context.Notes.AddRange(notes);
        await _context.SaveChangesAsync();

        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new GetNotesRequest { PageNumber = 2, PageSize = 10 };

        // Act
        var result = await _controller.GetNotesForCurrentUserAsync(request);

        // Assert
        var okResult = result.Result as OkObjectResult;
        var response = okResult!.Value as PaginatedResponse<NoteDTO>;

        response!.Items.Should().HaveCount(10);
        response.CurrentPage.Should().Be(2);
        response.TotalPages.Should().Be(3);
    }

    [Fact]
    public async Task GetNotesForCurrentUserAsync_WithNoNotes_ShouldReturnEmptyList()
    {
        // Arrange
        var userId = "test-user-id";
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new GetNotesRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = await _controller.GetNotesForCurrentUserAsync(request);

        // Assert
        var okResult = result.Result as OkObjectResult;
        var response = okResult!.Value as PaginatedResponse<NoteDTO>;

        response!.Items.Should().BeEmpty();
        response.TotalItems.Should().Be(0);
    }

    [Fact]
    public async Task GetNotesForCurrentUserAsync_OnlyReturnsCurrentUserNotes()
    {
        // Arrange
        var userId1 = "test-user-id";
        var userId2 = "other-user-id";
        var notes = new List<Note>
        {
            new() { Id = 1, PatientId = userId1, Content = "User 1 note", CreatedAt = DateTime.UtcNow },
            new() { Id = 2, PatientId = userId2, Content = "User 2 note", CreatedAt = DateTime.UtcNow }
        };
        _context.Notes.AddRange(notes);
        await _context.SaveChangesAsync();

        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId1);

        var request = new GetNotesRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = await _controller.GetNotesForCurrentUserAsync(request);

        // Assert
        var okResult = result.Result as OkObjectResult;
        var response = okResult!.Value as PaginatedResponse<NoteDTO>;

        response!.Items.Should().HaveCount(1);
        response.Items[0].Content.Should().Be("User 1 note");
    }

    private Mock<UserManager<ApplicationUser>> CreateMockUserManager()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        return new Mock<UserManager<ApplicationUser>>(
            store.Object, null, null, null, null, null, null, null, null);
    }
}
