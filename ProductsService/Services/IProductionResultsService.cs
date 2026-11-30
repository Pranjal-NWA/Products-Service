using ProductsService.DTOs;

namespace ProductsService.Services;

public interface IProductionResultsService
{
    Task<ProductionResultsResponse?> GetByPropIdAsync(
        string propId,
        string clientId,
        CancellationToken cancellationToken);
}