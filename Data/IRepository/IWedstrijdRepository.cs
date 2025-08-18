// Data/IRepository/IWedstrijdRepository.cs
using ITC2Wedstrijd.Models;
using System.Collections.Generic;

namespace ITC2Wedstrijd.Data
{
    public interface IWedstrijdRepository
    {
        IEnumerable<Wedstrijd> WedstrijdOphalen();
        bool ToevoegenWedstrijd(Wedstrijd wedstrijd);
        bool WijzigenWedstrijd(Wedstrijd wedstrijd);
        bool VerwijderenWedstrijd(int id);
    }
}