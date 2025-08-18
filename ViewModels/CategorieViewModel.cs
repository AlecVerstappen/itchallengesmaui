// ViewModels/CategorieViewModel.cs
using System.Text;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class CategorieViewModel : BaseViewModel
    {
        [ObservableProperty]
        public ObservableCollection<Categorie> categoriën;

        private ICategorieRepository _categorieRepository;

        [ObservableProperty]
        private Array categorieType;

        [ObservableProperty]
        public Categorie selectedCategorie;
        public CategorieViewModel(CategorieRepository categorieRepository)
        {
            _categorieRepository = categorieRepository;
            RefreshCategoriën();
            CategorieType = typeof(CategorieType).GetEnumValues();
            selectedCategorie = new Categorie();
            Title = "Categoriën";
        }

        [ObservableProperty]
        public string actieLabel = "Nieuwe categorie toevoegen";

        partial void OnSelectedCategorieChanged(Categorie value)
        {
            ValidationErrors = string.Empty;
            if (value == null || value.Id == 0)
            {
                ActieLabel = "Nieuwe categorie toevoegen";
                SelectedCategorie ??= new Categorie();
            }
            else
            {
                ActieLabel = "Categorie wijzigen";
            }
        }

        private void RefreshCategoriën()
        {
            Categoriën = new ObservableCollection<Categorie>(_categorieRepository.CategorieOphalen());
        }

        private bool Validate()
        {
            var errors = new StringBuilder();
            if (string.IsNullOrWhiteSpace(SelectedCategorie?.Naam))
            {
                errors.AppendLine("Naam mag niet leeg zijn.");
            }
            if (SelectedCategorie.MaxLeeftijd < SelectedCategorie.MinLeeftijd)
            {
                errors.AppendLine("Maximum leeftijd moet groter dan of gelijk aan minimum leeftijd zijn.");
            }

            ValidationErrors = errors.ToString().Trim();
            return !HasValidationErrors;
        }

        [RelayCommand]
        public void Toevoegen()
        {
            if (!Validate()) return;

            var result = _categorieRepository.ToevoegenCategorie(selectedCategorie);
            if (result)
            {
                RefreshCategoriën();
                SelectedCategorie = new Categorie();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het toevoegen van de categorie", "OK");
            }
        }

        [RelayCommand]
        public void Wijzigen()
        {
            if (SelectedCategorie is null || SelectedCategorie.Id == 0)
            {
                ValidationErrors = "Selecteer eerst een categorie om te wijzigen.";
                return;
            }
            if (!Validate()) return;

            var result = _categorieRepository.WijzigenCategorie(selectedCategorie);
            if (result)
            {
                RefreshCategoriën();
                SelectedCategorie = new Categorie();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het wijzigen van de categorie", "OK");
            }
        }

        [RelayCommand]
        public void Verwijderen()
        {
            var result = _categorieRepository.VerwijderenCategorie(SelectedCategorie.Id);
            if (result)
            {
                RefreshCategoriën();
                SelectedCategorie = new Categorie();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Er is een fout opgetreden bij het verwijderen van de categorie", "OK");
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedCategorie = new Categorie();
        }
    }
}