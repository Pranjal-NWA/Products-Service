using ProductsService.DTOs;

namespace ProductsService.Services;

public interface IProductionResultsService
{
    Task<List<ProductionResultsResponse>> GetByClientIdAsync(
        string clientId,
        CancellationToken cancellationToken);

    Task<ProductionResultsResponse?> GetByPropIdAsync(
        string propId,
        string clientId,
        CancellationToken cancellationToken);
}
