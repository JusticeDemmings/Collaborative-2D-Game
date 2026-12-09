using MohawkGame2D;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MokawkGame2D;

public class Star
{
    public Vector2 Position;
    public float Timer;
    public float Size;
    public float Lifetime;
    public Star()
    {
        Position = new Vector2(MohawkGame2D.Random.Float(0, Window.Width), MohawkGame2D.Random.Float(0, Window.Height));
        Size = MohawkGame2D.Random.Float(1, 1.5f);
        Timer = Lifetime = MohawkGame2D.Random.Float(2.5f, 7.5f);
    }
    public void Update()
    {
        Timer = Math.Max(0, Timer - Time.DeltaTime);
        float animationPercent = 1 - (Timer / Lifetime);
        Draw.FillColor = Color.White;
        Draw.LineSize = 0;
        Draw.Circle(Position, Size * MathF.Sin(MathF.Tau * animationPercent));
    }
}
