namespace ProductsService.DTOs;

public class ProductionResultsResponse
{
    public string PropId { get; init; } = string.Empty;

    public string ClientId {get; init;}=string.Empty;
    public TestingResults Testing { get; init; } = new();
    public QaResults Qa { get; init; } = new();
}

public class TestingResults
{
    public string? Thrust { get; init; }
    public string? StandardThrust { get; init; }
    public string? OverallEfficiency { get; init; }
    public string? StandardOverallEfficiency { get; init; }
    public string? MaxVibrations { get; init; }
    public string? StandardMaxVibrations { get; init; }
}

public class QaResults
{
    public string? BladeWeight { get; init; }
    public string? StandardWeight { get; init; }
    public string? StaticBalanced { get; init; }
    public string? StandardBalanced { get; init; }
    public string? Aesthetics { get; init; }
    public string? StandardAesthetics { get; init; }
}