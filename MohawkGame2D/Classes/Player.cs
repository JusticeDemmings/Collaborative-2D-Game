using System;
using System.Numerics;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D;

public class Player
{
    public Vector2 Position;
    public Vector2 Velocity;
    public Vector2 Size;
    public bool IsGrounded;
    public int CoyoteFrames;

    const float Friction = 1800; // How fast you slow down when grounded.
    const float JumpForce = -700;
    const float TerminalVelocity = 750; // Maximum falling speed.
    const float MovementSpeed = 1750; // How fast you reach maximum speed.
    const float MaxSpeed = 400; // Maximum horizontal velocity.
    const float Gravity = 1200;

    PlayerSprite sprite;
    KeyboardKey left;
    KeyboardKey right;
    KeyboardKey jump;

    public Player(int spriteRow, KeyboardKey left, KeyboardKey right, KeyboardKey jump)
    {
        Position = Window.Size / 2;
        Velocity = Vector2.Zero;
        Size = new Vector2(20, 30);
        CoyoteFrames = 6;

        this.left = left;
        this.right = right;
        this.jump = jump;

        sprite = new PlayerSprite(Vector2.Zero, spriteRow);
    }

    /// <summary>
    /// Calculates the position and velocity of the player in the next frame. Used primarily in collision detection.
    /// </summary>
    /// <returns>
    /// An array containing the player's position and velocity in the next frame.
    /// </returns>
    public dynamic[] GetNextPosition()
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
    public void Update()
    {
        dynamic[] _ = GetNextPosition();
        Position = _[0];
        Velocity = _[1];

        sprite.Position = Position - new Vector2(18, 26);

        // Draws sprite
        // Animation updates when moving and jumping
        //sprite.UpdateAnimation(Velocity.X < -1, Velocity.X > 1, !IsGrounded);
        sprite.Draw();
    }
}
