using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace GitHub_User_Activity
{
    internal class Program
    {
        // Reusable HttpClient instance (Best Practice to avoid socket exhaustion)
        static readonly HttpClient client = new HttpClient();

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
            // GitHub requires a User-Agent header, otherwise the request will be rejected (403 Forbidden)
            client.DefaultRequestHeaders.Add("User-Agent", "GitHubActivityCLI");

            try
            {
                Console.WriteLine($"Fetching activity for user: {username}...\n");

                // 3. Send GET request to the API
                HttpResponseMessage response = await client.GetAsync(url);

                // 4. Handle response status
                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();

                    // TODO: Deserialize and display events (Will be implemented in the next commit)
                    Console.WriteLine("Data fetched successfully! (Ready for deserialization)");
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