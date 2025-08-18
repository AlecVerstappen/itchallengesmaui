// ViewModels/ClubsPloegenViewModel.cs
using System.Linq;
using CommunityToolkit.Mvvm.Input;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class ClubsPloegenViewModel : BaseViewModel
    {
        private readonly PloegRepository _ploegRepository;
        private readonly PloegenSpelersRepository _ploegenSpelersRepository;

        [ObservableProperty]
        public ObservableCollection<ClubPloegenGroup> ploegenGroupedByClub;

        public ClubsPloegenViewModel(PloegRepository ploegRepository, PloegenSpelersRepository ploegenSpelersRepository)
        {
            _ploegRepository = ploegRepository;
            _ploegenSpelersRepository = ploegenSpelersRepository;
            Title = "Overzicht Ploegen per club";
            LoadData();
        }

        private void LoadData()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                var ploegen = _ploegRepository.PloegOphalen();
                var spelersInPloegen = _ploegenSpelersRepository.GetSpelersPerPloeg();

                var ploegenWithSpelers = ploegen.Select(p => new PloegWithSpelers(p)).ToList();

                foreach (var sp in spelersInPloegen)
                {
                    var ploegVM = ploegenWithSpelers.FirstOrDefault(pvm => pvm.Ploeg.Id == sp.Ploeg.Id);
                    if (ploegVM != null)
                    {
                        ploegVM.Spelers.Add(sp.Speler);
                    }
                }

                var grouped = ploegenWithSpelers
                    .OrderBy(p => p.Ploeg.Club.Naam)
                    .GroupBy(p => p.Ploeg.Club.Naam)
                    .Select(g => new ClubPloegenGroup(g.Key, g.OrderBy(p => p.Ploeg.Naam).ToList()));

                PloegenGroupedByClub = new ObservableCollection<ClubPloegenGroup>(grouped);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void ToggleSpelersVisibility(PloegWithSpelers ploeg)
        {
            if (ploeg != null)
            {
                ploeg.SpelersVisible = !ploeg.SpelersVisible;
            }
        }
    }
}