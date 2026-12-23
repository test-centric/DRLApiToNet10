using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DRLService.Api.Contracts;

/// <summary>Device details sent when registering or updating a device.</summary>
/// <example>{"applicationversion":"1.0.0","devicetoken":"postman-test-token","deviceuniqueid":"postman-test-device","iosversion":"17.0","updatetype":1,"userid":123}</example>
public sealed record SyncDeviceInformationRequest
{
    /// <summary>Application version installed on the device.</summary>
    [JsonPropertyName("applicationversion")]
    public string? ApplicationVersion { get; init; }

    /// <summary>Push notification token for the device.</summary>
    [JsonPropertyName("devicetoken")]
    public string? DeviceToken { get; init; }

    /// <summary>Stable unique identifier for the device.</summary>
    [JsonPropertyName("deviceuniqueid")]
    public string? DeviceUniqueId { get; init; }

    /// <summary>iOS version reported by the device.</summary>
    [JsonPropertyName("iosversion")]
    public string? IOSVersion { get; init; }

    /// <summary>Application update type code.</summary>
    [JsonPropertyName("updatetype")]
    public int UpdateType { get; init; }

    /// <summary>User identifier associated with the device.</summary>
    [JsonPropertyName("userid")]
    public long UserId { get; init; }
}

/// <summary>Device update result returned by SyncDeviceInformation.</summary>
public sealed record SyncDeviceInformationResponse
{
    /// <summary>Application-level response status.</summary>
    [JsonPropertyName("responsestatus")]
    public string? ResponseStatus { get; init; }

    /// <summary>Application-level error message, when present.</summary>
    [JsonPropertyName("errormsg")]
    public string? ErrorMessage { get; init; }

    /// <summary>Whether the operation succeeded.</summary>
    [JsonPropertyName("issuccess")]
    public bool IsSuccess { get; init; }

    /// <summary>Application download URL, when an update is available.</summary>
    [JsonPropertyName("downloadurl")]
    public string? DownloadUrl { get; init; }

    /// <summary>Release notes, when an update is available.</summary>
    [JsonPropertyName("releasenote")]
    public string? ReleaseNote { get; init; }

    /// <summary>Message intended for the client application.</summary>
    [JsonPropertyName("displaymessage")]
    public string? DisplayMessage { get; init; }

    /// <summary>Current application version.</summary>
    [JsonPropertyName("appversion")]
    public string? AppVersion { get; init; }
}

/// <summary>Credentials and optional client version for a login request.</summary>
/// <example>{"username":"test-user","pin":"test-pin","versionnumber":"1.0.0"}</example>
public sealed record LoginRequest
{
    /// <summary>Account username.</summary>
    [Required]
    [JsonPropertyName("username")]
    public required string UserName { get; init; }

    /// <summary>Account PIN. Use a test account when trying the endpoint.</summary>
    [Required]
    [JsonPropertyName("pin")]
    public required string Pin { get; init; }

    /// <summary>Client application version, when supplied by the caller.</summary>
    [JsonPropertyName("versionnumber")]
    public string? VersionNumber { get; init; }
}
