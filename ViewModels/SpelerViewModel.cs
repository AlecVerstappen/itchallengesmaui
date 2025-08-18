// ViewModels/SpelerViewModel.cs
using System.Text;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class SpelerViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Speler> spelers;

        private SpelerRepository _spelerRepository;

        [ObservableProperty]
        private Array geslacht;

        [ObservableProperty]
        public Speler selectedSpeler;
        public SpelerViewModel(SpelerRepository spelerRepository)
        {
            _spelerRepository = spelerRepository;
            RefreshSpelers();
            Geslacht = typeof(Geslacht).GetEnumValues();
            selectedSpeler = new Speler();
            Title = "Spelers";
        }

        [ObservableProperty]
        public string actieLabel = "Nieuwe speler toevoegen";

        partial void OnSelectedSpelerChanged(Speler value)
        {
            ValidationErrors = string.Empty;
            if (value == null || value.Id == 0)
            {
                ActieLabel = "Nieuwe speler toevoegen";
                SelectedSpeler ??= new Speler();
            }
            else
            {
                ActieLabel = "Speler wijzigen";
            }
        }

        private void RefreshSpelers()
        {
            Spelers = new ObservableCollection<Speler>(_spelerRepository.SpelerOphalen());
        }

        private bool Validate()
        {
            var errors = new StringBuilder();
            if (string.IsNullOrWhiteSpace(SelectedSpeler?.Voornaam))
            {
                errors.AppendLine("Voornaam mag niet leeg zijn.");
            }
            if (string.IsNullOrWhiteSpace(SelectedSpeler?.Naam))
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

            var result = _spelerRepository.ToevoegenSpeler(SelectedSpeler);
            if (result)
            {
                RefreshSpelers();
                SelectedSpeler = new Speler();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het toevoegen van de speler", "OK");
            }
        }

        [RelayCommand]
        public void Wijzigen()
        {
            if (SelectedSpeler is null || SelectedSpeler.Id == 0)
            {
                ValidationErrors = "Selecteer eerst een speler om te wijzigen.";
                return;
            }
            if (!Validate()) return;

            var result = _spelerRepository.WijzigenSpeler(SelectedSpeler);
            if (result)
            {
                RefreshSpelers();
                SelectedSpeler = new Speler();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het wijzigen van de speler", "OK");
            }
        }

        [RelayCommand]
        public void Verwijderen()
        {
            var result = _spelerRepository.VerwijderenSpeler(SelectedSpeler.Id);
            if (result)
            {
                RefreshSpelers();
                SelectedSpeler = new Speler();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het verwijderen van de speler", "OK");
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedSpeler = new Speler();
        }
    }
}