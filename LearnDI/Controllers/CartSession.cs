namespace LearnDI.Controllers
{
    public class CartSession : ICartSession
    {
        public Guid Id { get; } = Guid.NewGuid();
    }
}
