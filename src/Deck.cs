namespace ScoundrelCS
{
    public class Deck
    {
        //The suits:
        List<string> suits = ["H", "D", "C", "S"];
        //Every card
        List<string> values = ["A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K"];

        //Creating the Decks:
        private List<Card> deck = new List<Card>();
        public List<Card> scoundrelDeck = new List<Card>();

        public Deck()
        {
            this.CreateDeck();
            this.PrepareDeck();
            this.ShuffleDeck();
        }

        public void CreateDeck()
        {
            this.deck = new List<Card>();
            foreach (var suit in suits)
            {
                foreach (var value in values)
                {
                    var card = new Card(suit, value);
                    this.deck.Add(card);
                }
            }
        }

        public void PrepareDeck()
        {
            //Search for the Red Royal and Aces, then remove from the Deck
            foreach (var card in this.deck)
            {
                if (card.suit == "H" || card.suit == "D")
                {
                    if (card.value == "A" || card.value == "K" || card.value == "Q" || card.value == "J")
                    {
                        continue;
                    }
                    else
                    {
                        this.scoundrelDeck.Add(card);
                    }
                }
                else
                {
                    this.scoundrelDeck.Add(card);
                }
            }
        }

        public void ShuffleDeck()
        {
            //Shuffle Cards with the Fisher-Yates Algorithm
            Random rand = new Random();
            for (int i = this.scoundrelDeck.Count() - 1; i > 1; i--)
            {
                int j = rand.Next(i + 1);
                Card T = this.scoundrelDeck[j];
                this.scoundrelDeck[j] = this.scoundrelDeck[i];
                this.scoundrelDeck[i] = T;
            }
        }

        public Card? TakeCard()
        {
            //Takes the first card of the deck
            if (this.scoundrelDeck.Count > 0)
            {
                var card = this.scoundrelDeck[0];
                this.scoundrelDeck.RemoveAt(0);
                return card;
            }
            //Return null if the deck is empty - Good for checking the win condition
            return null;
        }


        //-Debug-
        public void PrintDeck()
        {
            foreach (var card in this.scoundrelDeck)
            {
                card.PrintCard();
            }
        }
    }
}
