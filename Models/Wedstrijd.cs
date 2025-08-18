// Models/Wedstrijd.cs
namespace ITC2Wedstrijd.Models
{
    public class Wedstrijd
    {
        public int Id { get; set; }
        public int Ploeg1Id { get; set; }
        public int Ploeg2Id { get; set; }
        public Ploeg Ploeg1 { get; set; }
        public Ploeg Ploeg2 { get; set; }

        [DataType(DataType.Date)]
        public DateTime Datum { get; set; }
        public int UitslagPloeg1 { get; set; }
        public int UitslagPloeg2 { get; set; }

        // New property for display text
        public string WedstrijdInfo => $"{Datum:dd/MM/yyyy}: {Ploeg1?.Naam} - {Ploeg2?.Naam} ({UitslagPloeg1}-{UitslagPloeg2})";
    }
}