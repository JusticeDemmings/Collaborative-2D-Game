// Include the namespaces (code libraries) you need below.
using MokawkGame2D;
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
        Star[] Stars = new Star[50];
        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            
            Window.SetTitle("Collaborative 2D Game");
            Window.SetSize(800, 600);
            for (int i = 0; i < Stars.Length; i++)
            {
                Stars[i] = new();
            }
            P1 = new();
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
            for (int i = 0; i < Stars.Length; i++)
            {
                Stars[i].Update();
                if (Stars[i].Timer == 0)
                {
                    Stars[i] = new();
                }
            }
            P1.Update();
            foreach (Platform platform in Platforms)
            {
                platform.Update();
                platform.PlayerCollision(P1);
            }
            
        }
    }

}
