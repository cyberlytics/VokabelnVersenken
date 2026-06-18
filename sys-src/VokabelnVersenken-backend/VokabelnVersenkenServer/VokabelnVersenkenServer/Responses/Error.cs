namespace VokabelnVersenkenServer;

public class Error
{
    public string ErrorCode { get; private set; }
    public string? ErrorMessage { get; private set; }
    
    /*
     * Constructor
     */
    public Error(string errorCode, string? errorMessage)
    {
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
    }
}