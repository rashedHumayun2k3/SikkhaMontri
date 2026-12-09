using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.BuildingBlocks.Http;
using SikkhaMontri.Modules.Admin.Contracts;

namespace SikkhaMontri.Api.Hosting;

/// <summary>Apps send X-App-Version; one older than the app.min_version setting gets 426 update_required.</summary>
public sealed class AppVersionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ISettings settings)
    {
        var header = context.Request.Headers["X-App-Version"].ToString();
        if (header.Length > 0 && Version.TryParse(header, out var appVersion))
        {
            var min = await settings.GetAsync(SettingKeys.AppMinVersion, context.RequestAborted);
            if (Version.TryParse(min, out var minVersion) && appVersion < minVersion)
            {
                await ProblemWriter.WriteAsync(context, StatusCodes.Status426UpgradeRequired, ErrorCodes.UpdateRequired,
                    extensions: new Dictionary<string, object?> { ["minVersion"] = min });
                return;
            }
        }
        await next(context);
    }
}
