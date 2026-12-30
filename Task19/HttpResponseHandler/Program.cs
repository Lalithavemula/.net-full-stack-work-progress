
using System;
using HttpResponseHandler.Services;
using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Models;

class Program
{
    static void Main()
    {
        HttpResponseService service = new HttpResponseService();

        int choice;

        do
        {
            Console.WriteLine("\n========== HTTP RESPONSE HANDLER ==========");
            Console.WriteLine("1. Simulate Successful Response");
            Console.WriteLine("2. Simulate Redirection Response");
            Console.WriteLine("3. Simulate Client-Side Error");
            Console.WriteLine("4. Simulate Server-Side Error");
            Console.WriteLine("5. Enter Custom HTTP Status Code");
            Console.WriteLine("6. Display Request History");
            Console.WriteLine("7. Display Response Statistics");
            Console.WriteLine("8. Exit");
            Console.WriteLine("===========================================");

            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            try
            {
                switch (choice)
                {
                    case 1:
                        Console.Write("Enter success status code (200, 201, 202, 204): ");
                        int successCode = Convert.ToInt32(Console.ReadLine());

                        ApiResponse successResponse =
                            service.ProcessRequest(successCode, "/api/success");

                        service.DisplayResponse(successResponse);
                        break;

                    case 2:
                        Console.Write("Enter redirection code (301, 302, 303, 307, 308): ");
                        int redirectCode = Convert.ToInt32(Console.ReadLine());

                        service.ProcessRequest(redirectCode, "/api/profile");
                        break;

                    case 3:
                        Console.Write("Enter client error code (400, 401, 403, 404, 405, 408, 409, 422, 429): ");
                        int clientCode = Convert.ToInt32(Console.ReadLine());

                        service.ProcessRequest(clientCode, "/api/users");
                        break;

                    case 4:
                        Console.Write("Enter server error code (500, 501, 502, 503, 504): ");
                        int serverCode = Convert.ToInt32(Console.ReadLine());

                        service.ProcessRequest(serverCode, "/api/server");
                        break;

                    case 5:
                        Console.Write("Enter any HTTP status code: ");
                        int customCode = Convert.ToInt32(Console.ReadLine());

                        ApiResponse customResponse =
                            service.ProcessRequest(customCode, "/api/custom");

                        service.DisplayResponse(customResponse);
                        break;

                    case 6:
                        service.DisplayRequestHistory();
                        break;

                    case 7:
                        service.DisplayResponseStatistics();
                        break;

                    case 8:
                        Console.WriteLine("Exiting HTTP Response Handler...");
                        break;

                    default:
                        Console.WriteLine("Invalid menu choice.");
                        break;
                }
            }

            catch (RedirectionException ex)
            {
                Console.WriteLine("\nREDIRECTION EXCEPTION");
                Console.WriteLine($"Status Code : {ex.StatusCode}");
                Console.WriteLine($"Status Name : {ex.StatusName}");
                Console.WriteLine($"Message     : {ex.Message}");
                Console.WriteLine($"Original URL: {ex.RequestUrl}");
                Console.WriteLine($"Redirect URL: {ex.RedirectUrl}");
            }

            catch (ClientErrorException ex) when (ex.StatusCode == 401)
            {
                Console.WriteLine($"\nAuthentication Error: {ex.Message}");
            }

            catch (ClientErrorException ex) when (ex.StatusCode == 429)
            {
                Console.WriteLine($"\nRate Limit Error: {ex.Message}");
            }

            catch (ClientErrorException ex)
            {
                Console.WriteLine("\nCLIENT-SIDE EXCEPTION");
                Console.WriteLine($"Status Code : {ex.StatusCode}");
                Console.WriteLine($"Status Name : {ex.StatusName}");
                Console.WriteLine($"Message     : {ex.Message}");
                Console.WriteLine($"Request URL : {ex.RequestUrl}");
            }

            catch (ServerErrorException ex) when (ex.StatusCode == 503)
            {
                Console.WriteLine($"\nService Unavailable: {ex.Message}");
            }

            catch (ServerErrorException ex) when (ex.StatusCode == 504)
            {
                Console.WriteLine($"\nGateway Timeout: {ex.Message}");
            }

            catch (ServerErrorException ex)
            {
                Console.WriteLine("\nSERVER-SIDE EXCEPTION");
                Console.WriteLine($"Status Code : {ex.StatusCode}");
                Console.WriteLine($"Status Name : {ex.StatusName}");
                Console.WriteLine($"Message     : {ex.Message}");
                Console.WriteLine($"Request URL : {ex.RequestUrl}");
            }

            catch (HttpResponseException ex)
            {
                Console.WriteLine($"\nHTTP Response Exception: {ex.Message}");
            }

            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"\nInvalid HTTP Status Code: {ex.Message}");
            }

            catch (FormatException)
            {
                Console.WriteLine("\nPlease enter a valid numeric status code.");
            }

            catch (Exception ex)
            {
                Console.WriteLine($"\nUnexpected Error: {ex.Message}");
            }

            finally
            {
                if (choice >= 1 && choice <= 5)
                {
                    Console.WriteLine("\nRequest processing completed.");
                    Console.WriteLine($"Timestamp: {DateTime.Now}");
                    Console.WriteLine($"Total Processed Requests: {service.GetResponseStatistics().TotalRequests}");
                }
            }

        } while (choice != 8);
    }
}
