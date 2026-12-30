
using System;
using HttpResponseHandler.Models;
using HttpResponseHandler.Exceptions;

namespace HttpResponseHandler.Services
{
    public class HttpResponseService
    {
        // Request History
        private static RequestHistory[] requestHistory = new RequestHistory[100];
        private static int historyCount = 0;

        // Statistics
        private static int totalRequests = 0;
        private static int successfulResponses = 0;
        private static int redirectionResponses = 0;
        private static int clientSideErrors = 0;
        private static int serverSideErrors = 0;
        private static int invalidRequests = 0;


        // Handle HTTP Status Codes
        public ApiResponse HandleResponse(int statusCode, string requestUrl)
        {
            switch (statusCode)
            {
                // 2xx Success
                case 200:
                    return new ApiResponse(200, "OK",
                        "Request processed successfully.",
                        "Response Data", DateTime.Now);

                case 201:
                    return new ApiResponse(201, "Created",
                        "Resource created successfully.",
                        "New Resource", DateTime.Now);

                case 202:
                    return new ApiResponse(202, "Accepted",
                        "Request accepted for processing.",
                        "Request Accepted", DateTime.Now);

                case 204:
                    return new ApiResponse(204, "No Content",
                        "Request processed successfully. No content available.",
                        null, DateTime.Now);


                // 3xx Redirection
                case 301:
                    throw new MovedPermanentlyException(
                        requestUrl, "/api/v2/profile");

                case 302:
                    throw new FoundRedirectException(
                        requestUrl, "/api/new-resource");

                case 303:
                    throw new SeeOtherException(
                        requestUrl, "/api/other-resource");

                case 304:
                    return new ApiResponse(304, "Not Modified",
                        "Resource has not changed. Using cached response.",
                        "Cached Response", DateTime.Now);

                case 307:
                    throw new TemporaryRedirectException(
                        requestUrl, "/api/temporary-resource");

                case 308:
                    throw new PermanentRedirectException(
                        requestUrl, "/api/permanent-resource");


                // 4xx Client Errors
                case 400:
                    throw new BadRequestException(requestUrl);

                case 401:
                    throw new UnauthorizedException(requestUrl);

                case 403:
                    throw new ForbiddenException(requestUrl);

                case 404:
                    throw new NotFoundException(requestUrl);

                case 405:
                    throw new MethodNotAllowedException(requestUrl);

                case 408:
                    throw new RequestTimeoutException(requestUrl);

                case 409:
                    throw new ConflictException(requestUrl);

                case 422:
                    throw new UnprocessableContentException(requestUrl);

                case 429:
                    throw new TooManyRequestsException(requestUrl);


                // 5xx Server Errors
                case 500:
                    throw new InternalServerErrorException(requestUrl);

                case 501:
                    throw new HttpResponseHandler.Exceptions.NotImplementedException(
                        requestUrl);

                case 502:
                    throw new BadGatewayException(requestUrl);

                case 503:
                    throw new ServiceUnavailableException(requestUrl);

                case 504:
                    throw new GatewayTimeoutException(requestUrl);


                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(statusCode),
                        "Unsupported HTTP status code.");
            }
        }


        // Process HTTP Request
        public ApiResponse ProcessRequest(int statusCode, string requestUrl)
        {
            Console.WriteLine("\nProcessing HTTP Request...");

            try
            {
                ApiResponse response = HandleResponse(statusCode, requestUrl);

                string category;

                if (statusCode == 304)
                {
                    category = "Redirection";
                }
                else
                {
                    category = "Success";
                }

                AddToHistory(
                    requestUrl,
                    response.StatusCode,
                    response.StatusName,
                    category,
                    response.Message,
                    response.Timestamp
                );

                return response;
            }

            catch (RedirectionException ex)
            {
                AddToHistory(
                    ex.RequestUrl,
                    ex.StatusCode,
                    ex.StatusName,
                    "Redirection",
                    ex.Message,
                    ex.Timestamp
                );

                throw;
            }

            catch (ClientErrorException ex)
            {
                AddToHistory(
                    ex.RequestUrl,
                    ex.StatusCode,
                    ex.StatusName,
                    "Client Error",
                    ex.Message,
                    ex.Timestamp
                );

                throw;
            }

            catch (ServerErrorException ex)
            {
                AddToHistory(
                    ex.RequestUrl,
                    ex.StatusCode,
                    ex.StatusName,
                    "Server Error",
                    ex.Message,
                    ex.Timestamp
                );

                throw;
            }

            // Handle unsupported status codes
            catch (ArgumentOutOfRangeException ex)
            {
                AddToHistory(
                    requestUrl,
                    statusCode,
                    "Unsupported Status Code",
                    "Invalid Request",
                    ex.Message,
                    DateTime.Now
                );

                throw;
            }
        }


