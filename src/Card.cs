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

        public void DrawCard(Texture2D spritesheet, Dictionary<string, Rectangle> atlas)
        {
            string cardKey = this.suit + "_" + this.value;
            if (atlas.ContainsKey(cardKey))
            {
                Rectangle sourceRec = atlas[cardKey];
                DrawTextureRec(spritesheet, sourceRec, this.position, Color.White);
            }
            else
            {
                DrawRectangleRec(GetCardRectangle(), Color.Magenta);
                DrawText("??", (int)this.position.X + 60, (int)this.position.Y + 60, 80, Color.Black);
            }

        }

        //DebugOnly
        public void PrintCard()
        {
            Console.WriteLine(this.value + " of " + this.suit);
        }
    }
}
