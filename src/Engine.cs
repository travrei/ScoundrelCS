using System.Linq.Expressions;
using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace ScoundrelCS
{
    public class Engine
    {
        public enum GameState
        {
            Playing,
            Win,
            Lose,
        }
        public GameState gameState = GameState.Playing;
        public Deck deck = new Deck();
        public Player player = new Player();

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
            InitWindow(800, 600, "Scoundrel CS");
            SetTargetFPS(60);
            Table table = new Table(this.deck);

            while (!WindowShouldClose())
            {
                if (this.gameState == GameState.Playing)
                {
                    Update(table);
                }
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
            if (IsMouseButtonPressed(MouseButton.Left))
            {
                Vector2 mousePos = GetMousePosition();

                foreach (var card in table.table)
                {
                    if (CheckCollisionPointRec(mousePos, card.GetCardRectangle()))
                    {
                        HandleClickCard(card, table);
                        break;
                    }
                }
            }
            //Adiciono + 3 cartas caso tenha apenas 1 na mesa
            if (table.table.Count == 1)
            {
                table.NewRoom(3);
            }

            if (IsKeyPressed(KeyboardKey.F) && !table.hasRunAway)
            {
                table.RunAway();
            }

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

        public void CleanUp()
        {
            CloseWindow();
        }


        public void HandleClickCard(Card card, Table table)
        {
            int card_value;
            CARDVALUES.TryGetValue(card.value, out card_value);
            int danoArma = 0;
            if (player.weapon != null)
            {
                CARDVALUES.TryGetValue(player.weapon.value, out danoArma);
            }

            if (card.suit == "C" || card.suit == "S")
            {
                if (player.weapon != null && !player.hasUsedWeapon)
                {
                    if (danoArma < card_value)
                    {
                        player.TakeDamage(card_value - danoArma);
                    }
                    player.hasUsedWeapon = true;
                    player.weapon = card;
                }
                else if (player.weapon != null && player.hasUsedWeapon)
                {
                    if (danoArma > card_value)
                    {
                        player.TakeDamage(card_value - danoArma);
                        player.weapon = card;
                    }
                    else
                    {
                        player.TakeDamage(card_value);
                    }
                }
                else
                {
                    player.TakeDamage(card_value);
                }
            }
            else if (card.suit == "H")
            {
                if (!table.healUsed)
                {
                    player.HealPlayer(card_value);
                    table.healUsed = true;
                }
            }
            else if (card.suit == "D")
            {
                player.hasUsedWeapon = false;
                player.weapon = card;
            }
            table.deadCards.Add(card);
            table.table.Remove(card);
        }

        public void Reset(Table table)
        {
            this.gameState = GameState.Playing;
            this.deck = new Deck();
            this.player = new Player();
            table.ResetTable();
           
        }
    }
}