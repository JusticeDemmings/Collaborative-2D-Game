using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class PlayerSprite
    {
        static Texture2D AstronautSprites; // Sprite map

        // Position variables
        public Vector2 Position;
        public Vector2 Velocity;
        public Vector2 Size = new Vector2(20, 30);
        public bool IsGrounded = false;
        const float Friction = 1800; // How fast you slow down when grounded.
        const float JumpForce = -700;
        const float TerminalVelocity = 750; // Maximum falling speed.
        const float MovementSpeed = 1750; // How fast you reach maximum speed.
        const float MaxSpeed = 200; // Maximum horizontal velocity.
        const float Gravity = 1200;
        public int CoyoteFrames = 6;
        int spriteRow;

        // Animation variables
        int currentFrame; // Switches frame of animation
        int[] currentAnimation; // Chooses animation loop
        bool facingRight = true; // Tracks left or right status

        // Timing variables
        int animationTick = 0;
        const int animationFrameDelay = 0;

        // Animation loops
        static readonly int[] stillRight = [0];
        static readonly int[] moveRight = [1, 1, 1, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2, 2, 2]; // 16 frames of animation
        static readonly int[] jumpRight = [3];
        static readonly int[] stillLeft = [7];
        static readonly int[] moveLeft = [5, 5, 5, 5, 5, 5, 5, 5, 6, 6, 6, 6, 6, 6, 6, 6];
        static readonly int[] jumpLeft = [4];

        // Subset information
        static Vector2[] frameOrigins = // Top left of each sprite's position
        {
            new Vector2(1, 1), // Frame 0 (still, right)
            new Vector2(20, 1), // Frame 1 (first walking, right)
            new Vector2(43, 1), // Frame 2 (second walking, right)
            new Vector2(63, 1), // Frame 3 (jump)
            new Vector2(86, 1), // Frame 4 (
            new Vector2(109, 1), // Frame 5
            new Vector2(128, 1), // Frame 6
            new Vector2(151, 1)  // Frame 7
        };

        static Vector2[] frameSizes = // Dimensions of each sprite
        {
            new Vector2(18, 26), // Frame 0
            new Vector2(22, 26), // Frame 1
            new Vector2(18, 26), // Frame 2
            new Vector2(22, 26), // Frame 3
            new Vector2(22, 26), // Frame 4
            new Vector2(18, 26), // Frame 5
            new Vector2(22, 26), // Frame 6
            new Vector2(18, 26)  // Frame 7
        };

        public PlayerSprite(Vector2 startPosition, int row) // Call in Game file
        {
            Position = startPosition;
            spriteRow = row;
            currentAnimation = stillRight;
        }

        public static void LoadSprites() // Load spritesheet from spot in directory
        {
            AstronautSprites = Graphics.LoadTexture("../../../MohawkGame2D/Assets/graphics/Spacemen.png");
        }

        // Sprite animations tied to bools
        // Different controls can be assigned for each instance of PlayerSprite
        public void UpdateAnimation(KeyboardKey left, KeyboardKey right, KeyboardKey jump)
        {
            dynamic[] nextFrameData = GetNextPosition(left, right, jump);
            Position = nextFrameData[0];
            Velocity = nextFrameData[1];
            bool isleft = Input.IsKeyboardKeyDown(left);
            bool isright = Input.IsKeyboardKeyDown(right);
            bool isjump = Input.IsKeyboardKeyDown(jump);
            Vector2 updatedVelocity = Velocity;
            // Track which direction the player is facing
            if (isleft)
            {
                facingRight = false;
            }

            else if (isright)
            {
                facingRight = true;
            }

            // Jump animation; takes priority
            if (isjump)
            {
                currentAnimation = facingRight ? jumpRight : jumpLeft;
                currentFrame = 0;
                animationTick = 0;
            }

            // Standing still
            else if (!isleft && !isright)
            {
                currentAnimation = facingRight ? stillRight : stillLeft;
                currentFrame = 0;
                animationTick = 0;
            }

            // Walking animation
            else
            {
                currentAnimation = facingRight ? moveRight : moveLeft;

                animationTick++;

                if (animationTick >= animationFrameDelay)
                {
                    currentFrame = (currentFrame + 1) % currentAnimation.Length;
                    animationTick = 0;
                }
            }
        }


        public void Draw() // Manages picking sprites from sprite sheet
        {
            int spriteFrame = currentAnimation[currentFrame];

            Vector2 subsetOrigin = frameOrigins[spriteFrame];
            subsetOrigin.Y += spriteRow * 27;

            Vector2 subsetSize = frameSizes[spriteFrame];

            Graphics.Scale = 2f;
            Graphics.DrawSubset(AstronautSprites, Position, subsetOrigin, subsetSize);
        }

        public void KeepPlayerOnScreen(int screenWidth, int screenHeight)
        {
            Position.X = Math.Clamp(Position.X, 0, screenWidth - 32);
            Position.Y = Math.Clamp(Position.Y, 0, screenHeight - 32);
        }
        public dynamic[] GetNextPosition(KeyboardKey left, KeyboardKey right, KeyboardKey jump)
        {
            Vector2 updatedVelocity = Velocity;
            float movementVector = Input.GetAxis(left, right);
            if (movementVector != 0) // Move player if 'A' or 'D' is pressed, but not both
            {
                updatedVelocity.X += movementVector * MovementSpeed * Time.DeltaTime;
                updatedVelocity.X = Math.Clamp(updatedVelocity.X, -MaxSpeed, MaxSpeed); // Capping movement speed
            }
            else // Applying friction
            {
                if (Math.Abs(updatedVelocity.X) <= Friction * Time.DeltaTime)
                {
                    updatedVelocity.X = 0; // Preventing overshooting
                }
                else
                {
                    updatedVelocity.X -= MathF.CopySign(Friction * Time.DeltaTime, updatedVelocity.X);
                }
            }
            if (IsGrounded & Input.IsKeyboardKeyPressed(jump)) // Only allowing jumping when player is grounded.
            {
                IsGrounded = false;
                updatedVelocity.Y = JumpForce;
                CoyoteFrames = 0;
            }
            if (!IsGrounded) // Applying gravity if not grounded.
            {
                updatedVelocity.Y += Gravity * Time.DeltaTime;
                if (updatedVelocity.Y > TerminalVelocity) { updatedVelocity.Y = TerminalVelocity; }
            }
            return [Position + updatedVelocity * Time.DeltaTime, updatedVelocity];
        }

        //public Vector2[] GetNextPosition()
        //{
        //    return new Vector2[]
        //    {
        //Position + Velocity * Time.DeltaTime
        //    };
        //}
    }   
}