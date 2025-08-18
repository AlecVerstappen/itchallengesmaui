// Data/Repository/WedstrijdRepository.cs
namespace ITC2Wedstrijd.Data
{
    public class WedstrijdRepository : BaseRepository, IWedstrijdRepository
    {
        public IEnumerable<Wedstrijd> WedstrijdOphalen()
        {
            // SQL query to join wedstrijden with the ploegen table twice
            string sql = @"
                SELECT 
                    w.*, 
                    p1.*, 
                    p2.*
                FROM wedstrijden w
                INNER JOIN ploegen p1 ON w.ploeg1id = p1.id
                INNER JOIN ploegen p2 ON w.ploeg2id = p2.id
                ORDER BY w.datum DESC, w.id DESC";

            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                // Dapper multi-mapping to populate Wedstrijd with its two Ploeg objects
                var wedstrijden = db.Query<Wedstrijd, Ploeg, Ploeg, Wedstrijd>(
                    sql,
                    (wedstrijd, ploeg1, ploeg2) =>
                    {
                        wedstrijd.Ploeg1 = ploeg1;
                        wedstrijd.Ploeg2 = ploeg2;
                        return wedstrijd;
                    },
                    splitOn: "id,id"
                ).ToList();
                return wedstrijden;
            }
        }
    }
}