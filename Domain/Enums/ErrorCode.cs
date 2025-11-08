namespace Ping.Domain.Enums;
public enum ErrorCode
{
    None = 0 ,
    UserNotFound = 1,
    UserAlreadyExists = 2,
    ServerError = 3,
    InvalidCredentials = 4,
    ActivityNotFound = 5,
}

