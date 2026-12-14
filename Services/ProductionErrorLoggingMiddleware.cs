using System.Net;
using System.Text;

namespace Lesiba.TrainingSolution.Services;

/// <summary>
/// TEMPORARY: Displays full exception details on screen to diagnose production errors.
/// Remove or disable this behaviour after diagnosis; never leave detailed errors public.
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
                await File.AppendAllTextAsync(logFile,
                    $"============================================================{Environment.NewLine}" +
                    $"UTC: {DateTime.UtcNow:O}{Environment.NewLine}" +
                    $"Reference: {reference}{Environment.NewLine}" +
                    $"Environment: {environment.EnvironmentName}{Environment.NewLine}" +
                    $"Request: {context.Request.Method} {context.Request.Path}{Environment.NewLine}" +
                    exception + Environment.NewLine + Environment.NewLine);
            }
            catch (Exception loggingException)
            {
                logger.LogCritical(loggingException,
                    "Could not write exception log file. Original reference: {Reference}", reference);
            }

            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "text/html; charset=utf-8";

            static string E(string? value) => WebUtility.HtmlEncode(value ?? string.Empty);

            var html = new StringBuilder()
                .Append("<!doctype html><html lang=\"en\"><head><meta charset=\"utf-8\">")
                .Append("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">")
                .Append("<title>Temporary diagnostic error</title>")
                .Append("<style>body{font:15px/1.5 system-ui,sans-serif;margin:0;padding:32px;background:#f4f6f8;color:#172033}")
                .Append("main{max-width:1100px;margin:auto;background:white;padding:28px;border-radius:12px;box-shadow:0 4px 24px #0001}")
                .Append(".warning{padding:12px;background:#fff3cd;border:1px solid #ffecb5;border-radius:6px}")
                .Append("pre{white-space:pre-wrap;overflow-wrap:anywhere;background:#111827;color:#f9fafb;padding:18px;border-radius:8px;overflow:auto}")
                .Append("code{overflow-wrap:anywhere}</style></head><body><main>")
                .Append("<h1>Application error – temporary diagnostics</h1>")
                .Append("<p class=\"warning\"><strong>Temporary diagnostic mode is enabled.</strong> This page displays internal exception details. Do not leave it enabled on a public production site.</p>")
                .Append("<p><strong>Reference:</strong> <code>").Append(E(reference)).Append("</code></p>")
                .Append("<p><strong>Time (UTC):</strong> ").Append(E(DateTime.UtcNow.ToString("O"))).Append("</p>")
                .Append("<p><strong>Environment:</strong> ").Append(E(environment.EnvironmentName)).Append("</p>")
                .Append("<p><strong>Request:</strong> ").Append(E(context.Request.Method)).Append(" ").Append(E(context.Request.Path)).Append("</p>")
                .Append("<h2>Exception details</h2><pre>").Append(E(exception.ToString())).Append("</pre>")
                .Append("</main></body></html>")
                .ToString();

            await context.Response.WriteAsync(html);
        }
    }
}