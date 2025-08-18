using System.Text.Json.Serialization;

namespace ITC2Wedstrijd.Models
{
    public class Team
    {
        [JsonPropertyName("idTeam")]
        public string IdTeam { get; set; }

        [JsonPropertyName("strTeam")]
        public string TeamName { get; set; }

        [JsonPropertyName("strCountry")]
        public string Country { get; set; }

        [JsonPropertyName("strBadge")] // Corrected property name from the JSON
        public string TeamBadgeUrl { get; set; }
    }
}