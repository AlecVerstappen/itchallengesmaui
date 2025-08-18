using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using ITC2Wedstrijd.Models;

namespace ITC2Wedstrijd.Services
{
    public class SportsDbService
    {
        private readonly HttpClient _httpClient;
        private const string ApiKey = "3"; // Jouw API key

        public SportsDbService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<TeamList> GetAllTeamsAsync()
        {
            var url = $"https://www.thesportsdb.com/api/v1/json/{ApiKey}/search_all_teams.php?s=Soccer&c=Belgium";
            try
            {
                return await _httpClient.GetFromJsonAsync<TeamList>(url);
            }
            catch (HttpRequestException e)
            {
                System.Diagnostics.Debug.WriteLine($"API Request Error: {e.Message}");
                return null;
            }
        }

        // --- NIEUWE METHODE TOEGEVOEGD ---
        public async Task<TeamList> SearchTeamsAsync(string teamName)
        {
            var url = $"https://www.thesportsdb.com/api/v1/json/{ApiKey}/searchteams.php?t={teamName}";
            try
            {
                return await _httpClient.GetFromJsonAsync<TeamList>(url);
            }
            catch (HttpRequestException e)
            {
                System.Diagnostics.Debug.WriteLine($"API Request Error: {e.Message}");
                return null;
            }
        }
    }
}