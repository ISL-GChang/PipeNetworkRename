using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace CSharpLogger
{
    public static class Logger
{
    private static readonly string clientId = "whRjifx9TjlZjOVPQFAc4fZP67PBaNsX"; // Replace with your actual client ID
    private static readonly string clientSecret = "R5,k#3>9;+z6ZWAC43?ue0]nIrDTqwy("; // Replace with your actual client secret
    private static readonly string endpoint = "https://isl-dev-islcore-api.azurewebsites.net";
    private static string accessToken = null;

    public static async Task InitAndLog(string pluginName, string message = "", string detail = "")
    {
        try
        {
            using (HttpClient client = new HttpClient { BaseAddress = new Uri(endpoint) })
            {
                if (accessToken == null)
                {
                    var authRequest = new AuthenticateRequest(clientId, clientSecret);
                    var serializer = new JavaScriptSerializer();
                    var jsonContent = serializer.Serialize(authRequest);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    var authResponse = await client.PostAsync("/Auth/Authenticate", content);
                    var responseContent = await authResponse.Content.ReadAsStringAsync();
                    var authResult = serializer.Deserialize<AuthenticateResult>(responseContent);

                    if (authResult == null || string.IsNullOrEmpty(authResult.AccessToken))
                    {
                        Console.WriteLine("Failed to authenticate");
                        return;
                    }

                    accessToken = authResult.AccessToken;
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                }
                else
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                }

                var logRequest = new AddLogRequest(
                    applicationCode: "CSharpScript",
                    level: "Information",
                    logMessage: $"Plugin {pluginName} used at {DateTime.Now}",
                    message: message,
                    detail: detail);

                var serializer2 = new JavaScriptSerializer();
                var logJsonContent = serializer2.Serialize(logRequest);
                var logContent = new StringContent(logJsonContent, Encoding.UTF8, "application/json");

                var logResponse = await client.PostAsync("/LogClient/AddLog", logContent);
                if (logResponse.IsSuccessStatusCode)
                    Console.WriteLine("Log sent!");
                else
                    Console.WriteLine("Failed to send log.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Logger failed: {ex.Message}");
        }
    }


    public class AuthenticateRequest
    {
        public string ClientId { get; }
        public string ClientSecret { get; }

        public AuthenticateRequest(string clientId, string clientSecret)
        {
            ClientId = clientId;
            ClientSecret = clientSecret;
        }
    }

    public class AuthenticateResult
    {
        public string TokenType { get; set; }
        public int ExpiresIn { get; set; }
        public string AccessToken { get; set; }
    }

    public class AddLogRequest
    {
        public string ApplicationCode { get; }
        public string Level { get; }
        public string LogMessage { get; }
        public AddLogRequestLogDetail LogDetail { get; }

        public AddLogRequest(string applicationCode, string level, string logMessage, string message, string detail)
        {
            ApplicationCode = applicationCode;
            Level = level;
            LogMessage = logMessage;
            LogDetail = new AddLogRequestLogDetail(message, detail);
        }

        public class AddLogRequestLogDetail
        {
            public string Message { get; }
            public string Detail { get; }

            public AddLogRequestLogDetail(string message, string detail)
            {
                Message = message;
                Detail = detail;
            }
        }
    }
}
}
