using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DRLService.Api.Services;

internal sealed class LegacyWcfGateway(
    HttpClient httpClient,
    IOptions<LegacyWcfOptions> options,
    ILogger<LegacyWcfGateway> logger) : ILegacyWcfGateway
{
    private static readonly HashSet<string> RequestHopByHopHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Connection",
        "Keep-Alive",
        "Proxy-Authenticate",
        "Proxy-Authorization",
        "TE",
        "Trailer",
        "Transfer-Encoding",
        "Upgrade",
        "Host",
        "Content-Length",
        "Forwarded",
        "X-Forwarded-For",
        "X-Forwarded-Host",
        "X-Forwarded-Prefix",
        "X-Forwarded-Proto"
    };

    private static readonly HashSet<string> ResponseHopByHopHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Connection",
        "Keep-Alive",
        "Proxy-Authenticate",
        "Proxy-Authorization",
        "TE",
        "Trailer",
        "Transfer-Encoding",
        "Upgrade"
    };

    public async Task ForwardAsync(HttpContext context, string operation, CancellationToken cancellationToken)
    {
        var baseAddress = GetBaseAddress();
        if (baseAddress is null)
        {
            logger.LogError("LegacyWcf:BaseAddress is missing or invalid.");
            await WriteProblemAsync(
                context,
                StatusCodes.Status503ServiceUnavailable,
                "Legacy backend is not configured",
                "Set LegacyWcf:BaseAddress to the absolute HTTPS address of the legacy DRLServiceAPI.svc endpoint, ending in '/'. HTTP is accepted only for loopback development backends.",
                cancellationToken);
            return;
        }

        var target = new Uri(
            baseAddress,
            $"{Uri.EscapeDataString(operation)}{context.Request.QueryString.ToUriComponent()}");
        using var request = new HttpRequestMessage(new HttpMethod(context.Request.Method), target);

        if (HttpMethods.IsPost(context.Request.Method))
        {
            request.Content = new StreamContent(context.Request.Body);
            if (context.Request.ContentLength is long contentLength)
            {
                request.Content.Headers.ContentLength = contentLength;
            }
        }

        CopyRequestHeaders(context.Request.Headers, request);

        HttpResponseMessage response;
        try
        {
            response = await httpClient.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "The legacy backend request failed for {Operation}.", operation);
            await WriteProblemAsync(
                context,
                StatusCodes.Status502BadGateway,
                "Legacy backend request failed",
                "The legacy DRLService endpoint could not be reached or returned an invalid HTTP response.",
                cancellationToken);
            return;
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(exception, "The legacy backend timed out for {Operation}.", operation);
            await WriteProblemAsync(
                context,
                StatusCodes.Status504GatewayTimeout,
                "Legacy backend timed out",
                "The legacy DRLService endpoint did not complete the request before the configured timeout.",
                cancellationToken);
            return;
        }

        using (response)
        {
            context.Response.StatusCode = (int)response.StatusCode;
            CopyResponseHeaders(response, context.Response.Headers);
            await response.Content.CopyToAsync(context.Response.Body, cancellationToken);
        }
    }

    private Uri? GetBaseAddress()
    {
        var configuredAddress = options.Value.BaseAddress;
        if (Uri.TryCreate(configuredAddress, UriKind.Absolute, out var parsedAddress)
            && (parsedAddress.Scheme == Uri.UriSchemeHttps
                || (parsedAddress.Scheme == Uri.UriSchemeHttp && parsedAddress.IsLoopback))
            && string.IsNullOrEmpty(parsedAddress.UserInfo)
            && string.IsNullOrEmpty(parsedAddress.Query)
            && string.IsNullOrEmpty(parsedAddress.Fragment)
            && parsedAddress.AbsoluteUri.EndsWith("/", StringComparison.Ordinal))
        {
            return parsedAddress;
        }

        return null;
    }

    private static void CopyRequestHeaders(IHeaderDictionary source, HttpRequestMessage destination)
    {
        var excludedHeaders = new HashSet<string>(RequestHopByHopHeaders, StringComparer.OrdinalIgnoreCase);
        AddConnectionTokens(source["Connection"], excludedHeaders);

        foreach (var header in source)
        {
            if (excludedHeaders.Contains(header.Key))
            {
                continue;
            }

            var values = header.Value.ToArray();
            if (!destination.Headers.TryAddWithoutValidation(header.Key, values))
            {
                destination.Content?.Headers.TryAddWithoutValidation(header.Key, values);
            }
        }
    }

    private static void CopyResponseHeaders(HttpResponseMessage source, IHeaderDictionary destination)
    {
        var excludedHeaders = new HashSet<string>(ResponseHopByHopHeaders, StringComparer.OrdinalIgnoreCase);
        if (source.Headers.TryGetValues("Connection", out var connectionValues))
        {
            AddConnectionTokens(connectionValues, excludedHeaders);
        }

        foreach (var header in source.Headers.Concat(source.Content.Headers))
        {
            if (!excludedHeaders.Contains(header.Key))
            {
                destination[header.Key] = header.Value.ToArray();
            }
        }
    }

    private static void AddConnectionTokens(IEnumerable<string> values, ISet<string> excludedHeaders)
    {
        foreach (var value in values)
        {
            foreach (var token in value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                excludedHeaders.Add(token);
            }
        }
    }

    private static async Task WriteProblemAsync(
        HttpContext context,
        int statusCode,
        string title,
        string detail,
        CancellationToken cancellationToken)
    {
        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        }, options: null, contentType: "application/problem+json", cancellationToken: cancellationToken);
    }
}
