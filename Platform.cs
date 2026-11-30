using System.Collections.Generic;
using System.Numerics;

namespace MohawkGame2D;

public class Platform(Vector2 Position, Vector2 Size)
{
    public Vector2 Position = Position;
    public Vector2 Size = Size;

    public void Update()
    {
        Draw.Rectangle(Position - Size / 2, Size);
    }
    public void PlayerCollision(Player Player)
    {
        var playerBounds = new Dictionary<string, float>
        {
            ["left"] = Player.Position.X - Player.Size.X / 2,
            ["right"] = Player.Position.X + Player.Size.X / 2,
            ["top"] = Player.Position.Y - Player.Size.Y / 2,
            ["bottom"] = Player.Position.Y + Player.Size.Y / 2,
        };
        var platformBounds = new Dictionary<string, float>
        {
            ["left"] = Position.X - Size.X / 2,
            ["right"] = Position.X + Size.X / 2,
            ["top"] = Position.Y - Size.Y / 2,
            ["bottom"] = Position.Y + Size.Y / 2,
        };
        if (playerBounds["left"] < platformBounds["right"] &
            playerBounds["right"] > platformBounds["left"] &
            playerBounds["bottom"] > platformBounds["top"] &
            playerBounds["top"] < platformBounds["bottom"])
        {
            if (playerBounds["left"] <= platformBounds["right"])
            {
                Player.Position.X = platformBounds["right"] - Player.Size.X / 2;
                return;
            }
            if (playerBounds["right"] >= platformBounds["left"])
            {
                Player.Position.X = platformBounds["left"] + Player.Size.X / 2;
                return;
            }
            if (playerBounds["bottom"] >= platformBounds["top"])
            {
                Player.Position.Y = platformBounds["top"] - Player.Size.Y / 2;
                Player.Velocity.Y = 0;
                Player.IsGrounded = true;
                return;
            }
            if (playerBounds["top"] <= platformBounds["bottom"] & Player.Velocity.Y > 0)
            {
                Player.Position.Y = platformBounds["bottom"] + Player.Size.Y / 2;
                Player.Velocity.Y = 0;
                return;
            }
        }
    }
}
