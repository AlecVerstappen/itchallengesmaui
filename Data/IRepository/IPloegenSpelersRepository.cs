// Data/IRepository/IPloegenSpelersRepository.cs
using System.Collections.Generic;

namespace ITC2Wedstrijd.Data
{
    public interface IPloegenSpelersRepository
    {
        IEnumerable<SpelerPloeg> GetSpelersPerPloeg();
    }
}