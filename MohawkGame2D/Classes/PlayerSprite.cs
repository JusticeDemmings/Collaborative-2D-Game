using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class PlayerSprite
    {
        Texture2D AstronautSprites;
        public Vector2 Position = new Vector2(100, 100);
        int currentFrame;
        int[] currentAnimation;
        int spriteRow = 0; // 0 = Red, 1 = green
        bool facingRight = true;

        // Animations
        static readonly int[] stillRight = [0];
        static readonly int[] moveRight = [1, 2];
        static readonly int[] jumpRight = [3];
        static readonly int[] stillLeft = [7];
        static readonly int[] moveLeft = [5, 6];
        static readonly int[] jumpLeft = [4];

        // Size
        const int width = 21;
        const int height = 26;

        public void Setup()
        {
            AstronautSprites = Graphics.LoadTexture("../../Assets/graphics/Spacemen.png"); // Load spritesheet
            currentAnimation = stillRight; // Set initial animation
        }

        public void Update()
        {
            bool hasMoved = false;

            // Movement animation determination
            // Left jump
            if (Input.IsKeyboardKeyDown(KeyboardKey.A) && Input.IsKeyboardKeyDown(KeyboardKey.W))
            {
                currentAnimation = jumpLeft;
                facingRight = false;
                hasMoved = true;
            }

            // Left move
            else if (Input.IsKeyboardKeyDown(KeyboardKey.A))
            {
                currentAnimation = moveLeft;
                facingRight = false;
                hasMoved = true;
            }

            // Right jump
            else if (Input.IsKeyboardKeyDown(KeyboardKey.D) && Input.IsKeyboardKeyDown(KeyboardKey.W))
            {
                currentAnimation = jumpRight;
                facingRight = true;
                hasMoved = true;
            }

            // Right move
            else if (Input.IsKeyboardKeyDown(KeyboardKey.D))
            {
                currentAnimation = moveRight;
                facingRight = true;
                hasMoved = true;
            }

            // Return to stillRight or stillLeft based on last movement
            if (!hasMoved)
            {
                currentAnimation = facingRight ? stillRight : stillLeft;
                currentFrame = 0;
            }

            else
            {
                currentFrame = (currentFrame + 1) % currentAnimation.Length;
            }

            // Select sprite from sheet
            int spriteFrame = currentAnimation[currentFrame];
            int subsetX = spriteFrame * width;
            int subsetY = spriteRow * height;

            Vector2 subsetOrigin = new Vector2(subsetX, subsetY);
            Vector2 subsetSize = new Vector2(width, height);

            Graphics.Scale = 2f; // Double sprite scale for astros
            Graphics.DrawSubset(AstronautSprites, Position, subsetOrigin, subsetSize); // Draw astro
        }
    }
}