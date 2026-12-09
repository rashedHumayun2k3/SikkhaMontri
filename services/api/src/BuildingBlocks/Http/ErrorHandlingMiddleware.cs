using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SikkhaMontri.BuildingBlocks.Errors;

namespace SikkhaMontri.BuildingBlocks.Http;

/// <summary>Maps exceptions to problem JSON. Unknown exceptions are logged and returned as 500 without internals.</summary>
public sealed class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (AppException ex) when (!context.Response.HasStarted)
        {
            await ProblemWriter.WriteAsync(context, (int)ex.Status, ex.Code, ex.Detail, ex.Extensions);
        }
        catch (DbUpdateConcurrencyException) when (!context.Response.HasStarted)
        {
            await ProblemWriter.WriteAsync(context, StatusCodes.Status409Conflict, ErrorCodes.Conflict);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // client went away; nothing to write
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            logger.LogError(ex, "Unhandled error on {Method} {Path}", context.Request.Method, context.Request.Path);
            await ProblemWriter.WriteAsync(context, StatusCodes.Status500InternalServerError, ErrorCodes.InternalError);
        }
    }
}
