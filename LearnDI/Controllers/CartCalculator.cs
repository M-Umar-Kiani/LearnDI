namespace LearnDI.Controllers
{
    public class CartCalculator : ICartCalculator
    {
        public Guid Id { get; } = Guid.NewGuid();

    }
}
