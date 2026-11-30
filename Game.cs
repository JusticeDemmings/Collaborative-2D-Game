// Include the namespaces (code libraries) you need below.
using System;
using System.Collections.Generic;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        Player P1 = new();
        List<Platform> Platforms = [];
        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Window.SetTitle("Collaborative 2D Game");
            Window.SetSize(800, 600);
            P1.Setup();
            Platforms.Add(new(new Vector2(Window.Width * 0.5f, Window.Height * 0.75f), new Vector2(150, 20), [0, 0], [0, 0]));
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(Color.LightGray);
            P1.Update();
            foreach (Platform platform in Platforms)
            {
                platform.Update();
            }
            foreach (Platform platform in Platforms)
            {
                if (platform.PlayerCollision(P1)) 
                {
                    P1.IsGrounded = true;
                    break; 
                }
                P1.IsGrounded = false;
            }
        }
    }

}
