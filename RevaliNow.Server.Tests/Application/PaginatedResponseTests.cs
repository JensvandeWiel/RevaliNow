using FluentAssertions;
using RevaliNow.Server.Application;

namespace RevaliNow.Server.Tests.Application;

public class PaginatedResponseTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCalculatePaginationCorrectly()
    {
        // Arrange
        var items = Enumerable.Range(1, 25).ToList().AsQueryable();
        var pageNumber = 1;
        var pageSize = 10;

        // Act
        var response = new PaginatedResponse<int>(items, pageNumber, pageSize);

        // Assert
        response.TotalItems.Should().Be(25);
        response.TotalPages.Should().Be(3);
        response.CurrentPage.Should().Be(1);
        response.PageSize.Should().Be(10);
        response.Items.Should().HaveCount(10);
        response.Items.Should().BeInAscendingOrder();
    }

    [Fact]
    public void Constructor_WithPageTwo_ShouldSkipFirstPageItems()
    {
        // Arrange
        var items = Enumerable.Range(1, 25).ToList().AsQueryable();
        var pageNumber = 2;
        var pageSize = 10;

        // Act
        var response = new PaginatedResponse<int>(items, pageNumber, pageSize);

        // Assert
        response.CurrentPage.Should().Be(2);
        response.Items.Should().HaveCount(10);
        response.Items.First().Should().Be(11);
        response.Items.Last().Should().Be(20);
    }

    [Fact]
    public void Constructor_WithLastPage_ShouldReturnRemainingItems()
    {
        // Arrange
        var items = Enumerable.Range(1, 25).ToList().AsQueryable();
        var pageNumber = 3;
        var pageSize = 10;

        // Act
        var response = new PaginatedResponse<int>(items, pageNumber, pageSize);

        // Assert
        response.CurrentPage.Should().Be(3);
        response.Items.Should().HaveCount(5);
        response.Items.First().Should().Be(21);
        response.Items.Last().Should().Be(25);
    }

    [Fact]
    public void Constructor_WithEmptyQueryable_ShouldHandleGracefully()
    {
        // Arrange
        var items = Enumerable.Empty<int>().AsQueryable();
        var pageNumber = 1;
        var pageSize = 10;

        // Act
        var response = new PaginatedResponse<int>(items, pageNumber, pageSize);

        // Assert
        response.TotalItems.Should().Be(0);
        response.TotalPages.Should().Be(0);
        response.Items.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_WithDefaultPagination_ShouldUseDefaultPageSize()
    {
        // Arrange
        var items = Enumerable.Range(1, 25).ToList().AsQueryable();

        // Act
        var response = new PaginatedResponse<int>(items);

        // Assert
        response.PageSize.Should().Be(10);
        response.CurrentPage.Should().Be(0);
    }

    [Fact]
    public void ToDto_ShouldMapItemsCorrectly()
    {
        // Arrange
        var items = Enumerable.Range(1, 5).ToList().AsQueryable();
        var response = new PaginatedResponse<int>(items, 1, 10);

        // Act
        var dtoResponse = response.ToDto(x => x.ToString());

        // Assert
        dtoResponse.Items.Should().HaveCount(5);
        dtoResponse.Items.Should().ContainInOrder("1", "2", "3", "4", "5");
        dtoResponse.TotalItems.Should().Be(5);
    }

    [Fact]
    public void DefaultConstructor_ShouldInitializeEmptyList()
    {
        // Act
        var response = new PaginatedResponse<string>();

        // Assert
        response.Items.Should().BeEmpty();
        response.TotalItems.Should().Be(0);
    }
}

