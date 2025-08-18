// ViewModels/WedstrijdViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITC2Wedstrijd.Data;
using ITC2Wedstrijd.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class WedstrijdViewModel : BaseViewModel
    {
        private readonly WedstrijdRepository _wedstrijdRepository;
        private readonly PloegRepository _ploegRepository;

        [ObservableProperty]
        public ObservableCollection<Wedstrijd> wedstrijden;

        [ObservableProperty]
        public ObservableCollection<Ploeg> ploegen;

        [ObservableProperty]
        public Wedstrijd selectedWedstrijd;

        [ObservableProperty]
        public string actieLabel = "Nieuwe Wedstrijd toevoegen";

        public WedstrijdViewModel(WedstrijdRepository wedstrijdRepository, PloegRepository ploegRepository)
        {
            _wedstrijdRepository = wedstrijdRepository;
            _ploegRepository = ploegRepository;
            Title = "Wedstrijden";

            GetWedstrijden();
            Ploegen = new ObservableCollection<Ploeg>(_ploegRepository.PloegOphalen());
            SelectedWedstrijd = new Wedstrijd { Datum = DateTime.Now };
        }

        partial void OnSelectedWedstrijdChanged(Wedstrijd value)
        {
            ValidationErrors = string.Empty;
            if (value != null && value.Id != 0)
            {
                ActieLabel = "Wedstrijd wijzigen";
                SelectedWedstrijd.Ploeg1 = Ploegen.FirstOrDefault(p => p.Id == value.Ploeg1?.Id);
                SelectedWedstrijd.Ploeg2 = Ploegen.FirstOrDefault(p => p.Id == value.Ploeg2?.Id);
            }
            else
            {
                ActieLabel = "Nieuwe Wedstrijd toevoegen";
                SelectedWedstrijd ??= new Wedstrijd { Datum = DateTime.Now };
            }
        }

        private bool Validate()
        {
            var errors = new StringBuilder();
            if (SelectedWedstrijd?.Ploeg1 is null)
            {
                errors.AppendLine("Ploeg 1 mag niet leeg zijn.");
            }
            if (SelectedWedstrijd?.Ploeg2 is null)
            {
                errors.AppendLine("Ploeg 2 mag niet leeg zijn.");
            }
            if (SelectedWedstrijd?.Ploeg1 is not null && SelectedWedstrijd.Ploeg1.Id == SelectedWedstrijd.Ploeg2?.Id)
            {
                errors.AppendLine("Ploeg 1 moet verschillend zijn van ploeg 2.");
            }

            ValidationErrors = errors.ToString().Trim();
            return !HasValidationErrors;
        }

        [RelayCommand]
        private void GetWedstrijden()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                Wedstrijden = new ObservableCollection<Wedstrijd>(_wedstrijdRepository.WedstrijdOphalen());
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void Toevoegen()
        {
            if (!Validate()) return;

            if (_wedstrijdRepository.ToevoegenWedstrijd(SelectedWedstrijd))
            {
                GetWedstrijden();
                Deselecteren();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Toevoegen van wedstrijd mislukt.", "OK");
            }
        }

        [RelayCommand]
        public void Wijzigen()
        {
            if (SelectedWedstrijd is null || SelectedWedstrijd.Id == 0)
            {
                ValidationErrors = "Selecteer eerst een wedstrijd om te wijzigen.";
                return;
            }
            if (!Validate()) return;

            if (_wedstrijdRepository.WijzigenWedstrijd(SelectedWedstrijd))
            {
                GetWedstrijden();
                Deselecteren();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Wijzigen van wedstrijd mislukt.", "OK");
            }
        }

        [RelayCommand]
        public void Verwijderen()
        {
            if (SelectedWedstrijd is null || SelectedWedstrijd.Id == 0)
            {
                ValidationErrors = "Selecteer eerst een wedstrijd om te verwijderen.";
                return;
            }

            if (_wedstrijdRepository.VerwijderenWedstrijd(SelectedWedstrijd.Id))
            {
                GetWedstrijden();
                Deselecteren();
            }
            else
            {
                Shell.Current.DisplayAlert("Fout", "Verwijderen van wedstrijd mislukt.", "OK");
            }
        }

        [RelayCommand]
        public void Deselecteren()
        {
            SelectedWedstrijd = new Wedstrijd { Datum = DateTime.Now };
        }
    }
}