        // Add Request to History
        private void AddToHistory(
            string url,
            int statusCode,
            string statusName,
            string category,
            string message,
            DateTime timestamp)
        {
            totalRequests++;

            if (historyCount < requestHistory.Length)
            {
                requestHistory[historyCount] = new RequestHistory(
                    url,
                    statusCode,
                    statusName,
                    category,
                    message,
                    timestamp
                );

                historyCount++;
            }

            switch (category)
            {
                case "Success":
                    successfulResponses++;
                    break;

                case "Redirection":
                    redirectionResponses++;
                    break;

                case "Client Error":
                    clientSideErrors++;
                    break;

                case "Server Error":
                    serverSideErrors++;
                    break;

                case "Invalid Request":
                    invalidRequests++;
                    break;
            }
        }


        // Validate Request
        public void ValidateRequest(bool isValid, string url)
        {
            if (!isValid)
            {
                throw new BadRequestException(url);
            }

            Console.WriteLine("Request validation successful.");
        }


        // Authenticate User
        public void AuthenticateUser(bool hasValidToken, string url)
        {
            if (!hasValidToken)
            {
                throw new UnauthorizedException(url);
            }

            Console.WriteLine("User authentication successful.");
        }


        // Authorize User
        public void AuthorizeUser(bool hasPermission, string url)
        {
            if (!hasPermission)
            {
                throw new ForbiddenException(url);
            }

            Console.WriteLine("User authorization successful.");
        }


        // Find Resource
        public void FindResource(bool resourceExists, string url)
        {
            if (!resourceExists)
            {
                throw new NotFoundException(url);
            }

            Console.WriteLine("Resource found successfully.");
        }


        // Redirect Request
        public void RedirectRequest(
            int statusCode,
            string requestUrl,
            string redirectUrl)
        {
            switch (statusCode)
            {
                case 301:
                    throw new MovedPermanentlyException(
                        requestUrl, redirectUrl);

                case 302:
                    throw new FoundRedirectException(
                        requestUrl, redirectUrl);

                case 303:
                    throw new SeeOtherException(
                        requestUrl, redirectUrl);

                case 307:
                    throw new TemporaryRedirectException(
                        requestUrl, redirectUrl);

                case 308:
                    throw new PermanentRedirectException(
                        requestUrl, redirectUrl);

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(statusCode),
                        "Invalid redirection status code.");
            }
        }


        // Display Response
        public void DisplayResponse(ApiResponse response)
        {
            Console.WriteLine("\n========== HTTP RESPONSE ==========");

            Console.WriteLine($"Status Code : {response.StatusCode}");
            Console.WriteLine($"Status Name : {response.StatusName}");
            Console.WriteLine($"Message     : {response.Message}");
            Console.WriteLine($"Data        : {response.Data ?? "No Data"}");
            Console.WriteLine($"Timestamp   : {response.Timestamp}");

            Console.WriteLine("===================================");
        }


        // Display Request History
        public void DisplayRequestHistory()
        {
            Console.WriteLine("\n========== REQUEST HISTORY ==========");

            if (historyCount == 0)
            {
                Console.WriteLine("No request history available.");
                return;
            }

            for (int i = 0; i < historyCount; i++)
            {
                RequestHistory item = requestHistory[i];

                Console.WriteLine($"\nRequest Number : {i + 1}");
                Console.WriteLine($"URL            : {item.RequestUrl}");
                Console.WriteLine($"Status Code    : {item.StatusCode}");
                Console.WriteLine($"Status Name    : {item.StatusName}");
                Console.WriteLine($"Category       : {item.Category}");
                Console.WriteLine($"Message        : {item.Message}");
                Console.WriteLine($"Timestamp      : {item.Timestamp}");
            }

            Console.WriteLine("\n=====================================");
        }


        // Get Response Statistics using Named Tuple
        public (
            int TotalRequests,
            int SuccessfulResponses,
            int RedirectionResponses,
            int ClientSideErrors,
            int ServerSideErrors,
            int InvalidRequests
        ) GetResponseStatistics()
        {
            return (
                totalRequests,
                successfulResponses,
                redirectionResponses,
                clientSideErrors,
                serverSideErrors,
                invalidRequests
            );
        }


        // Display Response Statistics
        public void DisplayResponseStatistics()
        {
            var statistics = GetResponseStatistics();

            Console.WriteLine("\n========== RESPONSE STATISTICS ==========");

            Console.WriteLine($"Total Requests        : {statistics.TotalRequests}");
            Console.WriteLine($"Successful Responses  : {statistics.SuccessfulResponses}");
            Console.WriteLine($"Redirection Responses : {statistics.RedirectionResponses}");
            Console.WriteLine($"Client-Side Errors    : {statistics.ClientSideErrors}");
            Console.WriteLine($"Server-Side Errors    : {statistics.ServerSideErrors}");
            Console.WriteLine($"Invalid Requests      : {statistics.InvalidRequests}");

            Console.WriteLine("=========================================");
        }
    }
}
