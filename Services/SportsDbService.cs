using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using ITC2Wedstrijd.Models;

namespace ITC2Wedstrijd.Services
{
    public class SportsDbService
    {
        private readonly HttpClient _httpClient;

        public SportsDbService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<TeamList> GetAllTeamsAsync()
        {
            var url = "https://www.thesportsdb.com/api/v1/json/3/search_all_teams.php?s=Soccer&c=Belgium";
            try
            {
                // Sends a GET request and deserializes the JSON response.
                return await _httpClient.GetFromJsonAsync<TeamList>(url);
            }
            catch (HttpRequestException e)
            {
                // Log the error for debugging purposes.
                System.Diagnostics.Debug.WriteLine($"API Request Error: {e.Message}");
                return null;
            }
        }
    }
}