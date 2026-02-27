
using Init.Application.Interfaces;
using Init.Domain.Entities;


namespace Init.Application.Services
{
    public class DrawCards : IDrawCards
    {
        private readonly List<Card> cards;
        private readonly Random random = new();
        public DrawCards()
        {
            CreateDeck();
            ShuffleCards();
        }
        private List<Card> CreateDeck()
        {
            var deck = new List<Card>();
            return deck;

        }
        public void ShuffleCards()
        {
            for (int i =cards.Count -1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (cards[i], cards[j]) = (cards[j], cards[i]);
            }
        }
        
        public Card DealOne()
        {
            if(cards.Count == 0)
            {
                throw new Exception("Create a new deck");
            }
            var dealCard = cards[0];
            cards.RemoveAt(0);

            return dealCard;
        }

        public List<Card> DealMultipleCards(int count)
        {
            if(count > cards.Count)
            {
                throw new Exception("Not Enough Cards");

            }
            var dealtCards = cards.Take(count).ToList();
            cards.RemoveRange(0, count);

            return dealtCards;
        }
        public int RemainingCards => cards.Count();

    }
}

