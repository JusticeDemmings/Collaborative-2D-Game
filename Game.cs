// Include the namespaces (code libraries) you need below.
using Raylib_cs;
using System;
using System.IO;
using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {
        //Structs for Win/Lose and Audio
        bool gameOver = false;
        bool win = false;
        Music bgm;
        Sound lose;
        Sound vic;

        //Scoreboard class instance
        Scoreboard scoreboard = new Scoreboard();
        //Menu class instance
        themenu menu = new themenu();

        public void RestartGame()
        {
            //Reset Game States
            gameOver = false;
            win = false;
        }
        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        PlayerSprite red;
        PlayerSprite green;

        public void Setup()
        {
            //Window Setup
            Window.SetSize(1920, 1080);
            Window.ClearBackground(Color.Black);

            //Relative Paths for Audio
            bgm = Audio.LoadMusic("MohawkGame2D/Audio/Neon Starlight Loop1.mp3");
            lose = Audio.LoadSound("MohawkGame2D/Audio/CGP Loss.mp3");
            vic = Audio.LoadSound("MohawkGame2D/Audio/CGP Win.wav");

            //Set bgm volume and play
            Audio.SetVolume(bgm, 1.0f);
            Audio.Play(bgm);
            // Initialize player characters
            PlayerSprite.LoadSprites();
            red = new PlayerSprite(new Vector2(100, 100), 0);
            green = new PlayerSprite(new Vector2(300, 100), 1);
        }

        public void Update()
        {
            //Loss State
            if (gameOver == true)
            {
                //Loss Screen
                Window.ClearBackground(Color.Red);
                Audio.Pause(bgm);
                Text.Size = 150;
                Text.Color = Color.Black;
                Text.Draw("Game Over", 600, 340);
                Text.Size = 40;
                Text.Draw("Press R to Restart", 750, 540);
                Audio.Play(lose);

                //Loss Reset
                if (Input.IsKeyboardKeyPressed(KeyboardKey.R) == true)
                {
                    RestartGame();
                    Audio.Resume(bgm);
                }

                return;
            }

            //Win State
            if (win == true)
            {
                //Win Screen
                Window.ClearBackground(Color.Green);
                Audio.Pause(bgm);
                Text.Color = Color.Yellow;
                Text.Size = 150;
                Text.Draw("You Win!", 600, 340);
                Text.Size = 40;
                Text.Draw("Press R to Restart", 750, 540);
                Audio.Play(vic);
            Window.ClearBackground(Color.OffWhite);

            red.Update(Input.IsKeyboardKeyDown(KeyboardKey.A), Input.IsKeyboardKeyDown(KeyboardKey.D), Input.IsKeyboardKeyDown(KeyboardKey.W)); // Red sprites move with WASD
            green.Update(Input.IsKeyboardKeyDown(KeyboardKey.Left), Input.IsKeyboardKeyDown(KeyboardKey.Right), Input.IsKeyboardKeyDown(KeyboardKey.Up)); // Green sprites move with arrows

                //Win Reset
                if (Input.IsKeyboardKeyPressed(KeyboardKey.R) == true)
                {
                    RestartGame();
                    Audio.Resume(bgm);
                }

                return;
            }
            if (menu.starting == false)
            {
                menu.Update();
                return;
            }

            Window.ClearBackground(Color.White);

            // Example of using the scoreboard
            scoreboard.DrawScoreboard();

            //Loop bgm
            Raylib.UpdateMusicStream(bgm);

            //change to down to make it rain!
            if (Input.IsKeyboardKeyPressed(KeyboardKey.Space)) 
            {
                // Example of adding score when space is pressed
                scoreboard.AddScore();
            }
            red.Draw(); // Red astronaut drawn on window
            green.Draw(); // Green astronaut drawn on window
        }
    }
}