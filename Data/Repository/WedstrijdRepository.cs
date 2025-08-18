// Data/Repository/WedstrijdRepository.cs
using Dapper;
using ITC2Wedstrijd.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ITC2Wedstrijd.Data
{
    public class WedstrijdRepository : BaseRepository, IWedstrijdRepository
    {
        public IEnumerable<Wedstrijd> WedstrijdOphalen()
        {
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

        public bool ToevoegenWedstrijd(Wedstrijd wedstrijd)
        {
            string sql = @"INSERT INTO wedstrijden (datum, ploeg1id, ploeg2id, uitslagploeg1, uitslagploeg2)
                           VALUES (@Datum, @Ploeg1Id, @Ploeg2Id, @UitslagPloeg1, @UitslagPloeg2)";

            var parameters = new
            {
                Datum = wedstrijd.Datum,
                Ploeg1Id = wedstrijd.Ploeg1.Id,
                Ploeg2Id = wedstrijd.Ploeg2.Id,
                UitslagPloeg1 = wedstrijd.UitslagPloeg1,
                UitslagPloeg2 = wedstrijd.UitslagPloeg2
            };

            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                return db.Execute(sql, parameters) == 1;
            }
        }

        public bool WijzigenWedstrijd(Wedstrijd wedstrijd)
        {
            string sql = @"UPDATE wedstrijden
                           SET datum = @Datum,
                               ploeg1id = @Ploeg1Id,
                               ploeg2id = @Ploeg2Id,
                               uitslagploeg1 = @UitslagPloeg1,
                               uitslagploeg2 = @UitslagPloeg2
                           WHERE id = @Id";

            var parameters = new
            {
                Id = wedstrijd.Id,
                Datum = wedstrijd.Datum,
                Ploeg1Id = wedstrijd.Ploeg1.Id,
                Ploeg2Id = wedstrijd.Ploeg2.Id,
                UitslagPloeg1 = wedstrijd.UitslagPloeg1,
                UitslagPloeg2 = wedstrijd.UitslagPloeg2
            };

            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                return db.Execute(sql, parameters) == 1;
            }
        }

        public bool VerwijderenWedstrijd(int id)
        {
            string sql = @"DELETE FROM wedstrijden WHERE id = @Id";

            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                return db.Execute(sql, new { Id = id }) == 1;
            }
        }
    }
}