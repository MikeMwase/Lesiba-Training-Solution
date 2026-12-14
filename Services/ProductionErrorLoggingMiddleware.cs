using System.Text;

namespace Lesiba.TrainingSolution.Services;

/// <summary>
/// Records unhandled request exceptions to the application log and a local
/// App_Data log file. Detailed exception information is never returned to visitors.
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
                var entry = new StringBuilder()
                    .AppendLine("============================================================")
                    .AppendLine($"UTC: {DateTime.UtcNow:O}")
                    .AppendLine($"Reference: {reference}")
                    .AppendLine($"Environment: {environment.EnvironmentName}")
                    .AppendLine($"Request: {context.Request.Method} {context.Request.Path}")
                    .AppendLine("Exception:")
                    .AppendLine(exception.ToString())
                    .AppendLine();

                await File.AppendAllTextAsync(logFile, entry.ToString());
            }
            catch (Exception loggingException)
            {
                logger.LogCritical(loggingException,
                    "Could not write the exception to the application log file. Original reference: {Reference}",
                    reference);
            }

            throw;
        }
    }
}