using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace ITC2Wedstrijd.Models
{
    public class TeamList
    {
        [JsonPropertyName("teams")]
        public List<Team> Teams { get; set; }
    }
}