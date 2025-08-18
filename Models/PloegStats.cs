namespace ITC2Wedstrijd.Models
{
    public class PloegStats
    {
        public int PloegId { get; set; }
        public string PloegNaam { get; set; }
        public int Gewonnen { get; set; }
        public int Gelijk { get; set; }
        public int Verloren { get; set; }
    }
}