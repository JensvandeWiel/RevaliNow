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

## Frontend Tests (revalinow.client)

The frontend test suite uses **Vitest** as the testing framework with **Vue Test Utils** for component testing.

### Test Structure

```
revalinow.client/src/
├── stores/
│   ├── auth-store.test.ts
│   ├── appointments-store.test.ts
│   └── [other store tests]
├── lib/
│   └── utils.test.ts
└── components/
    └── [component tests to be added]
```

### Running Frontend Tests

```bash
cd revalinow.client

# Run all tests
bun run test
# or
npm run test

# Run in watch mode
bun run test -- --watch

# Run with UI
bun run test:ui

# Generate coverage report
bun run test:coverage
```

### Test Coverage

#### auth-store.test.ts
Tests for authentication store:
- Initialize with empty tokens
- Unauthenticated state initially
- Set token correctly
- Set refresh token correctly
- Authentication check with both tokens
- Clear tokens functionality
- Load tokens from localStorage on init

#### appointments-store.test.ts
Tests for appointments store:
- Default state initialization
- Loading state indicator
- Next appointment indicator
- Pagination defaults (page 1, size 10)
- 404 error handling (no next appointment)
- Future/past appointments pagination setup

#### utils.test.ts
Tests for utility functions:
- **Date formatting** - ISO parsing, locale formatting
- **String validation** - Email regex, URL regex, whitespace trimming
- **Array operations** - Pagination, total pages calculation, filtering
- **Number operations** - Percentage calculation, number clamping
- **Object operations** - Merging, deep cloning

### Frontend Test Setup

The Vitest configuration (`vitest.config.ts`) includes:
- Environment: `happy-dom` for lightweight DOM simulation
- Global test utilities
- Vue 3 component support via Vue Test Utils

### Mocking Strategy

For API calls, tests mock `@/lib/axios`:
```typescript
vi.mock('@/lib/axios')
// Then use vi.mocked(api.get).mockResolvedValueOnce(...)
```

For state management, tests use Pinia's `setActivePinia()` and `createPinia()`:
```typescript
beforeEach(() => {
  setActivePinia(createPinia())
})
```

## CI/CD Integration

### GitHub Actions (Recommended)

Add to `.github/workflows/tests.yml`:
```yaml
name: Tests

on: [push, pull_request]

jobs:
  backend-tests:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '8.0'
      - run: dotnet test RevaliNow.Server.Tests

  frontend-tests:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - uses: oven-sh/setup-bun@v1
      - working-directory: revalinow.client
        run: bun install && bun run test
```

## Best Practices

### Backend
1. **Isolation**: Use in-memory databases for each test
2. **Naming**: Use descriptive test method names following pattern `Method_Scenario_ExpectedResult`
3. **Arrange-Act-Assert**: Organize tests in three clear sections
4. **Mocking**: Mock external dependencies (UserManager, logging)
5. **Assertions**: Use FluentAssertions for readable assertions

### Frontend
1. **Store Testing**: Test store actions and getters separately
2. **Mocking**: Mock API calls to test store logic without backend
3. **Async**: Use `async/await` for async test operations
4. **Setup**: Use `beforeEach` to isolate test state
5. **Naming**: Descriptive test names that explain the behavior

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

### Frontend
1. Create `.test.ts` file next to the code being tested
2. Use `describe` blocks to organize related tests
3. Use `it` for individual test cases
4. Mock external dependencies with `vi.mock()`
5. Use `beforeEach` for setup/teardown

Example:
```typescript
import { describe, it, expect, beforeEach, vi } from 'vitest'

describe('MyStore', () => {
  beforeEach(() => {
    // Setup
  })

  it('should do something', () => {
    // Arrange
    // Act
    // Assert
    expect(result).toBe(true)
  })
})
```

## Known Limitations

- In-memory database tests don't validate database constraints
- Frontend tests use happy-dom (not full browser environment)
- Component tests not yet implemented (can be added as needed)
- E2E tests not yet implemented (consider Cypress/Playwright)

## Future Improvements

1. Add component tests for Vue components
2. Add E2E tests for critical user flows
3. Set up code coverage reporting and targets
4. Add performance tests for pagination
5. Add integration tests for complete workflows
6. Add API contract tests
