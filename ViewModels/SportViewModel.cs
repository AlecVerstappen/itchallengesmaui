// ViewModels/SportViewModel.cs
using System.Text;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class SportViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Sport> sporten;

        private ISportRepository _sportRepository;

        [ObservableProperty]
        public Sport selectedSport;
        public SportViewModel(SportRepository sportRepository)
        {
            _sportRepository = sportRepository;
            RefreshSporten();
            SelectedSport = new Sport();
            Title = "Sporten";
        }

        [ObservableProperty]
        public string actieLabel = "Nieuwe sport toevoegen";

        partial void OnSelectedSportChanged(Sport value)
        {
            ValidationErrors = string.Empty;
            if (value == null || value.Id == 0)
            {
                ActieLabel = "Nieuwe sport toevoegen";
                SelectedSport ??= new Sport();
            }
            else
            {
                ActieLabel = "Sport wijzigen";
            }
        }

        private void RefreshSporten()
        {
            Sporten = new ObservableCollection<Sport>(_sportRepository.SportOphalen());
        }

        private bool Validate()
        {
            var errors = new StringBuilder();
            if (string.IsNullOrWhiteSpace(SelectedSport?.Naam))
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

            var result = _sportRepository.ToevoegenSport(SelectedSport);
            if (result)
            {
                RefreshSporten();
                SelectedSport = new Sport();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het toevoegen van de sport", "OK");
            }
        }

        [RelayCommand]
        public void Wijzigen()
        {
            if (SelectedSport is null || SelectedSport.Id == 0)
            {
                ValidationErrors = "Selecteer eerst een sport om te wijzigen.";
                return;
            }
            if (!Validate()) return;

            var result = _sportRepository.WijzigenSport(selectedSport);
            if (result)
            {
                RefreshSporten();
                SelectedSport = new Sport();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het wijzigen van de sport", "OK");
            }
        }

        [RelayCommand]
        public void Verwijderen()
        {
            var result = _sportRepository.VerwijderenSport(SelectedSport.Id);
            if (result)
            {
                RefreshSporten();
                SelectedSport = new Sport();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het verwijderen van de sport", "OK");
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedSport = new Sport();
        }
    }
}