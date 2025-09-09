namespace CardGame.Models
{
    public class Dealer : Player
    {
        public bool FirstCardHidden { get; set; } = true;

        public Dealer() : base("Dealer")
        {
        }

        public bool ShouldHit()
        {
            return GetHandValue() < 17;
        }

        public int GetVisibleHandValue()
        {
            if (FirstCardHidden && Hand.Count > 0)
            {
                var visibleCards = Hand.Skip(1).ToList();
                return CalculateHandValue(visibleCards);
            }
            return GetHandValue();
        }

        public void RevealHiddenCard()
        {
            FirstCardHidden = false;
        }
    }
}