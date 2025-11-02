using FluentAssertions;
using RevaliNow.Server.Models;

namespace RevaliNow.Server.Tests.Models;

public class AppointmentModelTests
{
    [Fact]
    public void Appointment_Constructor_ShouldInitializeWithDefaultStatus()
    {
        // Act
        var appointment = new Appointment();

        // Assert
        appointment.Status.Should().Be("Scheduled");
    }

    [Fact]
    public void Appointment_ShouldAllowDateAssignment()
    {
        // Arrange
        var appointment = new Appointment();
        var testDate = DateTime.UtcNow.AddDays(5);

        // Act
        appointment.Date = testDate;

        // Assert
        appointment.Date.Should().Be(testDate);
    }

    [Fact]
    public void Appointment_ShouldAllowDurationAssignment()
    {
        // Arrange
        var appointment = new Appointment();
        uint duration = 45;

        // Act
        appointment.DurationInMinutes = duration;

        // Assert
        appointment.DurationInMinutes.Should().Be(duration);
    }

    [Fact]
    public void Appointment_ShouldAllowStatusChange()
    {
        // Arrange
        var appointment = new Appointment { Status = "Scheduled" };

        // Act
        appointment.Status = "Completed";

        // Assert
        appointment.Status.Should().Be("Completed");
    }

    [Fact]
    public void Appointment_ShouldStoreRelationships()
    {
        // Arrange
        var appointment = new Appointment
        {
            PatientId = "patient-123",
            RevalidationDoctorId = "doctor-456"
        };

        // Assert
        appointment.PatientId.Should().Be("patient-123");
        appointment.RevalidationDoctorId.Should().Be("doctor-456");
    }
}

public class NoteModelTests
{
    [Fact]
    public void Note_ShouldHaveContentProperty()
    {
        // Arrange
        var note = new Note { Content = "Test note content", PatientId = "patient-123" };

        // Assert
        note.Content.Should().Be("Test note content");
    }

    [Fact]
    public void Note_ShouldTrackCreatedAt()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var note = new Note { Content = "Test", CreatedAt = now, PatientId = "patient-123" };

        // Assert
        note.CreatedAt.Should().Be(now);
    }

    [Fact]
    public void Note_ShouldHavePatientId()
    {
        // Arrange
        var note = new Note { PatientId = "patient-123", Content = "Test" };

        // Assert
        note.PatientId.Should().Be("patient-123");
    }
}

public class ExerciseModelTests
{
    [Fact]
    public void Exercise_ShouldHaveNameProperty()
    {
        // Arrange
        var exercise = new Exercise 
        { 
            Name = "Push-ups",
            Description = "Upper body exercise",
            VideoUrl = "https://example.com/video.mp4"
        };

        // Assert
        exercise.Name.Should().Be("Push-ups");
    }

    [Fact]
    public void Exercise_ShouldHaveDescriptionProperty()
    {
        // Arrange
        var exercise = new Exercise 
        { 
            Name = "Push-ups",
            Description = "Upper body exercise",
            VideoUrl = "https://example.com/video.mp4"
        };

        // Assert
        exercise.Description.Should().Be("Upper body exercise");
    }

    [Fact]
    public void Exercise_ShouldHaveVideoUrlProperty()
    {
        // Arrange
        var exercise = new Exercise 
        { 
            Name = "Push-ups",
            Description = "Upper body exercise",
            VideoUrl = "https://example.com/video.mp4"
        };

        // Assert
        exercise.VideoUrl.Should().Be("https://example.com/video.mp4");
    }

    [Fact]
    public void Exercise_ShouldHaveIdProperty()
    {
        // Arrange
        var exercise = new Exercise 
        { 
            Id = 1,
            Name = "Push-ups",
            Description = "Upper body exercise",
            VideoUrl = "https://example.com/video.mp4"
        };

        // Assert
        exercise.Id.Should().Be(1);
    }
}
