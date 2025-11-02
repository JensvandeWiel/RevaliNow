using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RevaliNow.Server.Application;
using RevaliNow.Server.Controllers.v1;
using RevaliNow.Server.DTO;
using RevaliNow.Server.Models;
using RevaliNow.Server.Tests.Helpers;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace RevaliNow.Server.Tests.Controllers;

public class AppointmentsControllerTests
{
    private readonly Mock<ILogger<AppointmentsController>> _mockLogger;
    private readonly Mock<UserManager<ApplicationUser>> _mockUserManager;
    private readonly ApplicationDbContext _context;
    private readonly AppointmentsController _controller;

    public AppointmentsControllerTests()
    {
        _mockLogger = new Mock<ILogger<AppointmentsController>>();
        _mockUserManager = CreateMockUserManager();
        _context = DbContextHelper.CreateInMemoryDbContext();
        _controller = new AppointmentsController(_mockLogger.Object, _context, _mockUserManager.Object);
        
        // Setup the controller context with a mock user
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
    public async Task GetNextAppointment_WithFutureAppointment_ShouldReturnAppointmentDTO()
    {
        // Arrange
        var userId = "test-user-id";
        var futureDate = DateTime.UtcNow.AddDays(7);
        var appointment = new Appointment
        {
            Id = 1,
            Date = futureDate,
            DurationInMinutes = 30,
            AppointmentType = "Controle",
            PatientId = userId,
            RevalidationDoctorId = "doctor-id",
            Status = "Scheduled"
        };
        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        // Act
        var result = await _controller.GetNextAppointment();

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        
        var returnedDto = okResult.Value as AppointmentDTO;
        returnedDto.Should().NotBeNull();
        returnedDto!.Id.Should().Be(1);
        returnedDto.AppointmentType.Should().Be("Controle");
        returnedDto.Status.Should().Be("Scheduled");
    }

    [Fact]
    public async Task GetNextAppointment_WithoutFutureAppointment_ShouldReturnNotFound()
    {
        // Arrange
        var userId = "test-user-id";
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        // Act
        var result = await _controller.GetNextAppointment();

        // Assert
        var notFoundResult = result.Result as NotFoundResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult!.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task GetNextAppointment_WithPastAppointment_ShouldReturnNotFound()
    {
        // Arrange
        var userId = "test-user-id";
        var pastDate = DateTime.UtcNow.AddDays(-7);
        var appointment = new Appointment
        {
            Id = 1,
            Date = pastDate,
            DurationInMinutes = 30,
            AppointmentType = "Controle",
            PatientId = userId,
            RevalidationDoctorId = "doctor-id",
            Status = "Scheduled"
        };
        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        // Act
        var result = await _controller.GetNextAppointment();

        // Assert
        var notFoundResult = result.Result as NotFoundResult;
        notFoundResult.Should().NotBeNull();
    }

    [Fact]
    public async Task GetFutureAppointments_WithValidData_ShouldReturnPaginatedAppointments()
    {
        // Arrange
        var userId = "test-user-id";
        var appointments = new List<Appointment>
        {
            new() { Id = 1, Date = DateTime.UtcNow.AddDays(1), DurationInMinutes = 30, 
                    AppointmentType = "Controle", PatientId = userId, RevalidationDoctorId = "doctor-1", Status = "Scheduled" },
            new() { Id = 2, Date = DateTime.UtcNow.AddDays(5), DurationInMinutes = 45, 
                    AppointmentType = "Controle", PatientId = userId, RevalidationDoctorId = "doctor-2", Status = "Scheduled" }
        };
        _context.Appointments.AddRange(appointments);
        await _context.SaveChangesAsync();

        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        // Act
        var result = await _controller.GetFutureAppointments(1, 10);

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);

        var response = okResult.Value as PaginatedResponse<AppointmentDTO>;
        response.Should().NotBeNull();
        response!.Items.Should().HaveCount(2);
        response.TotalItems.Should().Be(2);
    }

    [Fact]
    public async Task GetFutureAppointments_ShouldSortByDate()
    {
        // Arrange
        var userId = "test-user-id";
        var appointments = new List<Appointment>
        {
            new() { Id = 1, Date = DateTime.UtcNow.AddDays(10), DurationInMinutes = 30, 
                    AppointmentType = "Controle", PatientId = userId, RevalidationDoctorId = "doctor-1", Status = "Scheduled" },
            new() { Id = 2, Date = DateTime.UtcNow.AddDays(5), DurationInMinutes = 45, 
                    AppointmentType = "Controle", PatientId = userId, RevalidationDoctorId = "doctor-2", Status = "Scheduled" }
        };
        _context.Appointments.AddRange(appointments);
        await _context.SaveChangesAsync();

        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        // Act
        var result = await _controller.GetFutureAppointments(1, 10);

        // Assert
        var okResult = result.Result as OkObjectResult;
        var response = okResult!.Value as PaginatedResponse<AppointmentDTO>;
        
        response!.Items[0].Date.Should().BeBefore(response.Items[1].Date);
    }

    [Fact]
    public async Task GetPastAppointments_WithValidData_ShouldReturnPaginatedAppointments()
    {
        // Arrange
        var userId = "test-user-id";
        var appointments = new List<Appointment>
        {
            new() { Id = 1, Date = DateTime.UtcNow.AddDays(-5), DurationInMinutes = 30, 
                    AppointmentType = "Controle", PatientId = userId, RevalidationDoctorId = "doctor-1", Status = "Completed" },
            new() { Id = 2, Date = DateTime.UtcNow.AddDays(-10), DurationInMinutes = 45, 
                    AppointmentType = "Controle", PatientId = userId, RevalidationDoctorId = "doctor-2", Status = "Completed" }
        };
        _context.Appointments.AddRange(appointments);
        await _context.SaveChangesAsync();

        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        // Act
        var result = await _controller.GetPastAppointments(1, 10);

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);

        var response = okResult.Value as PaginatedResponse<AppointmentDTO>;
        response.Should().NotBeNull();
        response!.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetPastAppointments_ShouldReturnInDescendingOrder()
    {
        // Arrange
        var userId = "test-user-id";
        var appointments = new List<Appointment>
        {
            new() { Id = 1, Date = DateTime.UtcNow.AddDays(-5), DurationInMinutes = 30, 
                    AppointmentType = "Controle", PatientId = userId, RevalidationDoctorId = "doctor-1", Status = "Completed" },
            new() { Id = 2, Date = DateTime.UtcNow.AddDays(-10), DurationInMinutes = 45, 
                    AppointmentType = "Controle", PatientId = userId, RevalidationDoctorId = "doctor-2", Status = "Completed" }
        };
        _context.Appointments.AddRange(appointments);
        await _context.SaveChangesAsync();

        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns(userId);

        // Act
        var result = await _controller.GetPastAppointments(1, 10);

        // Assert
        var okResult = result.Result as OkObjectResult;
        var response = okResult!.Value as PaginatedResponse<AppointmentDTO>;
        
        response!.Items[0].Date.Should().BeAfter(response.Items[1].Date);
    }

    [Fact]
    public async Task GetFutureAppointments_WithNullUserId_ShouldReturnUnauthorized()
    {
        // Arrange
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns((string)null!);

        // Act
        var result = await _controller.GetFutureAppointments(1, 10);

        // Assert
        var unauthorizedResult = result.Result as UnauthorizedResult;
        unauthorizedResult.Should().NotBeNull();
    }

    [Fact]
    public async Task GetPastAppointments_WithNullUserId_ShouldReturnUnauthorized()
    {
        // Arrange
        _mockUserManager.Setup(um => um.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns((string)null!);

        // Act
        var result = await _controller.GetPastAppointments(1, 10);

        // Assert
        var unauthorizedResult = result.Result as UnauthorizedResult;
        unauthorizedResult.Should().NotBeNull();
    }

    private Mock<UserManager<ApplicationUser>> CreateMockUserManager()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        return new Mock<UserManager<ApplicationUser>>(
            store.Object, null, null, null, null, null, null, null, null);
    }
}
