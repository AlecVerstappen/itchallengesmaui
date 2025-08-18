// Models/ClubPloegenGroup.cs
using System.Collections.ObjectModel;
using System.Collections.Generic;

namespace ITC2Wedstrijd.Models
{
    public class ClubPloegenGroup : ObservableCollection<PloegWithSpelers>
    {
        public string ClubName { get; private set; }

        public ClubPloegenGroup(string clubName, List<PloegWithSpelers> ploegen) : base(ploegen)
        {
            ClubName = clubName;
        }
    }
}