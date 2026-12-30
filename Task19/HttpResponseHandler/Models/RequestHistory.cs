
namespace HttpResponseHandler.Models
{
    public record RequestHistory(
        string RequestUrl,
        int StatusCode,
        string StatusName,
        string Category,
        string Message,
        DateTime Timestamp
    );
}
