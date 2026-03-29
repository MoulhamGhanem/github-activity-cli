using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GitHub_User_Activity.Models
{
    // Main class representing a single event fetched from GitHub API
    public class GitHubEvent
    {
        // Using JsonPropertyName attributes to ensure proper data mapping 
        // regardless of case sensitivity or naming conventions
        [JsonPropertyName("type")]
        public string? type { get; set; }

        [JsonPropertyName("repo")]
        public Repo? repo { get; set; }

        [JsonPropertyName("payload")]
        public Payload? payload { get; set; }

    }
}
