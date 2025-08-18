// Data/IRepository/IWedstrijdRepository.cs
namespace ITC2Wedstrijd.Data
{
    public interface IWedstrijdRepository
    {
        IEnumerable<Wedstrijd> WedstrijdOphalen();
    }
}