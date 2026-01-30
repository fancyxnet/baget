using System.Net;

namespace BaGet.Azure
{
    internal static class StorageExceptionExtensions
    {
        public static bool IsAlreadyExistsException(this Azure.RequestFailedException e)
        {
            return e?.Status == (int)HttpStatusCode.Conflict;
        }

        public static bool IsNotFoundException(this Azure.RequestFailedException e)
        {
            return e?.Status == (int)HttpStatusCode.NotFound;
        }

        public static bool IsAlreadyExistsException(this Azure.RequestFailedException e)
        {
            return e?.Status == (int)HttpStatusCode.Conflict;
        }

        public static bool IsPreconditionFailedException(this Azure.RequestFailedException e)
        {
            return e?.Status == (int)HttpStatusCode.PreconditionFailed;
        }
    }
}
