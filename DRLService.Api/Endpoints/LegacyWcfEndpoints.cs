using System.Text.Json;
using DRLService.Api.Contracts;
using DRLService.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DRLService.Api.Endpoints;

internal static class LegacyWcfEndpoints
{
    private static readonly string[] PostOperations =
    [
        "SyncDeviceInformation",
        "TestLogin",
        "Login",
        "ForgotPassword",
        "UserSync",
        "GetCategory",
        "GetBrands",
        "GetStyles",
        "GetProducts",
        "GetNewProductsSRC",
        "GetProductDetails",
        "SendProductEmails",
        "AddEditCustomer",
        "AddEditContact",
        "GetCustomer",
        "AddCustomerDocument",
        "AddOrder",
        "AddCallActivity",
        "ChangePin",
        "AddRoutes",
        "AddCustomerProduct",
        "MultipartDownload",
        "MultipartUpload",
        "NearByCustomer",
        "GetContent",
        "WriteFile",
        "DeleteCustomerDocument",
        "DeleteCallActivity",
        "DeleteRoute",
        "DeleteCustomerProduct",
        "AddUserTaxStatement",
        "GetDBFile",
        "GetDBFilePath",
        "GetCustomerDocumentZIPFile",
        "GetPartialSrcZIPFile",
        "DeleteUserPartialSyncFile",
        "AddOrderHistoryEmail",
        "AddCustomerDistributor",
        "GetRackPopItem",
        "GetAuthorizationCode",
        "GetPaymentDetail",
        "AddEditFavorite"
    ];

    public static void MapLegacyWcfEndpoints(this WebApplication app)
    {
        foreach (var operation in PostOperations)
        {
            MapOperation(app, operation, "POST");
        }

        MapOperation(app, "ServiceCheck", "GET");
    }

    private static void MapOperation(WebApplication app, string operation, string method)
    {
        MapPath(app, $"/{operation}", operation, method, "Root");
        MapPath(app, $"/DRLServiceAPI.svc/{operation}", operation, method, "Svc");
    }

    private static void MapPath(WebApplication app, string path, string operation, string method, string pathKind)
    {
        var endpoint = app.MapMethods(path, [method], async (
                HttpContext context,
                ILegacyWcfGateway gateway,
                CancellationToken cancellationToken) =>
            await gateway.ForwardAsync(context, operation, cancellationToken))
            .WithName($"Legacy{operation}{pathKind}")
            .WithSummary(GetSummary(operation))
            .WithDescription(GetDescription(operation))
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces<ProblemDetails>(StatusCodes.Status502BadGateway, contentType: "application/problem+json")
            .Produces<ProblemDetails>(StatusCodes.Status503ServiceUnavailable, contentType: "application/problem+json")
            .Produces<ProblemDetails>(StatusCodes.Status504GatewayTimeout, contentType: "application/problem+json");

        if (operation == "SyncDeviceInformation")
        {
            endpoint.Accepts<SyncDeviceInformationRequest>("application/json");
            endpoint.Produces<SyncDeviceInformationResponse>(StatusCodes.Status200OK, contentType: "application/json");
        }
        else
        {
            if (operation is "TestLogin" or "Login")
            {
                endpoint.Accepts<LoginRequest>("application/json");
            }

            endpoint.Produces<JsonElement>(StatusCodes.Status200OK, contentType: "application/json");
        }
    }

    private static string GetSummary(string operation) => operation switch
    {
        "SyncDeviceInformation" => "Register or update a device for a user",
        "TestLogin" => "Validate login credentials in test mode",
        "Login" => "Authenticate a user and retrieve login data",
        _ => $"Compatibility route for {operation}"
    };

    private static string GetDescription(string operation) => operation switch
    {
        "SyncDeviceInformation" => "POST a JSON body containing applicationversion, devicetoken, deviceuniqueid, iosversion, updatetype, and userid. The JSON response contains responsestatus, errormsg, issuccess, downloadurl, releasenote, displaymessage, and appversion when those values are present.",
        "TestLogin" => "POST a JSON body with username and pin; versionnumber is optional. The JSON response contains responsestatus, errormsg, and operation-dependent data. Nested response collections are not fully modeled here. Use a test account.",
        "Login" => "POST a JSON body with username and pin; versionnumber is optional. The JSON response contains responsestatus, errormsg, and operation-dependent data. Nested response collections are not fully modeled here. Use a test account.",
        _ => "Request and response content are passed through as JSON or streamed content. Contract-specific schemas are not yet documented."
    };
}
