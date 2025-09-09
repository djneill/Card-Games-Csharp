namespace CardGame.Models
{
    public class Player
    {
        public List<PlayingCardModel> Hand { get; set; } = new List<PlayingCardModel>();
        public string Name { get; set; }

        public Player(string name)
        {
            Name = name;
        }

        public void AddCard(PlayingCardModel card)
        {
            Hand.Add(card);
        }

        public int CalculateHandValue(List<PlayingCardModel> cards)
        {
            int total = 0;
            int aces = 0;

            foreach (var card in cards)
            {
                if (card.Value == CardValue.Ace)
                {
                    aces++;
                    total += 11;
                }
                else if (card.Value == CardValue.Jack || card.Value == CardValue.Queen || card.Value == CardValue.King)
                {
                    total += 10;
                }
                else
                {
                    total += (int)card.Value + 1; // enum is 0-based, add 1 for face value
                }
            }

            // Handle aces
            while (total > 21 && aces > 0)
            {
                total -= 10;
                aces--;
            }

            return total;
        }

        public int GetHandValue()
        {
            return CalculateHandValue(Hand);
        }

        public bool IsBust()
        {
            return GetHandValue() > 21;
        }

        public void ClearHand()
        {
            Hand.Clear();
        }
    }
}