using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using GitHub_User_Activity.Models; // Importing our custom data models

namespace GitHub_User_Activity
{
    internal class Program
    {
        // Reusable HttpClient instance (Best Practice to avoid socket exhaustion)
        static readonly HttpClient client = new HttpClient();

        // Helper method to format GitHub events into human-readable strings
        static string FormatEventMessage(GitHubEvent eventItem)
        {
            // Safely extract repository name using the null-conditional operator (?)
            string repoName = eventItem.repo?.name ?? "unknown repository";

            switch (eventItem.type)
            {
                case "PushEvent":
                    // Using RefName (branch/tag) instead of commit size 
                    // Clean up the "refs/heads/" prefix for a better UI look
                    string branchName = eventItem.payload?.RefName?.Replace("refs/heads/", "") ?? "a branch";
                    return $"Pushed to {branchName} in {repoName}";

                case "IssuesEvent":
                    return $"Opened a new issue in {repoName}";

                case "WatchEvent":
                    return $"Starred {repoName}";

                case "CreateEvent":
                    return $"Created a new repository or branch in {repoName}";

                default:
                    // Fallback for any unexpected or unhandled event types
                    return $"{eventItem.type} in {repoName}";
            }
        }

        static async Task Main(string[] args)
        {
            // 1. Validate command-line arguments
            if (args.Length == 0)
            {
                Console.WriteLine("Error: Please provide a GitHub username.");
                Console.WriteLine("Usage: dotnet run <username>");
                return;
            }

            string username = args[0];
            string url = $"https://api.github.com/users/{username}/events";

            // 2. Setup required headers for GitHub API
            client.DefaultRequestHeaders.Add("User-Agent", "GitHubActivityCLI");

            try
            {
                // 3. Send GET request to the API
                HttpResponseMessage response = await client.GetAsync(url);

                // 4. Handle response status
                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();

                    // 5. Configure JSON Deserializer to ignore case sensitivity
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    // 6. Deserialize the JSON array into a List of GitHubEvent objects
                    List<GitHubEvent>? eventsList = JsonSerializer.Deserialize<List<GitHubEvent>>(jsonResponse, options);

                    // Check if the user has no public events
                    if (eventsList == null || eventsList.Count == 0)
                    {
                        Console.WriteLine("No recent public activity found for this user.");
                        return;
                    }

                    // 7. Loop through the events and print formatted messages
                    foreach (var eventItem in eventsList)
                    {
                        string formattedMessage = FormatEventMessage(eventItem);
                        Console.WriteLine($"- {formattedMessage}");
                    }
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    Console.WriteLine($"Error: User '{username}' not found.");
                }
                else
                {
                    Console.WriteLine($"API Error: {(int)response.StatusCode} - {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                // Handle network issues (e.g., no internet connection)
                Console.WriteLine($"Network Error: {ex.Message}");
            }
        }
    }
}