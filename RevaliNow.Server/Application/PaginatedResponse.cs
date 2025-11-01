using Microsoft.EntityFrameworkCore;

namespace RevaliNow.Server.Application;

public class PaginatedResponse<T>
{
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public List<T> Items { get; set; } = new List<T>();
    
    /// <summary>
    /// Creates a paginated response by querying a DbSet and automatically calculating pagination info
    /// </summary>
    public PaginatedResponse(IQueryable<T> source, int currentPage = 0, int pageSize = 10)
    {
        PageSize = pageSize;
        CurrentPage = currentPage;
        TotalItems = source.Count();
        TotalPages = (int)Math.Ceiling(TotalItems / (double)PageSize);
        
        Items = source
            .Skip((CurrentPage - 1) * PageSize)
            .Take(PageSize)
            .ToList();
    }
    
    /// <summary>
    /// Default constructor for deserialization or manual creation
    /// </summary>
    public PaginatedResponse()
    {
    }
    
    /// <summary>
    /// Converts the paginated response to a different type using a mapping function
    /// </summary>
    public PaginatedResponse<TDto> ToDto<TDto>(Func<T, TDto> mapper)
    {
        return new PaginatedResponse<TDto>
        {
            TotalItems = this.TotalItems,
            TotalPages = this.TotalPages,
            CurrentPage = this.CurrentPage,
            PageSize = this.PageSize,
            Items = this.Items.Select(mapper).ToList()
        };
    }
}