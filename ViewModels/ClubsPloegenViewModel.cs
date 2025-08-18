// ViewModels/ClubsPloegenViewModel.cs
using System.Linq;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class ClubsPloegenViewModel : BaseViewModel
    {
        private readonly PloegRepository _ploegRepository;

        [ObservableProperty]
        public ObservableCollection<ClubPloegenGroup> ploegenGroupedByClub;

        public ClubsPloegenViewModel(PloegRepository ploegRepository)
        {
            _ploegRepository = ploegRepository;
            Title = "Overzicht Ploegen per club";
            LoadPloegenGroupedByClub();
        }

        private void LoadPloegenGroupedByClub()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                var ploegen = _ploegRepository.PloegOphalen();
                var grouped = ploegen
                    .OrderBy(p => p.Club.Naam)
                    .GroupBy(p => p.Club.Naam)
                    .Select(g => new ClubPloegenGroup(g.Key, g.OrderBy(p => p.Naam).ToList()));

                PloegenGroupedByClub = new ObservableCollection<ClubPloegenGroup>(grouped);
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}