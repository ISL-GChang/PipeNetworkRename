using System;
using System.Threading.Tasks;
using CSharpLogger;

namespace PipeNetworkRename.Logging
{
    public static class PluginLogger
    {
        private static readonly string PLUGIN_NAME = "CSharpScript"; // Set once

        public static async Task LogInfo(string message, string detail = "")
        {
            try
            {
                await Logger.InitAndLog(PLUGIN_NAME, message, detail);
            }
            catch (Exception ex)
            {
                // Handle logging failures gracefully
                Console.WriteLine($"Logging failed: {ex.Message}");
            }
        }

        public static async Task LogError(string message, Exception ex = null)
        {
            string detail = ex != null ? $"Error: {ex.Message}" : "";
            await LogInfo($"ERROR: {message}", detail);
        }

        public static async Task LogUserAction(string action, string userInfo = "")
        {
            await LogInfo($"User action: {action}", userInfo);
        }

        // Fire-and-forget version (non-blocking)
        public static void LogInfoAsync(string message, string detail = "")
        {
            _ = Task.Run(async () => await LogInfo(message, detail));
        }
    }
}