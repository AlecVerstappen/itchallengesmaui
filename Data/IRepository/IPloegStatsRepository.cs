using System.Collections.Generic;

namespace ITC2Wedstrijd.Data
{
    public interface IPloegStatsRepository
    {
        IEnumerable<PloegStats> GetAllPloegStats();
    }
}