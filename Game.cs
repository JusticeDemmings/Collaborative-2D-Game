// Include the namespaces (code libraries) you need below.
using MokawkGame2D;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Runtime.Serialization;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        //Structs for Win/Lose and Audio
        bool gameOver = false;
        bool win = false;
        Music bgm;
        Sound lose;
        Sound vic;

        ////Scoreboard class instance
        Scoreboard scoreboard = new Scoreboard();
        //////Menu class instance
        themenu menu = new themenu();

        Player P1 = new(new Vector2(413, 446));
        Player P2 = new(new Vector2(1239, 446));
        PlayerSprite red;
        PlayerSprite green;
        List<Platform> Platforms = [];
        Star[] Stars = new Star[50];
        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        Player P1 = new(0, KeyboardKey.A, KeyboardKey.D, KeyboardKey.W);
        Player P2 = new(1, KeyboardKey.Left, KeyboardKey.Right, KeyboardKey.Up);

        List<Platform> Platforms = [];

        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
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
            red = new PlayerSprite(new Vector2(450, 484), 0);
            green = new PlayerSprite(new Vector2(1430, 484), 1);

            for (int i = 0; i < Stars.Length; i++)
            {
                Stars[i] = new();
            }
            
            P1 = new(new Vector2(Window.Width * 0.25f, Window.Height * 0.5f - 20));
            Platforms.Add(new(new Vector2(Window.Width * 0.5f, Window.Height * 0.75f), new Vector2(150, 10), [0, 0], [0, 0]));
            Platforms.Add(new(new Vector2(Window.Width * 0.25f, Window.Height * 0.5f), new Vector2(150, 10), [100, 0.5f], [0, 0]));
            Platforms.Add(new(new Vector2(Window.Width * 0.75f, Window.Height * 0.5f), new Vector2(150, 10), [100, 0.5f], [0, 0]));
            Platforms.Add(new(new Vector2(Window.Width * 0.5f, Window.Height), new Vector2(Window.Width, 5), [0, 0], [0, 0]));

            P2 = new(new Vector2(Window.Width * 0.75f, Window.Height * 0.5f - 20));
            Platforms.Add(new(new Vector2(Window.Width * 0.5f, Window.Height * 0.75f), new Vector2(150, 10), [0, 0], [0, 0]));
            Platforms.Add(new(new Vector2(Window.Width * 0.25f, Window.Height * 0.5f), new Vector2(150, 10), [100, 0.5f], [0, 0]));
            Platforms.Add(new(new Vector2(Window.Width * 0.75f, Window.Height * 0.5f), new Vector2(150, 10), [100, 0.5f], [0, 0]));
            Platforms.Add(new(new Vector2(Window.Width * 0.5f, Window.Height), new Vector2(Window.Width, 5), [0, 0], [0, 0]));

            menu.Setup();
            P1 = new(0, KeyboardKey.A, KeyboardKey.D, KeyboardKey.W);
            P2 = new(1, KeyboardKey.Left, KeyboardKey.Right, KeyboardKey.Up);
            
            Platforms.Add(new(new Vector2(Window.Width * 0.5f, Window.Height * 0.75f), new Vector2(150, 10), [0, 0], [0, 0]));
            Platforms.Add(new(new Vector2(Window.Width * 0.25f, Window.Height * 0.5f), new Vector2(150, 10), [0, 0], [0, 0]));
            Platforms.Add(new(new Vector2(Window.Width * 0.75f, Window.Height * 0.5f), new Vector2(150, 10), [0, 0], [0, 0]));
            Platforms.Add(new(new Vector2(Window.Width * 0.5f, Window.Height), new Vector2(Window.Width, 5), [0, 0], [0, 0]));
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            //Clear Background
            Window.ClearBackground(Color.Black);

            //Loop bgm
            Raylib.UpdateMusicStream(bgm);

            // Red sprites move with WASD
            red.Update(Input.IsKeyboardKeyDown(KeyboardKey.A), Input.IsKeyboardKeyDown(KeyboardKey.D), Input.IsKeyboardKeyDown(KeyboardKey.W));

            red.KeepPlayerOnScreen(Window.Width, Window.Height);

            // Green sprites move with arrows
            green.Update(Input.IsKeyboardKeyDown(KeyboardKey.Left), Input.IsKeyboardKeyDown(KeyboardKey.Right), Input.IsKeyboardKeyDown(KeyboardKey.Up));

            green.KeepPlayerOnScreen(Window.Width, Window.Height);

            foreach (Platform platform in Platforms)
            {
                platform.Update();
                platform.PlayerCollision(P1);
                platform.PlayerCollision(P2);
            }

            for (int i = 0; i < Stars.Length; i++)
            {
                Stars[i].Update();
                if (Stars[i].Timer == 0)
                {
                    Stars[i] = new();
                }
            }

            // Red astronaut drawn on window
            red.Draw();

            // Green astronaut drawn on window
            green.Draw();

            if (red.Position.Y + 32 >= Window.Height || green.Position.Y + 32 >= Window.Height)
            {
                gameOver = true;
            }

            if (red.Position.X < green.Position.X + 32 && red.Position.X + 32 > green.Position.X && red.Position.Y < green.Position.Y + 32 && red.Position.Y + 32 > green.Position.Y)
            {
                win = true;
            }

            //Loss State
            if (gameOver == true)
            {
                //Loss Screen
                Window.ClearBackground(Color.Red);
                Audio.Pause(bgm);
                Text.Size = 150;
                Text.Color = Color.Black;
                Text.Draw("Game Over", 600, 340);
                Audio.Play(lose);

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
                Audio.Play(vic);

                return;
            }

            if (menu.starting == false)
            {
                Graphics.Scale = 1.0f;
                menu.Update();
                return;
            }
            Window.ClearBackground(new Color(16));

            // Update platforms once
            foreach (Platform platform in Platforms)
            {
                platform.Update();
            }

            // Example of using the scoreboard
            scoreboard.DrawScoreboard();
            // Update both players and check their collisions
            P1.Update();
            P2.Update();

            //change to down to make it rain!
            if (Input.IsKeyboardKeyPressed(KeyboardKey.Space))
            {
                // Example of adding score when space is pressed
                scoreboard.AddScore();
            }
            foreach (Platform platform in Platforms)
            {
                platform.PlayerCollision(P1);
                platform.PlayerCollision(P2);
            }
        }
    }
}
