// ViewModels/WedstrijdViewModel.cs
namespace ITC2Wedstrijd.ViewModels
{
    public partial class WedstrijdViewModel : BaseViewModel
    {
        private readonly WedstrijdRepository _wedstrijdRepository;

        [ObservableProperty]
        public ObservableCollection<Wedstrijd> wedstrijden;

        public WedstrijdViewModel(WedstrijdRepository wedstrijdRepository)
        {
            _wedstrijdRepository = wedstrijdRepository;
            Title = "Wedstrijden";
            GetWedstrijden();
        }

        [RelayCommand]
        private void GetWedstrijden()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                var wedstrijdList = _wedstrijdRepository.WedstrijdOphalen();
                Wedstrijden = new ObservableCollection<Wedstrijd>(wedstrijdList);
            }
            catch (Exception ex)
            {
                Shell.Current.DisplayAlert("Error", $"Failed to retrieve matches: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}