using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.BuildingBlocks.Http;

namespace SikkhaMontri.Api.Hosting;

/// <summary>401 / 403 from the JWT handler as problem JSON: token_expired (refresh once and retry) or unauthenticated.</summary>
public static class AuthProblems
{
    public static JwtBearerEvents Events() => new()
    {
        OnChallenge = async ctx =>
        {
            ctx.HandleResponse();
            var expired = ctx.AuthenticateFailure is SecurityTokenExpiredException;
            await ProblemWriter.WriteAsync(ctx.HttpContext, StatusCodes.Status401Unauthorized,
                expired ? ErrorCodes.TokenExpired : ErrorCodes.Unauthenticated);
        },
        OnForbidden = ctx => ProblemWriter.WriteAsync(ctx.HttpContext, StatusCodes.Status403Forbidden, ErrorCodes.Forbidden),
    };
}
