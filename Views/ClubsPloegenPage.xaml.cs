// Views/ClubsPloegenPage.xaml.cs
namespace ITC2Wedstrijd.Views;

public partial class ClubsPloegenPage : ContentPage
{
    public ClubsPloegenPage(ClubsPloegenViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}