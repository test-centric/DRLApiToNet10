using Microsoft.AspNetCore.Http;

namespace DRLService.Api.Services;

internal interface ILegacyWcfGateway
{
    Task ForwardAsync(HttpContext context, string operation, CancellationToken cancellationToken);
}
