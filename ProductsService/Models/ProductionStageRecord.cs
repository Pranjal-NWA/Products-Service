namespace ProductsService.Models;

public class ProductionStageRecord
{
    public int RowNo { get; set; }
    public string? PropCode { get; set; }

    public string? Client { get; set; }


    public string? Thrust { get; set; }
    public string? StandardThrust { get; set; }
    public string? OverallEfficiency { get; set; }
    public string? StandardOverallEfficiency { get; set; }
    public string? MaxVibrations { get; set; }
    public string? StandardMaxVibrations { get; set; }

    public string? BladeWeight { get; set; }
    public string? StandardWeight { get; set; }
    public string? StaticBalanced { get; set; }
    public string? StandardBalanced { get; set; }
    public string? Aesthetics { get; set; }
    public string? StandardAesthetics { get; set; }
}