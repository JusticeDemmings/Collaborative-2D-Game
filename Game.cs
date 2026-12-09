using System;
using System.IO;
using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {
        PlayerSprite red;
        PlayerSprite green;

        public void Setup()
        {
            // Player screen
            Window.SetSize(1920, 1080);
            Window.SetTitle("The Space Between");

            // Initialize player characters
            PlayerSprite.LoadSprites();
            red = new PlayerSprite(new Vector2(100, 100), 0);
            green = new PlayerSprite(new Vector2(300, 100), 1);
        }

        public void Update()
        {
            Window.ClearBackground(Color.OffWhite);

            // Sprites move and change with Update's assigned bools: left, right, and up
            red.Update(Input.IsKeyboardKeyDown(KeyboardKey.A), Input.IsKeyboardKeyDown(KeyboardKey.D), Input.IsKeyboardKeyDown(KeyboardKey.W));
            green.Update(Input.IsKeyboardKeyDown(KeyboardKey.Left), Input.IsKeyboardKeyDown(KeyboardKey.Right), Input.IsKeyboardKeyDown(KeyboardKey.Up));

            // Sprites drawn in window
            red.Draw();
            green.Draw();
        }
    }
}