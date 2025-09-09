using CardGame.Models;

namespace CardGame.Games
{
    public class BlackJackGame
    {
        private BlackjackDeck deck;
        private Player player;
        private Dealer dealer;

        public BlackJackGame()
        {
            deck = new BlackjackDeck();
            player = new Player("Player");
            dealer = new Dealer();
        }

        public void StartGame()
        {
            player.ClearHand();
            dealer.ClearHand();
            dealer.FirstCardHidden = true;

            DealInitialCards();

            Console.WriteLine("=== BLACKJACK ===");
            DisplayGameState(showDealerCards: false);

            if (player.GetHandValue() == 21)
            {
                Console.WriteLine("BLACKJACK! You got 21!");
                dealer.RevealHiddenCard();
                DisplayGameState(showDealerCards: true);
                DetermineWinner();
                return;
            }

            PlayerTurn();

            if (!player.IsBust())
            {
                DealerTurn();
            }

            DetermineWinner();
        }

        private void DealInitialCards()
        {
            player.AddCard(deck.RequestCard());
            dealer.AddCard(deck.RequestCard());

            player.AddCard(deck.RequestCard());
            dealer.AddCard(deck.RequestCard());
        }

        private bool CheckPlayerBust()
        {
            if (player.IsBust())
            {
                DisplayGameState(showDealerCards: false);
                Console.WriteLine("BUST! You went over 21!");
                return true;
            }
            return false;
        }

        private void PlayerTurn()
        {
            while (true)
            {
                Console.WriteLine("\n--- YOUR TURN ---");
                DisplayGameState(showDealerCards: false);

                // Check for bust at start of turn
                if (CheckPlayerBust())
                {
                    return;
                }

                Console.WriteLine("Do you want to (H)it or (S)tand?");
                string input = Console.ReadLine()?.ToUpper().Trim();

                if (input == "H" || input == "HIT")
                {
                    var newCard = deck.RequestCard();
                    player.AddCard(newCard);
                    Console.WriteLine($"\nYou drew: {newCard.Value} of {newCard.Suit}");

                    // Check for bust after drawing
                    if (CheckPlayerBust())
                    {
                        return;
                    }
                }
                else if (input == "S" || input == "STAND")
                {
                    Console.WriteLine("You chose to stand.");
                    return;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter H for Hit or S for Stand.");
                }
            }
        }

        private void DealerTurn()
        {
            Console.WriteLine("\n--- DEALER'S TURN ---");
            dealer.RevealHiddenCard();
            DisplayGameState(showDealerCards: true);

            if (dealer.GetHandValue() >= 17)
            {
                Console.WriteLine($"Dealer stands with {dealer.GetHandValue()}");
                return;
            }

            while (dealer.ShouldHit())
            {
                Console.WriteLine("Dealer hits...");
                var newCard = deck.RequestCard();
                dealer.AddCard(newCard);
                Console.WriteLine($"Dealer drew: {newCard.Value} of {newCard.Suit}");

                DisplayGameState(showDealerCards: true);

                if (dealer.IsBust())
                {
                    Console.WriteLine("Dealer busts!");
                    return;
                }

                System.Threading.Thread.Sleep(1000);
            }

            Console.WriteLine($"Dealer stands with {dealer.GetHandValue()}");
        }

        private void DetermineWinner()
        {
            Console.WriteLine("\n=== FINAL RESULTS ===");
            DisplayGameState(showDealerCards: true);

            int playerValue = player.GetHandValue();
            int dealerValue = dealer.GetHandValue();

            Console.WriteLine($"Your final total: {playerValue}");
            Console.WriteLine($"Dealer's final total: {dealerValue}");
            Console.WriteLine();

            if (player.IsBust())
            {
                Console.WriteLine("You busted! Dealer wins!");
            }
            else if (dealer.IsBust())
            {
                Console.WriteLine("Dealer busted! You win!");
            }
            else if (playerValue == dealerValue)
            {
                Console.WriteLine("It's a push! (Tie)");
            }
            else if (playerValue > dealerValue)
            {
                Console.WriteLine("You win!");
            }
            else
            {
                Console.WriteLine("Dealer wins!");
            }
        }

        private void DisplayGameState(bool showDealerCards = false)
        {
            Console.WriteLine();
            Console.WriteLine("=== GAME STATE ===");
            Console.WriteLine();

            // Dealers Hand
            Console.WriteLine("Dealers Hand:");

            if (showDealerCards || !dealer.FirstCardHidden)
            {
                foreach (var card in dealer.Hand)
                {
                    Console.WriteLine($"{card.Value} of {card.Suit}");
                }
                Console.WriteLine($"Dealer Total: {dealer.GetHandValue()}");
            }
            else
            {
                Console.WriteLine("[Hidden Card]");

                for (int i = 1; i < dealer.Hand.Count; i++)
                {
                    var card = dealer.Hand[i];
                    Console.WriteLine($"{card.Value} of {card.Suit}");
                }
                Console.WriteLine($"Dealer Visible Total: {dealer.GetVisibleHandValue()}");
            }

            // Players Hand
            Console.WriteLine();
            Console.WriteLine($"{player.Name}'s Hand:");

            foreach (var card in player.Hand)
            {
                Console.WriteLine($"{card.Value} of {card.Suit}");
            }
            Console.WriteLine($"{player.Name} Total: {player.GetHandValue()}");
            Console.WriteLine();
        }
    }
}