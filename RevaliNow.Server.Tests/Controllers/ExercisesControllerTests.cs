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

public class ExercisesControllerTests
{
    private readonly Mock<ILogger<ExercisesController>> _mockLogger;
    private readonly Mock<UserManager<ApplicationUser>> _mockUserManager;
    private readonly ApplicationDbContext _context;
    private readonly ExercisesController _controller;

    public ExercisesControllerTests()
    {
        _mockLogger = new Mock<ILogger<ExercisesController>>();
        _mockUserManager = CreateMockUserManager();
        _context = DbContextHelper.CreateInMemoryDbContext();
        _controller = new ExercisesController(_mockLogger.Object, _context, _mockUserManager.Object);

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
    public void GetToDoExercisesCurrentDay_WithValidRequest_ShouldReturnOkResult()
    {
        // Arrange
        var userId = "test-user-id";
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new GetToDoExercisesCurrentDayRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = _controller.GetToDoExercisesCurrentDay(request);

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
    }

    [Fact]
    public void GetToDoExercisesCurrentDay_WithNullUserId_ShouldReturnUnauthorized()
    {
        // Arrange
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns((string)null!);

        var request = new GetToDoExercisesCurrentDayRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = _controller.GetToDoExercisesCurrentDay(request);

        // Assert
        var unauthorizedResult = result.Result as UnauthorizedResult;
        unauthorizedResult.Should().NotBeNull();
    }

    [Fact]
    public void GetToDoExercisesCurrentDay_WithInvalidRequest_ShouldReturnBadRequest()
    {
        // Arrange
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns("test-user-id");

        _controller.ModelState.AddModelError("PageNumber", "Invalid page number");
        var request = new GetToDoExercisesCurrentDayRequest { PageNumber = -1, PageSize = 10 };

        // Act
        var result = _controller.GetToDoExercisesCurrentDay(request);

        // Assert
        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult.Should().NotBeNull();
    }

    [Fact]
    public void GetToDoExercisesCurrentDay_ReturnsPaginatedResponse()
    {
        // Arrange
        var userId = "test-user-id";
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new GetToDoExercisesCurrentDayRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = _controller.GetToDoExercisesCurrentDay(request);

        // Assert
        var okResult = result.Result as OkObjectResult;
        var response = okResult!.Value as PaginatedResponse<ExercisePerDayViewDTO>;
        
        response.Should().NotBeNull();
        response!.CurrentPage.Should().Be(1);
        response.PageSize.Should().Be(10);
    }

    [Fact]
    public async Task CompleteOneExerciseToday_WithNullUserId_ShouldReturnUnauthorized()
    {
        // Arrange
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns((string)null!);

        // Act
        var result = await _controller.CompleteOneExerciseToday(1);

        // Assert
        var unauthorizedResult = result as UnauthorizedResult;
        unauthorizedResult.Should().NotBeNull();
    }

    [Fact]
    public async Task CompleteOneExerciseToday_WithNonExistentExercise_ShouldReturnNotFound()
    {
        // Arrange
        var userId = "test-user-id";
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        // Act - No exercises added to DB, so this should return NotFound
        var result = await _controller.CompleteOneExerciseToday(999);

        // Assert
        var notFoundResult = result as NotFoundResult;
        notFoundResult.Should().NotBeNull();
    }

    [Fact]
    public void GetToDoExercisesCurrentDay_WithDifferentPageSizes_ShouldRespectPageSize()
    {
        // Arrange
        var userId = "test-user-id";
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new GetToDoExercisesCurrentDayRequest { PageNumber = 1, PageSize = 5 };

        // Act
        var result = _controller.GetToDoExercisesCurrentDay(request);

        // Assert
        var okResult = result.Result as OkObjectResult;
        var response = okResult!.Value as PaginatedResponse<ExercisePerDayViewDTO>;
        
        response!.PageSize.Should().Be(5);
    }

    [Fact]
    public void GetToDoExercisesCurrentDay_WithMultiplePages_ShouldHandlePagination()
    {
        // Arrange
        var userId = "test-user-id";
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new GetToDoExercisesCurrentDayRequest { PageNumber = 2, PageSize = 10 };

        // Act
        var result = _controller.GetToDoExercisesCurrentDay(request);

        // Assert
        var okResult = result.Result as OkObjectResult;
        var response = okResult!.Value as PaginatedResponse<ExercisePerDayViewDTO>;
        
        response!.CurrentPage.Should().Be(2);
    }

    private Mock<UserManager<ApplicationUser>> CreateMockUserManager()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        return new Mock<UserManager<ApplicationUser>>(
            store.Object, null, null, null, null, null, null, null, null);
    }
}
