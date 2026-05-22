namespace VokabelnVersenkenServer;

public class Error
{
    public string Status { get; }
    public string ErrorCode { get; }
    public string ErrorMessage { get; }
    
    public Error(string errorCode, string errorMessage)
    {
        Status = "error";
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
    }
}