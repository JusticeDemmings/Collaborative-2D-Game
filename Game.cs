// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        Scoreboard scoreboard = new Scoreboard(); //Scoreboard class instance
        themenu menu = new themenu(); //Menu class instance
        public void Setup()
        {
            Window.SetSize(1920, 1080); // or fullscreen
            menu.Setup();
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            if (menu.starting == false)
            {
                menu.Update();
                return;
            }

            Window.ClearBackground(Color.White);
             
            scoreboard.DrawScoreboard(); // Example of using the scoreboard

            if (Input.IsKeyboardKeyPressed(KeyboardKey.Space)) //change to down to make it rain!
            {
                scoreboard.AddScore(); // Example of adding score when space is pressed
            }
        }
    }

}
