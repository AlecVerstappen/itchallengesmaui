using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITC2Wedstrijd.Models;
using ITC2Wedstrijd.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class TeamsApiViewModel : BaseViewModel
    {
        private readonly SportsDbService _sportsDbService;

        [ObservableProperty]
        private ObservableCollection<Team> teams;

        [ObservableProperty]
        private string searchTerm;

        public TeamsApiViewModel(SportsDbService sportsDbService)
        {
            _sportsDbService = sportsDbService;
            Title = "Teams API";
            Teams = new ObservableCollection<Team>();
            // Load all teams when the page is first created.
            Task.Run(GetTeamsAsync);
        }

        [RelayCommand]
        private async Task GetTeamsAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                TeamList teamList;
                if (string.IsNullOrWhiteSpace(SearchTerm))
                {
                    // If search term is empty, get all teams.
                    teamList = await _sportsDbService.GetAllTeamsAsync();
                }
                else
                {
                    // If there is a search term, search for that team.
                    teamList = await _sportsDbService.SearchTeamsAsync(SearchTerm);
                }

                if (teamList?.Teams != null)
                {
                    Teams.Clear();
                    foreach (var team in teamList.Teams)
                    {
                        Teams.Add(team);
                    }
                }
                else
                {
                    // Clear the list if no teams are found.
                    Teams.Clear();
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Could not retrieve teams: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}