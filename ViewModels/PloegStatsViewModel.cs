using CommunityToolkit.Mvvm.ComponentModel;
using ITC2Wedstrijd.Data;
using ITC2Wedstrijd.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class PloegStatsViewModel : BaseViewModel
    {
        private readonly PloegRepository _ploegRepository;
        private readonly PloegStatsRepository _ploegStatsRepository;
        private List<PloegStats> _allStats;

        [ObservableProperty]
        public ObservableCollection<Ploeg> ploegen;

        [ObservableProperty]
        private Ploeg selectedPloeg;

        [ObservableProperty]
        private PloegStats displayedStats;

        public PloegStatsViewModel(PloegRepository ploegRepository, PloegStatsRepository ploegStatsRepository)
        {
            _ploegRepository = ploegRepository;
            _ploegStatsRepository = ploegStatsRepository;
            Title = "Team Statistieken";

            DisplayedStats = new PloegStats { PloegNaam = "Selecteer een ploeg" };
            LoadInitialData();
        }

        private void LoadInitialData()
        {
            Ploegen = new ObservableCollection<Ploeg>(_ploegRepository.PloegOphalen());
            _allStats = _ploegStatsRepository.GetAllPloegStats().ToList();
        }

        partial void OnSelectedPloegChanged(Ploeg value)
        {
            if (value != null)
            {
                var stats = _allStats.FirstOrDefault(s => s.PloegId == value.Id);

                // If stats are found, replace the entire DisplayedStats object.
                // This triggers the UI to update.
                if (stats != null)
                {
                    DisplayedStats = stats;
                }
                else
                {
                    // If a team has played no matches, show its name with 0 stats.
                    DisplayedStats = new PloegStats { PloegNaam = value.Naam };
                }
            }
            else
            {
                // When nothing is selected, show the default message.
                DisplayedStats = new PloegStats { PloegNaam = "Selecteer een ploeg" };
            }
        }
    }
}