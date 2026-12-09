using System;
using System.Collections.Generic;
using System.Numerics;

namespace MohawkGame2D;

public class Platform
{
    public Vector2 StartPosition;
    public Vector2 Position;
    public Vector2 Size;
    public Dictionary<string, Vector2> Bounds = [];
    public float[] OscillationX;
    public float[] OscillationY;
    public bool IsUnderPlayer;

    public Platform(Vector2 Position, Vector2 Size, float[] OscillationX, float[] OscillationY)
    {
        this.StartPosition = Position;
        this.Position = Position;
        this.Size = Size;
        Bounds.Add("top", Position + new Vector2(0, -Size.Y / 2));
        Bounds.Add("bottom", Position + new Vector2(0, Size.Y / 2));
        Bounds.Add("left", Position + new Vector2(-Size.X / 2, 0));
        Bounds.Add("right", Position + new Vector2(Size.X / 2, 0));
        this.OscillationX = OscillationX;
        this.OscillationY = OscillationY;
    }



    public void Update()
    {
        Draw.FillColor = Color.Gray;
        Draw.LineSize = 1;
        Position = StartPosition + new Vector2(OscillationX[0] * MathF.Sin(OscillationX[1] * MathF.Tau * Time.SecondsElapsed), OscillationY[0] * MathF.Sin(OscillationY[1] * MathF.Tau * Time.SecondsElapsed));
        Bounds["top"] = Position + new Vector2(0, -Size.Y / 2);
        Bounds["bottom"] = Position + new Vector2(0, Size.Y / 2);
        Bounds["left"] = Position + new Vector2(-Size.X / 2, 0);
        Bounds["right"] = Position + new Vector2(Size.X / 2, 0);
        Draw.Rectangle(Position - Size / 2, Size);
    }
    public void PlayerCollision(Player Player)
    {
        Vector2 playerNextPosition = Player.GetNextPosition()[0];
        if (playerNextPosition.Y < Bounds["top"].Y & playerNextPosition.Y > Bounds["bottom"].Y)
        {
            if (playerNextPosition.X + Player.Size.X / 2 <= Bounds["left"].X)
            {
                Player.Position.X = Bounds["left"].X - Player.Size.X / 2;
                Player.Velocity.X = 0;
            }
            if (playerNextPosition.X - Player.Size.X / 2 >= Bounds["right"].X)
            {
                Player.Position.X = Bounds["right"].X + Player.Size.X / 2;
                Player.Velocity.X = 0;
            }
        }
        if (playerNextPosition.X > Bounds["left"].X & playerNextPosition.X < Bounds["right"].X)
        {
            if (playerNextPosition.Y + Player.Size.Y / 2 >= Bounds["top"].Y & Player.Position.Y + Player.Size.Y / 2 <= Position.Y & Player.Velocity.Y >= 0)
            {
                Player.Position.Y = Bounds["top"].Y - Player.Size.Y / 2;
                Player.Velocity.Y = 0;
                IsUnderPlayer = true;
                Player.IsGrounded = true;
                Player.CoyoteFrames = 6;
            }
        }
        else if (IsUnderPlayer)
        {
            Player.CoyoteFrames = Math.Max(0, Player.CoyoteFrames - 1);
            if (Player.CoyoteFrames == 0)
            {
                IsUnderPlayer = false;
                Player.IsGrounded = false;
            }
        }
    }
}
