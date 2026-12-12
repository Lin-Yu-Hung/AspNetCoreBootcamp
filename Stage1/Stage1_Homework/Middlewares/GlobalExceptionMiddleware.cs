using Microsoft.AspNetCore.Mvc;
using Stage1_Homework.Exceptions;

namespace Stage1_Homework.Middlewares;

// 全局例外 Middleware（詳見作業規格 C）
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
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
            _logger.LogWarning(ex, "業務規則錯誤"); // 規格沒說要怎麼做
            await WriteProblemAsync(context, ex.StatusCode, "業務規則錯誤", ex.Message, ex.ErrorCode);

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "未預期錯誤，路徑：{Path}", context.Request.Path); // 規格沒說要怎麼做
            await WriteProblemAsync(context, StatusCodes.Status500InternalServerError, "伺服器內部錯誤", "系統忙碌中，請稍後再試");
        }
    }
    private static async Task WriteProblemAsync(HttpContext context, int statusCode, string title, string detail, string? errorCode = null)
    {
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        if (errorCode is not null)
        {
            problem.Extensions["errorCode"] = errorCode;
        }
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
    }
}
