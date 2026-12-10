
using System;
using System.Collections.Generic;
using System.Numerics;

namespace MohawkGame2D;

public class Platform
{
    public Vector2 StartPosition;
    public Vector2 Position;
    public Vector2 Velocity;
    public Vector2 Size;
    public bool IsGrounded;
    public int CoyoteFrames;
    public Dictionary<string, Vector2> Bounds = [];
    public float[] OscillationX;
    public float[] OscillationY;

    // Tracks which players are standing on this platform.
    public List<PlayerSprite> PlayersOnPlatform = [];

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

        Position = StartPosition + new Vector2(
            OscillationX[0] * MathF.Sin(OscillationX[1] * MathF.Tau * Time.SecondsElapsed),
            OscillationY[0] * MathF.Sin(OscillationY[1] * MathF.Tau * Time.SecondsElapsed)
        );

        Bounds["top"] = Position + new Vector2(0, -Size.Y / 2);
        Bounds["bottom"] = Position + new Vector2(0, Size.Y / 2);
        Bounds["left"] = Position + new Vector2(-Size.X / 2, 0);
        Bounds["right"] = Position + new Vector2(Size.X / 2, 0);

        Draw.Rectangle(Position - Size / 2, Size);
    }

    public void PlayerCollision(PlayerSprite player, KeyboardKey left, KeyboardKey right, KeyboardKey jump)
    {
        Vector2 playerNextPosition = player.GetNextPosition(left, right, jump)[0];

        bool isAbovePlatform =
            playerNextPosition.X + player.Size.X / 2 > Bounds["left"].X &&
            playerNextPosition.X - player.Size.X / 2 < Bounds["right"].X;

        bool isLanding =
            player.Velocity.Y >= 0 &&
            player.Position.Y + player.Size.Y / 2 <= Bounds["top"].Y &&
            playerNextPosition.Y + player.Size.Y / 2 >= Bounds["top"].Y;

        if (isAbovePlatform && isLanding)
        {
            player.Position.Y = Bounds["top"].Y - player.Size.Y / 2;
            player.Velocity.Y = 0;
            player.IsGrounded = true;
            player.CoyoteFrames = 6;

            if (!PlayersOnPlatform.Contains(player))
            {
                PlayersOnPlatform.Add(player);
            }
        }

        // Check whether this player has walked off the platform.
        else if (PlayersOnPlatform.Contains(player) && !isAbovePlatform)
        {
            PlayersOnPlatform.Remove(player);
            player.IsGrounded = false;
        }
    }
}
