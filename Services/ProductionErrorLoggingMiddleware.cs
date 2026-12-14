namespace Lesiba.TrainingSolution.Services;

/// <summary>
/// Logs unhandled request exceptions without disclosing internal details publicly.
/// </summary>
public sealed class ProductionErrorLoggingMiddleware(
    RequestDelegate next,
    ILogger<ProductionErrorLoggingMiddleware> logger,
    IWebHostEnvironment environment)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            var reference = context.TraceIdentifier;

            logger.LogError(
                exception,
                "Unhandled exception. Reference: {Reference}; Method: {Method}; Path: {Path}",
                reference,
                context.Request.Method,
                context.Request.Path);

            try
            {
                var logDirectory = Path.Combine(environment.ContentRootPath, "App_Data", "logs");
                Directory.CreateDirectory(logDirectory);
                var logFile = Path.Combine(logDirectory, $"errors-{DateTime.UtcNow:yyyyMMdd}.log");
                await File.AppendAllTextAsync(
                    logFile,
                    $"============================================================{Environment.NewLine}" +
                    $"UTC: {DateTime.UtcNow:O}{Environment.NewLine}" +
                    $"Reference: {reference}{Environment.NewLine}" +
                    $"Environment: {environment.EnvironmentName}{Environment.NewLine}" +
                    $"Request: {context.Request.Method} {context.Request.Path}{Environment.NewLine}" +
                    exception + Environment.NewLine + Environment.NewLine);
            }
            catch (Exception loggingException)
            {
                logger.LogCritical(
                    loggingException,
                    "Could not write exception log file. Original reference: {Reference}",
                    reference);
            }

            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "text/html; charset=utf-8";
            await context.Response.WriteAsync(
                "<!doctype html><html lang=\"en\"><head><meta charset=\"utf-8\">" +
                "<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">" +
                "<title>Application error</title></head><body>" +
                "<main><h1>Something went wrong</h1>" +
                "<p>The request could not be completed. Please try again later.</p>" +
                $"<p>Reference: {System.Net.WebUtility.HtmlEncode(reference)}</p>" +
                "</main></body></html>");
        }
    }
}
