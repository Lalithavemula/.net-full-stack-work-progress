
namespace HttpResponseHandler.Exceptions
{
    public class SeeOtherException : RedirectionException
    {
        public SeeOtherException(string url, string redirectUrl)
            : base(303, "See Other", url, redirectUrl,
                   "See another resource for the response.")
        {
        }
    }
}
