# Card-Games-Csharp

# Console Blackjack Game

A command-line blackjack game built in C# that follows standard blackjack rules.

## Features

- **Standard Blackjack Rules**: Hit, stand, dealer hits on 16 and stands on 17
- **Realistic Gameplay**: Hidden dealer card until player's turn is complete
- **Ace Handling**: Aces automatically adjust between 1 and 11 to optimize hand value
- **Bust Detection**: Automatic game ending when player or dealer exceeds 21
- **Clear Game State Display**: Shows both player and dealer hands with running totals

## How to Play

1. You and the dealer are each dealt two cards
2. Your cards are shown face up, dealer has one card hidden
3. Goal: Get as close to 21 as possible without going over
4. **Hit**: Take another card
5. **Stand**: Keep your current hand
6. Dealer automatically plays after your turn (hits on 16, stands on 17)
7. Closest to 21 without busting wins!

## Card Values

- **Number cards (2-10)**: Face value
- **Face cards (J, Q, K)**: Worth 10 points
- **Aces**: Worth 11, automatically becomes 1 if it would cause a bust

## Getting Started

### Prerequisites

- .NET 9.0 or later

### Running the Game

```bash
git clone https://github.com/djneill/cardgame.git
cd cardgame/CardGame
dotnet run
```

## Project Structure

```
CardGame/
├── Program.cs              # Main entry point
├── Models/                 # Game entities
│   ├── PlayingCardModel.cs # Card representation
│   ├── Player.cs           # Player logic and hand management
│   └── Dealer.cs           # Dealer-specific logic
├── Enums/                  # Card enumerations
│   ├── CardValue.cs        # Card values (Ace through King)
│   └── CardSuit.cs         # Card suits (Hearts, Clubs, Diamonds, Spades)
├── Decks/                  # Deck management
│   ├── Deck.cs             # Abstract deck base class
│   ├── BlackjackDeck.cs    # Blackjack-specific deck (deals 2 cards)
│   └── PokerDeck.cs        # Poker deck implementation (deals 5 cards)
└── Games/
    └── BlackJackGame.cs    # Main game logic and flow
```

## Sample Gameplay

```
=== BLACKJACK ===

=== GAME STATE ===

Dealers Hand:
[Hidden Card]
Seven of Hearts
Dealer Visible Total: 7

Player's Hand:
King of Spades
Five of Diamonds
Player Total: 15

--- YOUR TURN ---
Do you want to (H)it or (S)tand?
```

## Contributing

Feel free to fork this project and submit pull requests for any improvements!

## Future Enhancements

- [ ] Double down functionality
- [ ] Betting system
- [ ] Multiple rounds with score tracking
- [ ] Split hands for pairs
- [ ] Multiple players

## License

This project is open source and available under the [MIT License](LICENSE).
