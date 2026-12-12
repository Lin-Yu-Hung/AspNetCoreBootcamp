namespace Stage1_Lesson.Exceptions;

// 業務規則錯誤：由 Service 丟出，全局 Middleware 會轉成對應的 HTTP 狀態碼
public class BusinessException : Exception
{
    public int StatusCode { get; }

    public BusinessException(string message, int statusCode = StatusCodes.Status400BadRequest)
        : base(message)
    {
        StatusCode = statusCode;
    }
}