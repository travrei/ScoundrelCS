using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace ScoundrelCS
{
    public class Card
    {
        //Variables
        public string suit;
        public string value;

        public Vector2 position;
        public Vector2 size;
        Color color;

        //Constructor
        public Card(string suit, string val)
        {
            this.suit = suit;
            this.value = val;
            this.size = new Vector2(140, 190);
        }

        //Method to Return the Rectangle - Important for Collision Detection
        public Rectangle GetCardRectangle()
        {
            return new Rectangle(this.position.X, this.position.Y, this.size.X, this.size.Y);
        }

        public void DrawCard()
        {
            //Check to see if the card has to be Red of Black
            if (this.suit is "H" or "D")
            {
                this.color = Color.Red;
            }
            else
            {
                this.color = Color.Black;
            }

            //Draw of the card
            DrawRectangle((int)this.position.X, (int)this.position.Y, (int)this.size.X, (int)this.size.Y, Color.White);
            DrawRectangleLines((int)this.position.X, (int)this.position.Y, (int)this.size.X, (int)this.size.Y, Color.Black);
            DrawText(this.suit, (int)this.position.X + 10, (int)this.position.Y + 10, 40, this.color);
            DrawText(this.value, (int)this.position.X + (int)(this.size.X / 2), (int)this.position.Y + (int)(this.size.Y / 2), 60, this.color);
        }

        //DebugOnly
        public void PrintCard()
        {
            Console.WriteLine(this.value + " of " + this.suit);
        }
    }
}
