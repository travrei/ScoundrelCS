using System.Numerics;
using Raylib_cs;
using ScoundrelCS.src;
using static Raylib_cs.Raylib;

namespace ScoundrelCS
{
    public class Player
    {
        //Variables
        public Card weapon;
        public int health;
        public int maxHealth;
        public bool hasUsedWeapon;

        //Constructor
        public Player()
        {
            //Following the original Rules
            this.health = 20;
            this.maxHealth = health;
            this.hasUsedWeapon = false;
        }

        public void TakeDamage(int amount)
        {
            //This is for when the amount is negative, we don't heal the player.
            if (amount < 0)
            {
                amount = 0;
            }
            //Take Damage
            this.health -= amount;

            //This doesn't allow the health goes to the negatives.
            if (this.health <= 0)
            {
                this.health = 0;
            }
            //-DEBUG-
            //Console.WriteLine($"The Player has Taken {amount} of Damage!");
        }

        public void HealPlayer(int amount)
        {
            //Heal The Player with the amount
            this.health += amount;
            //Doesn't allow the health to go over the max
            if (this.health > this.maxHealth)
            {
                this.health = this.maxHealth;
            }
            //-DEGUB-
            //Console.WriteLine($"The Player has Healed {amount} of Points!");
        }

        public void DrawWeapon(Texture2D spritesheet, Dictionary<string, Rectangle> atlas)
        {
            if (this.weapon != null)
            {
                this.weapon.position = new Vector2(GetScreenWidth() / 2 - weapon.size.X / 2, GetScreenHeight() / 2 + 100);
                this.weapon.DrawCard(spritesheet, atlas);
            }
        }

        public void DrawStatus()
        {
            DrawText("Health: " + this.health, 10, GetScreenHeight() - 50, 40, Color.Red);
        }
    }
}