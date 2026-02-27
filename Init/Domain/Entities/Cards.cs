namespace Init.Domain.Entities
{
   
        public enum Suit
        {
            Hearts,
            Spades,
            Club,
            Diamond
        }
        public enum Cardss
        {
            Two, 
            Three,
            Four,
            Five,
            Six,
            Seven,
            Eight,
            Nine,
            Jack,
            Queen,
            King,
            Ace
        }
        public class Card
        {
            public Suit suit { get; set; }
            public Cardss cardss { get; set; }
        }
    
}
