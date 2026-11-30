using System;
using System.Numerics;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D;

public class Player
{
    public Vector2 Position;
    public Vector2 Velocity;
    public Vector2 Acceleration;
    public Vector2 Size;
    public bool IsGrounded;

    public void Setup()
    {
        Position = Window.Size / 2;
        Velocity = Vector2.Zero;
        Acceleration = new Vector2(0, 75);
        Size = new Vector2(20, 30);
    }

    public void Update()
    {
        Position += (Velocity * Time.DeltaTime) + (Acceleration * 0.5f * MathF.Pow(Time.DeltaTime, 2));
        Velocity += Acceleration * Time.DeltaTime;

        // Border Collision Detection
        if (Position.X <= Size.X / 2) // Left
        {
            Position.X = Size.X / 2;
            if (Velocity.X < 0) { Velocity.X = 0; }
        }
        if (Position.X >= Window.Width - Size.X / 2) // Right
        {
            Position.X = Window.Width - Size.X / 2;
            if (Velocity.X > 0) { Velocity.X = 0; }
        }
        if (Position.Y <= Size.Y / 2) // Top
        {
            Position.Y = Size.Y / 2;
            if (Velocity.Y < 0) { Velocity.Y = 0; }
        }
        if (Position.Y >= Window.Height - Size.Y / 2) // Bottom
        {
            IsGrounded = true;
            Position.Y = Window.Height - Size.Y / 2;
            if (Velocity.Y > 0) { Velocity.Y = 0; }
        }
        Draw.FillColor = new(0, 0, 255);
        if (IsGrounded) { Draw.FillColor = new(0, 128, 255); }
        Draw.LineSize = 2;
        Draw.Rectangle(Position - Size / 2, Size);

    }
}
