using Microsoft.EntityFrameworkCore;
using ProductsService.Data;
using ProductsService.DTOs;
using ProductsService.Exceptions;
using ProductsService.Models;

namespace ProductsService.Services;

public class ProductionResultsService : IProductionResultsService
{
    private readonly ProductionDbContext _db;

    public ProductionResultsService(ProductionDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProductionResultsResponse>> GetByClientIdAsync(
        string clientId,
        CancellationToken cancellationToken)
    {
        var normalizedClientId = clientId.Trim();

        var rows = await _db.StageRecords
            .FromSqlInterpolated($"""
                SELECT
                    row_no,
                    prop_code,
                    client,
                    thrust,
                    standard_thrust,
                    overall_efficiency,
                    standard_overall_efficiency,
                    max_vibrations,
                    standard_max_vibrations,
                    blade_weight,
                    standard_weight,
                    static_balanced,
                    standard_balanced,
                    aesthetics,
                    standard_aesthetics
                FROM nw_prod.prop_central
                WHERE lower(client) = lower({normalizedClientId})
                ORDER BY row_no
                """)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return rows.Select(row => ToResponse(row, normalizedClientId)).ToList();
    }

  public async Task<ProductionResultsResponse?> GetByPropIdAsync(
    string propId,
    string clientId,
    CancellationToken cancellationToken)
{
    var normalizedPropId = propId.Trim();
    var normalizedClientId = clientId.Trim();

    var rows = await _db.StageRecords
        .FromSqlInterpolated($"""
            SELECT
                row_no,
                prop_code,
                client,
                thrust,
                standard_thrust,
                overall_efficiency,
                standard_overall_efficiency,
                max_vibrations,
                standard_max_vibrations,
                blade_weight,
                standard_weight,
                static_balanced,
                standard_balanced,
                aesthetics,
                standard_aesthetics
            FROM nw_prod.prop_central
            WHERE lower(prop_code) = lower({normalizedPropId})
              AND lower(client) = lower({normalizedClientId})
            ORDER BY row_no
            LIMIT 2
            """)
        .AsNoTracking()
        .ToListAsync(cancellationToken);

    if (rows.Count == 0)
        return null;

    if (rows.Count > 1)
    {
        throw new ConflictApiException(
            "More than one production record exists for this prop ID and client ID.");
    }

    return ToResponse(rows[0], normalizedClientId, normalizedPropId);
}

    private static ProductionResultsResponse ToResponse(
        ProductionStageRecord row,
        string fallbackClientId,
        string? fallbackPropId = null)
    {
        return new ProductionResultsResponse
    {
        PropId = row.PropCode ?? fallbackPropId ?? string.Empty,
        ClientId = row.Client ?? fallbackClientId,
        Testing = new TestingResults
        {
            Thrust = row.Thrust,
            StandardThrust = row.StandardThrust,
            OverallEfficiency = row.OverallEfficiency,
            StandardOverallEfficiency = row.StandardOverallEfficiency,
            MaxVibrations = row.MaxVibrations,
            StandardMaxVibrations = row.StandardMaxVibrations,
        },
        Qa = new QaResults
        {
            BladeWeight = row.BladeWeight,
            StandardWeight = row.StandardWeight,
            StaticBalanced = row.StaticBalanced,
            StandardBalanced = row.StandardBalanced,
            Aesthetics = row.Aesthetics,
            StandardAesthetics = row.StandardAesthetics,
        },
    };
}
}
