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

        public TeamsApiViewModel(SportsDbService sportsDbService)
        {
            _sportsDbService = sportsDbService;
            Title = "Teams API";
            // Initialize the collection to prevent null reference exceptions.
            Teams = new ObservableCollection<Team>();
        }

        [RelayCommand]
        private async Task GetTeamsAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                var teamList = await _sportsDbService.GetAllTeamsAsync();
                if (teamList?.Teams != null)
                {
                    Teams.Clear();
                    foreach (var team in teamList.Teams)
                    {
                        Teams.Add(team);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Failed to retrieve teams: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}