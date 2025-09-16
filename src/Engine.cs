using System.Linq.Expressions;
using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace ScoundrelCS
{
    public class Engine
    {
        //Enum for tracking the gamestate
        public enum GameState
        {
            Playing,
            Win,
            Lose,
        }
        //Variables
        public GameState gameState = GameState.Playing;
        public Deck deck = new Deck();
        public Player player = new Player();

        //Dictionary for the values
        //It's here because if we want to change the values, we can... Like a EasyMode?
        public Dictionary<string, int> CARDVALUES = new Dictionary<string, int>
            {
                { "2", 2 },
                { "3", 3 },
                { "4", 4 },
                { "5", 5 },
                { "6", 6 },
                { "7", 7 },
                { "8", 8 },
                { "9", 9 },
                { "10", 10 },
                { "J", 11 },
                { "Q", 12 },
                { "K", 13 },
                { "A", 14 }
            };

        public void Run()
        {
            //Initializing the Widow
            InitWindow(800, 600, "Scoundrel CS");
            SetTargetFPS(60);
            //Creating the table
            Table table = new Table(this.deck);

            while (!WindowShouldClose())
            {
                if (this.gameState == GameState.Playing)
                {
                    Update(table);
                }
                //If the game is over or we win... This ensure that we can reset
                else
                {
                    if (IsKeyPressed(KeyboardKey.R))
                    {
                        Reset(table);
                    }
                }
                //Draw
                Draw(table);
            }
            CleanUp();
        }

        public void Update(Table table)
        {
            //The Check for the mouse
            if (IsMouseButtonPressed(MouseButton.Left))
            {
                Vector2 mousePos = GetMousePosition();

                foreach (var card in table.table)
                {
                    //Checking if the mouse position collides with the rectangle of the card
                    if (CheckCollisionPointRec(mousePos, card.GetCardRectangle()))
                    {
                        HandleClickCard(card, table);
                        break;
                    }
                }
            }
            //Add + 3 cards if there's only one on the room
            if (table.table.Count == 1)
            {
                table.NewRoom(3);
            }

            //The Run Away call
            if (IsKeyPressed(KeyboardKey.F) && !table.hasRunAway)
            {
                table.RunAway();
            }

            //Setting the win-lose conditions
            if (player.health <= 0)
            {
                this.gameState = GameState.Lose;
            }
            else if (deck.scoundrelDeck.Count == 0)
            {
                this.gameState = GameState.Win;
            }
        }
        public void Draw(Table table)
        {
            BeginDrawing();
            ClearBackground(Color.DarkGreen);
            //This switch checks what to draw.
            switch (this.gameState)
            {
                case GameState.Playing:
                    table.DrawTable();
                    player.DrawWeapon();
                    player.DrawStatus();
                    if (!table.hasRunAway)
                    {
                        DrawText("To run away press 'F'", GetScreenWidth() - 20 * 13, GetScreenHeight() - 20, 20, Color.Red);
                    }
                    break;
                case GameState.Win:
                    DrawRectangle(0, 0, GetScreenWidth(), GetScreenHeight(), Fade(Color.Black, 0.5f));
                    DrawText("YOU WIN!", 150, GetScreenHeight() / 2 - 100, 100, Color.Green);
                    break;
                case GameState.Lose:
                    DrawRectangle(0, 0, GetScreenWidth(), GetScreenHeight(), Fade(Color.Black, 0.5f));
                    DrawText("YOU LOSE!", 150, GetScreenHeight() / 2 - 100, 100, Color.Red);
                    DrawText("Press R to Restart!", 150, GetScreenHeight() / 2, 50, Color.Red);
                    break;
            }

            EndDrawing();
        }

        //The cleanup process of Raylib. Here goes the unload of textures and audio.
        public void CleanUp()
        {
            CloseWindow();
        }

        //Almost the game Logic.
        public void HandleClickCard(Card card, Table table)
        {
            //Get the card values on the Dictionary
            int card_value;
            CARDVALUES.TryGetValue(card.value, out card_value);

            //If the player has a weapon, get the value of that on the same dictionary
            int danoArma = 0;
            if (player.weapon != null)
            {
                CARDVALUES.TryGetValue(player.weapon.value, out danoArma);
            }

            //Check if the card is a monster
            if (card.suit == "C" || card.suit == "S")
            {
                //If we have a weapon. Then the damage is reduce or mitigate
                if (player.weapon != null && !player.hasUsedWeapon)
                {
                    if (danoArma < card_value)
                    {
                        player.TakeDamage(card_value - danoArma);
                    }
                    player.hasUsedWeapon = true;
                    player.weapon = card;
                }
                //Ensure that the weapon becomes weaker after using
                else if (player.weapon != null && player.hasUsedWeapon)
                {
                    //If the weapon still stronger than the monster - less damage
                    if (danoArma > card_value)
                    {
                        player.TakeDamage(card_value - danoArma);
                        player.weapon = card;
                    }
                    //If the weapon is weaker than the monster - full damage
                    else
                    {
                        player.TakeDamage(card_value);
                    }
                }
                //BareHands... take the full damage
                else
                {
                    player.TakeDamage(card_value);
                }
            }
            //Hearts heal the player
            else if (card.suit == "H")
            {
                //But only one time per room
                if (!table.healUsed)
                {
                    player.HealPlayer(card_value);
                    table.healUsed = true;
                }
            }
            //Diamonds are our weapon!
            else if (card.suit == "D")
            {
                player.hasUsedWeapon = false;
                player.weapon = card;
            }
            //Adding the cards to the dead list...
            //this is for the endless run.. future.. who knows
            table.deadCards.Add(card);

            //Removing the card of the room
            table.table.Remove(card);
        }

        //The Reseting of the game!
        public void Reset(Table table)
        {
            this.gameState = GameState.Playing;
            this.deck = new Deck();
            this.player = new Player();
            table.ResetTable();

        }
    }
}
