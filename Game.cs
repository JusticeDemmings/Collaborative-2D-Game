// Include the namespaces (code libraries) you need below.
using System;
using System.Collections.Generic;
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
        Player P1 = new(0, KeyboardKey.A, KeyboardKey.D, KeyboardKey.W);
        Player P2 = new(1, KeyboardKey.Left, KeyboardKey.Right, KeyboardKey.Up);

        List<Platform> Platforms = [];

        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            
            Window.SetTitle("Collaborative 2D Game");
            Window.SetSize(800, 600);

            PlayerSprite.LoadSprites();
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
            Window.ClearBackground(new Color(16));

            // Update platforms once
            foreach (Platform platform in Platforms)
            {
                platform.Update();
            }

            // Update both players and check their collisions
            P1.Update();
            P2.Update();

            foreach (Platform platform in Platforms)
            {
                platform.PlayerCollision(P1);
                platform.PlayerCollision(P2);
            }
        }
    }

}
