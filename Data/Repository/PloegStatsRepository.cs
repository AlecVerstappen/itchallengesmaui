namespace ITC2Wedstrijd.Data
{
    public class PloegStatsRepository : BaseRepository, IPloegStatsRepository
    {
        public IEnumerable<PloegStats> GetAllPloegStats()
        {
            string sql = @"
                SELECT
                    p.id as PloegId,
                    p.naam as PloegNaam,
                    COALESCE(SUM(CASE WHEN w.ploeg1id = p.id AND w.uitslagploeg1 > w.uitslagploeg2 THEN 1 WHEN w.ploeg2id = p.id AND w.uitslagploeg2 > w.uitslagploeg1 THEN 1 ELSE 0 END), 0) as Gewonnen,
                    COALESCE(SUM(CASE WHEN w.uitslagploeg1 = w.uitslagploeg2 THEN 1 ELSE 0 END), 0) as Gelijk,
                    COALESCE(SUM(CASE WHEN w.ploeg1id = p.id AND w.uitslagploeg1 < w.uitslagploeg2 THEN 1 WHEN w.ploeg2id = p.id AND w.uitslagploeg2 < w.uitslagploeg1 THEN 1 ELSE 0 END), 0) as Verloren
                FROM
                    ploegen p
                LEFT JOIN
                    wedstrijden w ON (p.id = w.ploeg1id OR p.id = w.ploeg2id) AND (w.uitslagploeg1 IS NOT NULL AND w.uitslagploeg2 IS NOT NULL)
                GROUP BY
                    p.id, p.naam
                ORDER BY
                    p.naam;";

            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                return db.Query<PloegStats>(sql).ToList();
            }
        }
    }
}