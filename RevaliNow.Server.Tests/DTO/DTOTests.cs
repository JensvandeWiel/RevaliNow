using FluentAssertions;
using RevaliNow.Server.DTO;

namespace RevaliNow.Server.Tests.DTO;

public class AppointmentDTOTests
{
    [Fact]
    public void AppointmentDTO_ShouldMapAllProperties()
    {
        // Arrange
        var dto = new AppointmentDTO
        {
            Id = 1,
            Date = DateTime.UtcNow.AddDays(5),
            DurationInMinutes = 30,
            AppointmentType = "Follow-up",
            PatientId = "patient-123",
            RevalidationDoctorId = "doctor-456",
            Status = "Scheduled"
        };

        // Assert
        dto.Id.Should().Be(1);
        dto.DurationInMinutes.Should().Be(30u);
        dto.AppointmentType.Should().Be("Follow-up");
        dto.PatientId.Should().Be("patient-123");
        dto.RevalidationDoctorId.Should().Be("doctor-456");
        dto.Status.Should().Be("Scheduled");
    }

    [Fact]
    public void AppointmentDTO_ShouldHaveDateProperty()
    {
        // Arrange
        var testDate = DateTime.UtcNow.AddDays(5);
        var dto = new AppointmentDTO { Date = testDate };

        // Assert
        dto.Date.Should().Be(testDate);
    }
}

public class NoteDTOTests
{
    [Fact]
    public void NoteDTO_ShouldMapAllProperties()
    {
        // Arrange
        var createdAt = DateTime.UtcNow;
        var dto = new NoteDTO
        {
            Id = 1,
            CreatedAt = createdAt,
            Content = "Test note"
        };

        // Assert
        dto.Id.Should().Be(1);
        dto.CreatedAt.Should().Be(createdAt);
        dto.Content.Should().Be("Test note");
    }
}

public class ExercisePerDayViewDTOTests
{
    [Fact]
    public void ExercisePerDayViewDTO_ShouldHaveAllProperties()
    {
        // Arrange
        var dto = new ExercisePerDayViewDTO
        {
            ExercisePlanId = 1,
            PatientId = "patient-123",
            ExerciseId = 2,
            Name = "Push-ups",
            Description = "Upper body exercise",
            VideoUrl = "https://example.com/video.mp4",
            RevalidationDoctorId = "doctor-456",
            FrequencyPerDay = 3,
            FrequencyCompletedCount = 1,
            IsCompleted = false
        };

        // Assert
        dto.ExercisePlanId.Should().Be(1);
        dto.PatientId.Should().Be("patient-123");
        dto.ExerciseId.Should().Be(2);
        dto.Name.Should().Be("Push-ups");
        dto.Description.Should().Be("Upper body exercise");
        dto.VideoUrl.Should().Be("https://example.com/video.mp4");
        dto.RevalidationDoctorId.Should().Be("doctor-456");
        dto.FrequencyPerDay.Should().Be(3);
        dto.FrequencyCompletedCount.Should().Be(1);
        dto.IsCompleted.Should().BeFalse();
    }
}

public class PainIndicationDTOTests
{
    [Fact]
    public void PainIndicationDTO_ShouldMapAllProperties()
    {
        // Arrange
        var createdAt = DateTime.UtcNow;
        var dto = new PainIndicationDTO
        {
            Id = 1,
            PatientId = "patient-123",
            PainLevel = 7,
            Explanation = "Sharp pain during movement",
            CreatedAt = createdAt
        };

        // Assert
        dto.Id.Should().Be(1);
        dto.PatientId.Should().Be("patient-123");
        dto.PainLevel.Should().Be(7);
        dto.Explanation.Should().Be("Sharp pain during movement");
        dto.CreatedAt.Should().Be(createdAt);
    }
}
