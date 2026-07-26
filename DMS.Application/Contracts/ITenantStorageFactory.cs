using DMS.Domain.Documents;

namespace DMS.Application.Contracts;

/// <summary>
/// Resolve o IDocumentStorage correto com base na configuração do tenant.
/// </summary>
public interface ITenantStorageFactory
{
    /// <summary>
    /// Obtém o provider de storage ativo para o tenant indicado.
    /// </summary>
    Task<IDocumentStorage> GetStorageAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém o nome do provider ativo para o tenant indicado.
    /// </summary>
    Task<string> GetProviderNameAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default);
}
