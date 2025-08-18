// ViewModels/BaseViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace ITC2Wedstrijd.ViewModels
{
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        private string title;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        private bool isBusy;

        public bool IsNotBusy => !isBusy;

        // --- Validation Properties Added ---
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasValidationErrors))]
        string validationErrors;

        public bool HasValidationErrors => !string.IsNullOrEmpty(ValidationErrors);
        // --- End of Validation Properties ---

        private async Task SafeNavigateAsync(string pageName)
        {
            try
            {
                await Shell.Current.GoToAsync(pageName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Navigation to {pageName} failed: {ex}");

                if (Application.Current?.MainPage != null)
                    await Application.Current.MainPage.DisplayAlert("Navigation Error", ex.Message, "OK");
            }
        }

        [RelayCommand]
        public async Task GoBackAsync()
        {
            await SafeNavigateAsync("..");
        }

        [RelayCommand]
        public async Task GoToClubsAsync()
        {
            await SafeNavigateAsync(nameof(ClubPage));
        }

        [RelayCommand]
        public async Task GoToCategoriënAsync()
        {
            await SafeNavigateAsync(nameof(CategoriePage));
        }

        [RelayCommand]
        public async Task GoToSportenAsync()
        {
            await SafeNavigateAsync(nameof(SportPage));
        }

        [RelayCommand]
        public async Task GoToSpelersAsync()
        {
            await SafeNavigateAsync(nameof(SpelerPage));
        }

        [RelayCommand]
        public async Task GoToPloegenAsync()
        {
            await SafeNavigateAsync(nameof(PloegPage));
        }

        [RelayCommand]
        public async Task GoToWedstrijdenAsync()
        {
            await SafeNavigateAsync(nameof(WedstrijdPage));
        }
    }
}