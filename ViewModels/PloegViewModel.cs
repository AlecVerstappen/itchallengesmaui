// ViewModels/PloegViewModel.cs
using System.Text;
using System.Threading.Tasks;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class PloegViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Ploeg> ploegen;

        [ObservableProperty]
        public ObservableCollection<Sport> sporten;

        [ObservableProperty]
        public ObservableCollection<Club> clubs;

        [ObservableProperty]
        public ObservableCollection<Categorie> categoriën;

        [ObservableProperty]
        public Ploeg selectedPloeg;

        [ObservableProperty]
        public string actieLabel = "Nieuwe ploeg toevoegen";

        private PloegRepository _ploegRepository;
        private ClubRepository _clubRepository;
        private SportRepository _sportRepository;
        private CategorieRepository _categorieRepository;

        public PloegViewModel(PloegRepository ploegRepository, ClubRepository clubRepository, SportRepository sportRepository, CategorieRepository categorieRepository)
        {
            _ploegRepository = ploegRepository;
            _clubRepository = clubRepository;
            _sportRepository = sportRepository;
            _categorieRepository = categorieRepository;
            RefreshPloegen();
            Clubs = new ObservableCollection<Club>(_clubRepository.ClubOphalen());
            Sporten = new ObservableCollection<Sport>(_sportRepository.SportOphalen());
            Categoriën = new ObservableCollection<Categorie>(_categorieRepository.CategorieOphalen());

            SelectedPloeg = new Ploeg();
            Title = "Ploegen";
        }

        private bool Validate()
        {
            var errors = new StringBuilder();
            if (string.IsNullOrWhiteSpace(SelectedPloeg?.Naam))
            {
                errors.AppendLine("Naam mag niet leeg zijn.");
            }
            if (SelectedPloeg?.Categorie is null)
            {
                errors.AppendLine("Selecteer een categorie.");
            }
            if (SelectedPloeg?.Club is null)
            {
                errors.AppendLine("Selecteer een club.");
            }
            if (SelectedPloeg?.Sport is null)
            {
                errors.AppendLine("Selecteer een sport.");
            }

            ValidationErrors = errors.ToString().Trim();
            return !HasValidationErrors;
        }

        [RelayCommand]
        public void Toevoegen()
        {
            if (!Validate()) return;

            var result = _ploegRepository.ToevoegenPloeg(SelectedPloeg);
            if (result)
            {
                RefreshPloegen();
                SelectedPloeg = new Ploeg();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het toevoegen van de ploeg", "OK");
            }
        }

        [RelayCommand]
        public void Wijzigen()
        {
            if (SelectedPloeg is null || SelectedPloeg.Id == 0)
            {
                ValidationErrors = "Selecteer eerst een ploeg om te wijzigen.";
                return;
            }
            if (!Validate()) return;

            var result = _ploegRepository.WijzigenPloeg(SelectedPloeg);
            if (result)
            {
                RefreshPloegen();
                SelectedPloeg = new Ploeg();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het wijzigen van de ploeg", "OK");
            }
        }

        [RelayCommand]
        public void Verwijderen()
        {
            var result = _ploegRepository.VerwijderenPloeg(SelectedPloeg.Id);
            if (result)
            {
                RefreshPloegen();
                SelectedPloeg = new Ploeg();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het verwijderen van de ploeg", "OK");
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedPloeg = new Ploeg();
        }

        [RelayCommand]
        public async Task GoToToewijzen()
        {
            if (SelectedPloeg.Id == 0)
            {
                await Shell.Current.DisplayAlert("Fout", "Je moet eerst een ploeg selecteren!", "OK");
            }
            else
            {
                await Shell.Current.GoToAsync(nameof(ToewijzenPage), true, new Dictionary<string, object>
                {
                    {"Ploeg", SelectedPloeg }
                });
            }
        }

        partial void OnSelectedPloegChanged(Ploeg value)
        {
            ValidationErrors = string.Empty;
            if (value == null || value.Id == 0)
            {
                ActieLabel = "Nieuwe ploeg toevoegen";
                SelectedPloeg ??= new Ploeg();
            }
            else
            {
                ActieLabel = "Ploeg wijzigen";
            }
        }

        private void RefreshPloegen()
        {
            Ploegen = new ObservableCollection<Ploeg>(_ploegRepository.PloegOphalen());
        }
    }
}