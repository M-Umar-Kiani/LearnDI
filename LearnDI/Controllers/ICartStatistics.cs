namespace LearnDI.Controllers
{
    public interface ICartStatistics
    {
        Guid Id { get; }
        int TotalCartsCreated { get; }
        void Increment();
    }
}
