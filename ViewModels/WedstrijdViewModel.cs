// ViewModels/WedstrijdViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ITC2Wedstrijd.Data;
using ITC2Wedstrijd.Models;
using System;
using System.Collections.ObjectModel;
using System.Linq;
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
            if (value != null && value.Id != 0)
            {
                ActieLabel = "Wedstrijd wijzigen";
                // Ensure the picker objects are correctly set from the main Ploegen list
                SelectedWedstrijd.Ploeg1 = Ploegen.FirstOrDefault(p => p.Id == value.Ploeg1?.Id);
                SelectedWedstrijd.Ploeg2 = Ploegen.FirstOrDefault(p => p.Id == value.Ploeg2?.Id);
            }
            else
            {
                ActieLabel = "Nieuwe Wedstrijd toevoegen";
            }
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