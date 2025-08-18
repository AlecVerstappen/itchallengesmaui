// Models/PloegWithSpelers.cs
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace ITC2Wedstrijd.Models
{
    public partial class PloegWithSpelers : ObservableObject
    {
        public Ploeg Ploeg { get; set; }
        public ObservableCollection<Speler> Spelers { get; set; }

        [ObservableProperty]
        private bool spelersVisible;

        public PloegWithSpelers(Ploeg ploeg)
        {
            Ploeg = ploeg;
            Spelers = new ObservableCollection<Speler>();
            SpelersVisible = false;
        }
    }
}