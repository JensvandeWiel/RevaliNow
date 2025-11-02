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

public class PainIndicationsControllerTests
{
    private readonly Mock<ILogger<PainIndicationsController>> _mockLogger;
    private readonly Mock<UserManager<ApplicationUser>> _mockUserManager;
    private readonly ApplicationDbContext _context;
    private readonly PainIndicationsController _controller;

    public PainIndicationsControllerTests()
    {
        _mockLogger = new Mock<ILogger<PainIndicationsController>>();
        _mockUserManager = CreateMockUserManager();
        _context = DbContextHelper.CreateInMemoryDbContext();
        _controller = new PainIndicationsController(_mockLogger.Object, _context, _mockUserManager.Object);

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
    public void Get_WithValidData_ShouldReturnPaginatedPainIndications()
    {
        // Arrange
        var userId = "test-user-id";
        var painIndications = new List<PainIndication>
        {
            new() 
            { 
                Id = 1, 
                PatientId = userId, 
                PainLevel = 7, 
                Explanation = "Sharp pain in shoulder",
                CreatedAt = DateTime.UtcNow.AddHours(-2)
            },
            new() 
            { 
                Id = 2, 
                PatientId = userId, 
                PainLevel = 5, 
                Explanation = "Mild ache in knee",
                CreatedAt = DateTime.UtcNow.AddHours(-1)
            }
        };
        
        _context.PainIndications.AddRange(painIndications);
        _context.SaveChanges();

        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new GetPainIndicationsRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = _controller.Get(request);

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);

        var response = okResult.Value as PaginatedResponse<PainIndicationDTO>;
        response.Should().NotBeNull();
        response!.Items.Should().HaveCount(2);
        response.TotalItems.Should().Be(2);
    }

    [Fact]
    public void Get_ShouldReturnInDescendingOrderByCreatedAt()
    {
        // Arrange
        var userId = "test-user-id";
        var painIndications = new List<PainIndication>
        {
            new() 
            { 
                Id = 1, 
                PatientId = userId, 
                PainLevel = 7, 
                Explanation = "Sharp pain",
                CreatedAt = DateTime.UtcNow.AddHours(-2)
            },
            new() 
            { 
                Id = 2, 
                PatientId = userId, 
                PainLevel = 5, 
                Explanation = "Mild ache",
                CreatedAt = DateTime.UtcNow.AddHours(-1)
            }
        };
        
        _context.PainIndications.AddRange(painIndications);
        _context.SaveChanges();

        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new GetPainIndicationsRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = _controller.Get(request);

        // Assert
        var okResult = result.Result as OkObjectResult;
        var response = okResult!.Value as PaginatedResponse<PainIndicationDTO>;

        response!.Items[0].CreatedAt.Should().BeAfter(response.Items[1].CreatedAt);
        response.Items[0].PainLevel.Should().Be(5);
        response.Items[1].PainLevel.Should().Be(7);
    }

    [Fact]
    public void Get_OnlyReturnsCurrentUserPainIndications()
    {
        // Arrange
        var userId1 = "user-1";
        var userId2 = "user-2";
        var painIndications = new List<PainIndication>
        {
            new() 
            { 
                Id = 1, 
                PatientId = userId1, 
                PainLevel = 7, 
                Explanation = "User 1 pain",
                CreatedAt = DateTime.UtcNow
            },
            new() 
            { 
                Id = 2, 
                PatientId = userId2, 
                PainLevel = 5, 
                Explanation = "User 2 pain",
                CreatedAt = DateTime.UtcNow
            }
        };
        
        _context.PainIndications.AddRange(painIndications);
        _context.SaveChanges();

        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId1);

        var request = new GetPainIndicationsRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = _controller.Get(request);

        // Assert
        var okResult = result.Result as OkObjectResult;
        var response = okResult!.Value as PaginatedResponse<PainIndicationDTO>;

