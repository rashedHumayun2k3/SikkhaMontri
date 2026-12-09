using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SikkhaMontri.BuildingBlocks.Errors;

namespace SikkhaMontri.BuildingBlocks.Security;

/// <summary>The signed-in student, read from the access token. <c>sub</c> is the user's public id.</summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    /// <summary>User public id (u_…); throws 401 when not signed in.</summary>
    string PublicId { get; }
    /// <summary>Session public id (the <c>sid</c> claim).</summary>
    string? SessionId { get; }
    string? IpAddress { get; }
}

public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public string PublicId =>
        (IsAuthenticated ? Principal!.FindFirstValue(TokenClaims.Subject) : null) ?? throw Errors.Errors.Unauthenticated();

    public string? SessionId => Principal?.FindFirstValue(TokenClaims.SessionId);

    public string? IpAddress => accessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
}

public static class TokenClaims
{
    public const string Subject = "sub";
    public const string SessionId = "sid";
    public const string Role = "role";
}

public static class TokenAudiences
{
    public const string App = "sm-app";
    public const string Admin = "sm-admin";
}
