namespace LearnDI.Controllers
{
    public class CartStatistics : ICartStatistics
    {
        public Guid Id { get; } = Guid.NewGuid();
        private int _totalCartsCreated = 0;

        public int TotalCartsCreated => _totalCartsCreated;

        public void Increment()
        {
            _totalCartsCreated++;
        }
    }
}
