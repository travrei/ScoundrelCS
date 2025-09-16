using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace ScoundrelCS
{
    public class Table
    {
        public List<Card> table;
        public List<Card> deadCards;
        public Deck deck;
        public bool healUsed;
        public bool hasRunAway;
        public int attempRunAway;


        public Table(Deck deck)
        {
            this.table = new List<Card>();
            this.deadCards = new List<Card>();
            this.deck = deck;
            this.healUsed = false;
            this.attempRunAway = 1;
            StartGame();
        }

        public void StartGame()
        {
            table.Clear();
            foreach (var _ in Enumerable.Range(0, 4))
            {
                Card? card = deck.TakeCard();
                if (card != null)
                {
                    this.table.Add(card);
                }
            }
            UpdateCardPositions();
        }
        public void UpdateCardPositions()
        {
            for (int i = 0; i < this.table.Count; i++)
            {
                this.table[i].position = new Vector2(200 * i + 20, 150);
            }
        }
        public void DrawTable()
        {
            foreach (var card in this.table)
            {
                card.DrawCard();
            }
        }
        public void NewRoom(int amount)
        {
            this.healUsed = false;
            foreach (var _ in Enumerable.Range(0, amount))
            {
                Card? card = deck.TakeCard();
                if (card != null)
                {
                    this.table.Add(card);
                }
            }
            UpdateCardPositions();

            if (this.hasRunAway && this.attempRunAway > 0)
            {
                this.attempRunAway--;
            }
            else
            {
                this.hasRunAway = false;
                this.attempRunAway = 1;
            }
        }
        public void RunAway()
        {
            this.hasRunAway = true;
            foreach (var card in table)
            {
                deck.scoundrelDeck.Add(card);
            }
            this.table.Clear();
            NewRoom(4);
        }

        public void ResetTable()
        {
            this.deck = new Deck();
            this.table.Clear();
            this.deadCards.Clear();
            this.attempRunAway = 1;
            this.hasRunAway = false;
            this.healUsed = false;
            StartGame();
        }
    }
}
