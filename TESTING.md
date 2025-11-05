# RevaliNow Testing Guide

This document provides an overview of the test suites for the RevaliNow project, including both backend (.NET/C#) and frontend (Vue 3) tests.

## Backend Tests (RevaliNow.Server.Tests)

The backend test suite uses **xUnit** as the testing framework with **Moq** for mocking and **FluentAssertions** for readable assertions.

### Test Structure

```
RevaliNow.Server.Tests/
├── Application/
│   └── PaginatedResponseTests.cs
├── Controllers/
│   ├── AppointmentsControllerTests.cs
│   ├── NotesControllerTests.cs
│   ├── ExercisesControllerTests.cs
│   └── PainIndicationsControllerTests.cs
├── DTO/
│   └── DTOTests.cs
├── Models/
│   └── ModelsTests.cs
└── Helpers/
    └── DbContextHelper.cs
```

### Running Backend Tests

```bash
# Run all backend tests
dotnet test RevaliNow.Server.Tests

# Run specific test class
dotnet test RevaliNow.Server.Tests --filter "ClassName=AppointmentsControllerTests"

# Run with verbose output
dotnet test RevaliNow.Server.Tests --verbosity detailed

# Generate coverage report
dotnet test RevaliNow.Server.Tests /p:CollectCoverage=true /p:CoverageFormat=opencover
```

### Test Coverage

#### PaginatedResponseTests.cs
- Constructor with valid data
- Pagination calculation (pages, items per page)
- Second page pagination (skip/take logic)
- Last page handling with remaining items
- Empty queryable handling
- Default pagination values
- DTO mapping

#### AppointmentsControllerTests.cs
Tests for the `/api/v1/Appointments` endpoints:
- **GetNextAppointment()** - Returns next scheduled appointment
  - Success case with future appointment
  - Not found when no future appointments
  - Ignores past appointments
  - Ignores cancelled appointments
  
- **GetFutureAppointments()** - Returns paginated future appointments
  - Valid data retrieval
  - Sorting by date (ascending)
  - Pagination handling
  - Authorization checks

- **GetPastAppointments()** - Returns paginated past appointments
  - Valid data retrieval
  - Sorting by date (descending)
  - Pagination handling
  - Authorization checks

#### NotesControllerTests.cs
Tests for the `/api/v1/Notes` endpoints:
- Retrieves notes for current user
- Returns in descending order by creation date
- Handles pagination correctly
- Filters by current user only
- Returns empty list when no notes exist
- Handles authorization (null user ID)

#### ExercisesControllerTests.cs
Tests for the `/api/v1/Exercises` endpoints:
- **GetToDoExercisesCurrentDay()** - Returns today's incomplete exercises
  - Valid request returns OK result
  - Null user ID returns Unauthorized
  - Invalid request returns BadRequest
  - Returns paginated response with correct page size
  - Respects pagination settings (different page sizes)
  - Handles multiple pages correctly

- **CompleteOneExerciseToday()** - Marks exercise as completed
  - Null user ID returns Unauthorized
  - Non-existent exercise returns NotFound

#### PainIndicationsControllerTests.cs
Tests for the `/api/v1/PainIndications` endpoints:
- **Get()** - Returns paginated pain indications
  - Valid data retrieval
  - Returns in descending order by creation date (newest first)
  - Filters by current user only
  - Pagination handling with correct page count
  - Null user ID returns Unauthorized
  - Invalid request returns BadRequest
  - Returns empty list when no pain indications exist

- **Create()** - Creates new pain indication
  - Success case with valid data creates record (201 Created)
  - Empty explanation is stored as null
  - Null explanation is stored as null
  - Null user ID returns Unauthorized
  - Invalid request returns BadRequest
  - Saves pain indication to database correctly
  - Sets CreatedAt timestamp to UTC now
  - Supports multiple creates with separate records

#### ModelsTests.cs
Tests for domain models:
- **AppointmentModel** - Default status, property assignments
- **NoteModel** - Content storage, creation timestamp tracking
- **ExerciseModel** - Name, description, video URL properties

#### DTOTests.cs
Tests for data transfer objects:
- **AppointmentDTO** - All properties map correctly
- **NoteDTO** - All properties map correctly
- **ExercisePerDayViewDTO** - All properties map correctly
- **PainIndicationDTO** - All properties map correctly

### Test Helpers

#### DbContextHelper.cs
Provides utilities for creating in-memory database contexts for testing:
- `CreateInMemoryDbContext()` - Creates unique in-memory DB with random name
- `CreateInMemoryDbContext(string databaseName)` - Creates named in-memory DB

Usage:
```csharp
var context = DbContextHelper.CreateInMemoryDbContext();
// Use context for testing
```

### Mock Setup Pattern

The tests use Moq to mock UserManager:
```csharp
private Mock<UserManager<ApplicationUser>> CreateMockUserManager()
{
    var store = new Mock<IUserStore<ApplicationUser>>();
    return new Mock<UserManager<ApplicationUser>>(
        store.Object, null, null, null, null, null, null, null, null);
}
```

## Best Practices

### Backend
1. **Isolation**: Use in-memory databases for each test
2. **Naming**: Use descriptive test method names following pattern `Method_Scenario_ExpectedResult`
3. **Arrange-Act-Assert**: Organize tests in three clear sections
4. **Mocking**: Mock external dependencies (UserManager, logging)
5. **Assertions**: Use FluentAssertions for readable assertions

## Adding New Tests

### Backend
1. Create test class in appropriate folder under `RevaliNow.Server.Tests`
2. Name class `{ComponentName}Tests`
3. Inherit from test framework (xUnit tests are plain C# classes)
4. Use `[Fact]` attribute for individual tests
5. Follow Arrange-Act-Assert pattern

Example:
```csharp
[Fact]
public async Task MyMethod_WithValidData_ShouldReturnSuccess()
{
    // Arrange
    var context = DbContextHelper.CreateInMemoryDbContext();
    
    // Act
    var result = await MyMethod();
    
    // Assert
    result.Should().NotBeNull();
}
```

## Known Limitations

- In-memory database tests don't validate database constraints
- Frontend tests use happy-dom (not full browser environment)
- Component tests not yet implemented (can be added as needed)
- E2E tests not yet implemented (consider Selenuim)
