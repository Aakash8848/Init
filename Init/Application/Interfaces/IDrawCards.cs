using Init.Domain.Entities;

namespace Init.Application.Interfaces
{
    public interface IDrawCards
    {
        public Card DealOne();
        public List<Card> DealMultipleCards(int count);
    }
}