        response!.Items.Should().HaveCount(1);
        response.Items[0].PatientId.Should().Be(userId1);
    }

    [Fact]
    public void Get_WithPagination_ShouldReturnCorrectPage()
    {
        // Arrange
        var userId = "test-user-id";
        var painIndications = Enumerable.Range(1, 25).Select(i => new PainIndication
        {
            Id = i,
            PatientId = userId,
            PainLevel = i % 10,
            Explanation = $"Pain {i}",
            CreatedAt = DateTime.UtcNow.AddHours(-i)
        }).ToList();
        
        _context.PainIndications.AddRange(painIndications);
        _context.SaveChanges();

        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new GetPainIndicationsRequest { PageNumber = 2, PageSize = 10 };

        // Act
        var result = _controller.Get(request);

        // Assert
        var okResult = result.Result as OkObjectResult;
        var response = okResult!.Value as PaginatedResponse<PainIndicationDTO>;

        response!.Items.Should().HaveCount(10);
        response.CurrentPage.Should().Be(2);
        response.TotalPages.Should().Be(3);
    }

    [Fact]
    public void Get_WithNullUserId_ShouldReturnUnauthorized()
    {
        // Arrange
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns((string)null!);

        var request = new GetPainIndicationsRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = _controller.Get(request);

        // Assert
        var unauthorizedResult = result.Result as UnauthorizedResult;
        unauthorizedResult.Should().NotBeNull();
    }

    [Fact]
    public void Get_WithInvalidRequest_ShouldReturnBadRequest()
    {
        // Arrange
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns("test-user-id");

        _controller.ModelState.AddModelError("PageNumber", "Invalid page number");
        var request = new GetPainIndicationsRequest { PageNumber = -1, PageSize = 10 };

        // Act
        var result = _controller.Get(request);

        // Assert
        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult.Should().NotBeNull();
    }

    [Fact]
    public void Get_WithNoPainIndications_ShouldReturnEmptyList()
    {
        // Arrange
        var userId = "test-user-id";
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new GetPainIndicationsRequest { PageNumber = 1, PageSize = 10 };

        // Act
        var result = _controller.Get(request);

        // Assert
        var okResult = result.Result as OkObjectResult;
        var response = okResult!.Value as PaginatedResponse<PainIndicationDTO>;

        response!.Items.Should().BeEmpty();
        response.TotalItems.Should().Be(0);
    }

    [Fact]
    public async Task Create_WithValidData_ShouldCreatePainIndication()
    {
        // Arrange
        var userId = "test-user-id";
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new CreatePainIndicationRequest 
        { 
            PainLevel = 7, 
            Explanation = "Sharp pain in shoulder" 
        };

        // Act
        var result = await _controller.Create(request);

        // Assert
        var createdResult = result.Result as CreatedAtActionResult;
        createdResult.Should().NotBeNull();
        createdResult!.ActionName.Should().Be(nameof(_controller.Get));
        createdResult.StatusCode.Should().Be(201);

        var returnedDto = createdResult.Value as PainIndicationDTO;
        returnedDto.Should().NotBeNull();
        returnedDto!.PatientId.Should().Be(userId);
        returnedDto.PainLevel.Should().Be(7);
        returnedDto.Explanation.Should().Be("Sharp pain in shoulder");
    }

    [Fact]
    public async Task Create_WithEmptyExplanation_ShouldStoreAsNull()
    {
        // Arrange
        var userId = "test-user-id";
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new CreatePainIndicationRequest 
        { 
            PainLevel = 5, 
            Explanation = "" 
        };

        // Act
        var result = await _controller.Create(request);

        // Assert
        var createdResult = result.Result as CreatedAtActionResult;
        var returnedDto = createdResult!.Value as PainIndicationDTO;

        returnedDto!.Explanation.Should().BeNull();
    }

    [Fact]
    public async Task Create_WithNullExplanation_ShouldStoreAsNull()
    {
        // Arrange
        var userId = "test-user-id";
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new CreatePainIndicationRequest 
        { 
            PainLevel = 5, 
            Explanation = null 
        };

        // Act
        var result = await _controller.Create(request);

        // Assert
        var createdResult = result.Result as CreatedAtActionResult;
        var returnedDto = createdResult!.Value as PainIndicationDTO;

        returnedDto!.Explanation.Should().BeNull();
    }

    [Fact]
    public async Task Create_WithNullUserId_ShouldReturnUnauthorized()
    {
        // Arrange
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns((string)null!);

        var request = new CreatePainIndicationRequest 
        { 
            PainLevel = 7, 
            Explanation = "Sharp pain" 
        };

        // Act
        var result = await _controller.Create(request);

        // Assert
        var unauthorizedResult = result.Result as UnauthorizedResult;
        unauthorizedResult.Should().NotBeNull();
    }

    [Fact]
    public async Task Create_WithInvalidRequest_ShouldReturnBadRequest()
    {
        // Arrange
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns("test-user-id");

        _controller.ModelState.AddModelError("PainLevel", "Invalid pain level");
        var request = new CreatePainIndicationRequest 
        { 
            PainLevel = -1, 
            Explanation = "Invalid" 
        };

        // Act
        var result = await _controller.Create(request);

        // Assert
        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult.Should().NotBeNull();
    }

    [Fact]
    public async Task Create_ShouldSavePainIndicationToDatabase()
    {
        // Arrange
        var userId = "test-user-id";
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new CreatePainIndicationRequest 
        { 
            PainLevel = 8, 
            Explanation = "Severe pain" 
        };

        // Act
        await _controller.Create(request);

        // Assert
        var savedPainIndications = _context.PainIndications.Where(pi => pi.PatientId == userId).ToList();
        savedPainIndications.Should().HaveCount(1);
        savedPainIndications[0].PainLevel.Should().Be(8);
        savedPainIndications[0].Explanation.Should().Be("Severe pain");
    }

    [Fact]
    public async Task Create_ShouldSetCreatedAtToUtcNow()
    {
        // Arrange
        var userId = "test-user-id";
        var beforeCreate = DateTime.UtcNow;
        
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request = new CreatePainIndicationRequest 
        { 
            PainLevel = 7, 
            Explanation = "Pain" 
        };

        // Act
        await _controller.Create(request);
        var afterCreate = DateTime.UtcNow;

        // Assert
        var savedPainIndication = _context.PainIndications.FirstOrDefault(pi => pi.PatientId == userId);
        savedPainIndication!.CreatedAt.Should().BeOnOrAfter(beforeCreate);
        savedPainIndication.CreatedAt.Should().BeOnOrBefore(afterCreate.AddSeconds(1));
    }

    [Fact]
    public async Task Create_WithMultipleCreates_ShouldCreateSeparateRecords()
    {
        // Arrange
        var userId = "test-user-id";
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        var request1 = new CreatePainIndicationRequest { PainLevel = 5, Explanation = "Pain 1" };
        var request2 = new CreatePainIndicationRequest { PainLevel = 7, Explanation = "Pain 2" };

        // Act
        await _controller.Create(request1);
        await _controller.Create(request2);

        // Assert
        var savedPainIndications = _context.PainIndications.Where(pi => pi.PatientId == userId).ToList();
        savedPainIndications.Should().HaveCount(2);
        savedPainIndications.Should().Contain(pi => pi.PainLevel == 5);
        savedPainIndications.Should().Contain(pi => pi.PainLevel == 7);
    }

    private Mock<UserManager<ApplicationUser>> CreateMockUserManager()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        return new Mock<UserManager<ApplicationUser>>(
            store.Object, null, null, null, null, null, null, null, null);
    }
}

