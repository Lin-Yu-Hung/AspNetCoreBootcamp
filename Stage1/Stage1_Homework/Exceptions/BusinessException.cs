namespace Stage1_Homework.Exceptions;

// 業務規則錯誤：由 Service 丟出，GlobalExceptionMiddleware 轉成對應的狀態碼與 ProblemDetails
public class BusinessException : Exception
{
    public string ErrorCode { get; }
    public int StatusCode { get; }
    public BusinessException(string message, string errorCode, int statusCode) : base(message)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }
}
