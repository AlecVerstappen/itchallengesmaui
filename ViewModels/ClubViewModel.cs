// ViewModels/ClubViewModel.cs
using System.Text;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class ClubViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Club> clubs;

        private IClubRepository _clubRepository;

        [ObservableProperty]
        public Club selectedClub;
        public ClubViewModel(ClubRepository clubRepository)
        {
            _clubRepository = clubRepository;
            RefreshClubs();
            SelectedClub = new Club();
            Title = "Clubs";
        }

        [ObservableProperty]
        public string actieLabel = "Nieuwe club toevoegen";

        partial void OnSelectedClubChanged(Club value)
        {
            ValidationErrors = string.Empty;
            if (value == null || value.Id == 0)
            {
                ActieLabel = "Nieuwe club toevoegen";
                SelectedClub ??= new Club();
            }
            else
            {
                ActieLabel = "Club wijzigen";
            }
        }

        private void RefreshClubs()
        {
            Clubs = new ObservableCollection<Club>(_clubRepository.ClubOphalen());
        }

        private bool Validate()
        {
            var errors = new StringBuilder();
            if (string.IsNullOrWhiteSpace(SelectedClub?.Naam))
            {
                errors.AppendLine("Naam mag niet leeg zijn.");
            }

            ValidationErrors = errors.ToString().Trim();
            return !HasValidationErrors;
        }

        [RelayCommand]
        public void Toevoegen()
        {
            if (!Validate()) return;

            var result = _clubRepository.ToevoegenClub(SelectedClub);
            if (result)
            {
                RefreshClubs();
                SelectedClub = new Club();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het toevoegen van de club", "OK");
            }
        }

        [RelayCommand]
        public void Wijzigen()
        {
            if (SelectedClub is null || SelectedClub.Id == 0)
            {
                ValidationErrors = "Selecteer eerst een club om te wijzigen.";
                return;
            }
            if (!Validate()) return;

            var result = _clubRepository.WijzigenClub(selectedClub);
            if (result)
            {
                RefreshClubs();
                SelectedClub = new Club();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het wijzigen van de club", "OK");
            }
        }

        [RelayCommand]
        public void Verwijderen()
        {
            var result = _clubRepository.VerwijderenClub(SelectedClub.Id);
            if (result)
            {
                RefreshClubs();
                SelectedClub = new Club();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het verwijderen van de club", "OK");
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedClub = new Club();
        }
    }
}