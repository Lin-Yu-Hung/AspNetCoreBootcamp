using Microsoft.AspNetCore.Mvc;
using Stage1_Lesson.Exceptions;

namespace Stage1_Lesson.Middlewares;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    // Middleware 只會建立一次 → 建構式只能注入 Singleton（ILogger 是 Singleton）
    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);   // 交給下一層，內層丟出的例外都會回到這裡
        }
        catch (BusinessException ex)
        {
            // 業務規則錯誤：預期中的狀況，記 Warning，訊息可以給使用者看
            _logger.LogWarning("業務規則錯誤：{Message}，路徑：{Path}", ex.Message, context.Request.Path);
            await WriteProblemAsync(context, ex.StatusCode, "業務規則錯誤", ex.Message);
        }
        catch (Exception ex)
        {
            // 未預期錯誤：完整例外寫進 Log，回應只給通用訊息，不洩漏 ex.Message
            _logger.LogError(ex, "未預期錯誤，路徑：{Path}", context.Request.Path);
            await WriteProblemAsync(context, StatusCodes.Status500InternalServerError,
                "伺服器內部錯誤", "系統忙碌中，請稍後再試");
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, int statusCode, string title, string detail)
    {
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
    }
}