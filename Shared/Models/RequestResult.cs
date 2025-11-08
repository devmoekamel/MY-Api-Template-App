using Ping.Domain.Enums;

namespace Ping.Shared.Models;
public  class RequestResult<T>
{
    public T Data { get; set; }
    public string Message { get; set; }
    public bool IsSuccess { get; set; }
    public ErrorCode ErrorCode { get; set; }
    
    public static RequestResult<T> Success(T Data,string message = "")
    {
        return new SuccessResult<T>
        {
            Data= Data,
            IsSuccess = true,
            Message = message,
            ErrorCode = ErrorCode.None
        };
    }

    public static RequestResult<T> Failure(ErrorCode errorCode ,string message = "")
    {
        return new FailureResult<T>
        {
            IsSuccess = false,
            Message = string.IsNullOrEmpty(message)?errorCode.ToString():message,
            ErrorCode = errorCode
        };
    }
}


public class SuccessResult<T> : RequestResult<T>
{

}

public class FailureResult<T> : RequestResult<T>
{

}
