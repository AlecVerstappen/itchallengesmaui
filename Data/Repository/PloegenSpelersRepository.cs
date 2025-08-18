// Data/Repository/PloegenSpelersRepository.cs
namespace ITC2Wedstrijd.Data
{
    public class PloegenSpelersRepository : BaseRepository, IPloegenSpelersRepository
    {
        public IEnumerable<SpelerPloeg> GetSpelersPerPloeg()
        {
            string sql = @"
                SELECT 
                    sp.*, 
                    s.*, 
                    p.*
                FROM spelersploegen sp
                INNER JOIN spelers s ON sp.spelerid = s.id
                INNER JOIN ploegen p ON sp.ploegid = p.id
                ORDER BY p.naam, s.naam, s.voornaam";

            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                var spelerPloeg = db.Query<SpelerPloeg, Speler, Ploeg, SpelerPloeg>(
                    sql,
                    (sp, speler, ploeg) =>
                    {
                        sp.Speler = speler;
                        sp.Ploeg = ploeg;
                        return sp;
                    },
                    splitOn: "id,id,id" // Corrected splitOn parameter
                ).ToList();
                return spelerPloeg;
            }
        }
    }
}