namespace Cars.Application.Cars.DTOs;

public class CarQueryParams
{
    private const int MaxPageSize = 50;
    private int _pageSize = 10;

    public string? Search { get; set; }
    public int? FuelType { get; set; }
    public int? BodyType { get; set; }
    public List<Guid> FeatureIds { get; set; } = [];

    public string SortBy { get; set; } = "brand";
    public string SortDirection { get; set; } = "asc";

    public int PageNumber { get; set; } = 1;

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
    }
}