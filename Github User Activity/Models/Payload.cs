using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GitHub_User_Activity.Models
{
    // class representing the event details
    public class Payload
    {
        // Important: Using 'RefName' because 'ref' is a reserved keyword in C#.
        // The attribute forces the JSON deserializer to map it from the original "ref" key.
        [JsonPropertyName("ref")]
        public string? RefName { get; set; }
    }
}
