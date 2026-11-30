using System;
using System.Numerics;

namespace MohawkGame2D;

public class Platform(Vector2 Position, Vector2 Size, float[] OscillationX, float[] OscillationY)
{
    public Vector2 StartPosition = Position;
    public Vector2 Position = Position;
    public Vector2 Size = Size;
    public float[] OscillationX = OscillationX;
    public float[] OscillationY = OscillationY;

    public void Update()
    {
        Draw.FillColor = Color.Gray;
        Draw.LineSize = 1;
        Position = StartPosition + new Vector2(OscillationX[0] * MathF.Sin(OscillationX[1] * MathF.Tau * Time.SecondsElapsed), OscillationY[0] * MathF.Sin(OscillationY[1] * MathF.Tau * Time.SecondsElapsed));
        Draw.Rectangle(Position - Size / 2, Size);
    }
    public bool PlayerCollision(Player Player)
    {
        if (Player.Position.X + Player.Size.X / 2 > Position.X - Size.X / 2 & Player.Position.X - Player.Size.X / 2 < Position.X + Size.X / 2 & (Player.Position.Y + Player.Size.Y / 2 > Position.Y - Size.Y / 2 & Player.Velocity.Y > 0))
        {
            if (Player.Position.X + Player.Size.X / 2 > Position.X - Size.X / 2 & !(Player.Position.X - Player.Size.X / 2 < Position.X + Size.X / 2))
            {
                Player.Position.X = Position.X - Size.X / 2 + Player.Size.X / 2;
            }
            else if (Player.Position.X - Player.Size.X / 2 < Position.X + Size.X / 2 & !(Player.Position.X + Player.Size.X / 2 > Position.X - Size.X / 2))
            {
                Player.Position.X = Position.X + Size.X / 2 - Player.Size.X / 2;
            }
            else
            {
                if (Player.Position.Y + Player.Size.Y / 2 > Position.Y - Size.Y / 2 & !(Player.Position.Y - Player.Size.Y / 2 > Position.Y + Size.Y / 2) & Player.Velocity.Y > 0)
                {
                    Player.Position.Y = Position.Y - Size.Y / 2 - Player.Size.Y / 2;
                    Player.Velocity.Y = 0;
                    return true;
                }
            }
        }
        return false;
    }
}
