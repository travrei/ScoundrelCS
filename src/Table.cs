using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace ScoundrelCS
{
    public class Table
    {
        //Variables
        public List<Card> table;
        public List<Card> deadCards;
        public Deck deck;
        public bool healUsed;
        public bool hasRunAway;
        public int attempRunAway;

        //Constructor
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
            //Pull the 4 cards of a room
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

        //Update the card positions relative to the table
        public void UpdateCardPositions()
        {
            for (int i = 0; i < this.table.Count; i++)
            {
                this.table[i].position = new Vector2(200 * i + 20, 150);
            }
        }

        //Draw every card of the room
        public void DrawTable(Texture2D spritesheet, Dictionary<string, Rectangle> atlas)
        {
            foreach (var card in this.table)
            {
                card.DrawCard(spritesheet, atlas);
            }
        }

        //Creates a new room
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
            //RunAway logic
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

        //This is for reseting the game!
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
