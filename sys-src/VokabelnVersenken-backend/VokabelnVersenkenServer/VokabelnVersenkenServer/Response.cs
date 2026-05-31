namespace VokabelnVersenkenServer;

public class Response
{
    public enum ResponseStatus
    {
        Success,
        Error
    }
    public string Status { get; private set; }
    public dynamic Payload { get; private set; }
    public Response(ResponseStatus status, dynamic payload)
    {
        Status = status.ToString().ToLower();
        Payload = payload;
    }
}